// Flappy Bird
// Yes... I did :)

IDBMP_FLAPPY_BG2 = 00160010, "Modules/FlappyBird/Sprites/Screen/Background.png";

$fadeOutCount = 0;
$fadeInCount = 100;
$FB::Level = 1;

$FB::Game = false;

$intro = false;
$birdHitObject = false;
$birdHitCeiling = false;
$birdHitGround = false;
$birdHitPipe = false;
$killSwitch = false;
$levelsMode = false;
$verified = true;


function FlappyBird::IntroVars()
{
	$logoTime = 0;
	$flip = "down";
}

function FlappyBird::Default()
{
	// Physics variables
	$FB::YSpeed = 0;
	$FB::Gravity = 2;
	$FB::MaxFallSpeed = 12;
	$FB::PipeSpeed = 1;
	$FB::JumpForce = -12;
	
	// Game state
	$FB::isPaused = false;
	
	// Medals variables
	$FB::Bronze = 0;
	$FB::Silver = 0;
	$FB::Gold = 0;
	$FB::Platinum = 0;
	$FB::Medals = "";

	// Game variables
	$bird.y = 2;
	$debug = 0;
	$FB::Score = 0;
	$Numbers = "0 1 2 3 4 5 6 7 8 9";
	$FB::Game = false;
	$FB::GameOver = false;
	$FB::Complete = false;
	
	// Pipe variables
	$FB::Pipes = 100; // Number of pipes to spawn at once
	$FB::PipeGap = 90; // gap between pipes (x and y)
	$FB::PipeSpacer = 140; // space between each pipe generated (x-axis)
	$FB::PipeStart = 100; // start first pipe in x position
	$FB::PipeCount = 0;
	
	// Schedule times
	$FB::GameTime = 0.050;
	$FB::PipeMoveTime = 0.03;
	$FB::Counter = 0;
	
	if($FB::BirdType == "") $FB::BirdType = "blue";
	$bird.name = "FlappyBird::Bird";
}

function FlappyBird::GameBinds::Init() after GameBinds::Init
{
	$GameBinds::CurrentMapHandle = GameBinds::GetActionMap2( "actionMap.sae");
	$GameBinds::CurrentMap = "actionMap.sae";
	GameBinds::addBindCommand( "FlappyBird Toggle", "FlappyBird::Toggle();");
}

function FlappyBird::Toggle() {
	$FlappyBird::Toggle = !$FlappyBird::Toggle;

	%id = Control::getId("FlappyBird::Container");
	
	if(!$FlappyBird::Toggle) {
		%id.visible = false;
		$killSwitch = true;
		FlappyBird::ClearScreen();
		FlappyBird::Default();
		FlappyBird::KillAllTimers();
		FlappyBird::KillAllPipes();
	} else {
		%id.visible = true;
		$killSwitch = false;
		if($intro) {
			FlappyBird::SelectScene("intro");
		} else {
			FlappyBird::Open();
		}
	}
}

function FlappyBird::Open()
{
	Control::SetVisible("FlappyBird::Intro", true);
	Control::SetValue("FlappyBird::Medals", "");
	Control::SetValue("FlappyBird::Txt", "");
	Control::SetValue("FlappyBird::Level", "");
	Control::SetVisible("FlappyBird::Score", false);
	
	FlappyBird::FadeIn();
	FlappyBird::UpdateImage();
	FlappyBird::ParallaxBG();
	FlappyBird::Center("FlappyBird::Container", "FlappyBird::Bird");
	FlappyBird::BounceLogo();
	FlappyBird::ShowScreen();
	
	%opts_text = "\\n<f:fb-font-26.pft:fafcfc:000000:1,1>Tap 'O' for options";
	FlappyBird::WriteText("<f:fb-new-22.pft:fafcfc:000000:1,1>Press spacebar to play\\n" @ %opts_text, 0.8, 220);
	FlappyBird::KeyMap();
}

function FlappyBird::SelectBird(%bird)
{
	echo("SelectBird: " @ %bird @ " (was " @ $FB::BirdType @ ")");
	if(%bird!="") {
		$FB::BirdType = %bird;
		Control::SetValue("FlappyBird::Bird", "<B0,0:Modules/FlappyBird/Sprites/Bird/"~%bird~"bird-1.png>");
		for(%i = 1; %i <= 3; %i++)
			$FlappyBird::Images[%i - 1] = "Modules/FlappyBird/Sprites/Bird/"~%bird~"bird-" @ %i @ ".png";
	}
}

function FlappyBird::Start()
{
	if(!$killSwitch) {
		$FB::isPaused = false;
		FlappyBird::SetFPS(20);
		FlappyBird::FadeAndGame();
		Schedule::Add("FlappyBird::CreatePipes($FB::Pipes);", 1.8);
		if($levelsMode)
			%text = "<f:fb-new-22.pft:FFFFFF:000000><JC>Level " @ $FB::Level @ "\\n\\n" @ "Get ready";
		else
			%text = "<f:fb-new-22.pft:FFFFFF:000000><JC>Get ready";
		FlappyBird::WriteText(%text, 3.5);
		Schedule::Add("FlappyBird::PrepObjects();", 5.5);
		Schedule::Add("localSoundAsync(\"empty\", true);", 5.6);
		Control::SetValue("FlappyBird::Medals", "");
		Control::SetValue("FlappyBird::Txt", "");
		Control::SetValue("FlappyBird::Level", "");
	}
}

function FlappyBird::WriteText(%text, %delay, %y)
{
	// Must use TWO double slashes to do a new line
	// Ex: "\\n\\n"
	Control::SetVisible("FlappyBird::Txt", true);
	Control::SetValue("FlappyBird::Txt", "");
	%c = Control::getId("FlappyBird::Txt");
	%c.position = getWord(%c.position, 0) @ " " @ (%y == "" ? 170 : %y);
	
	%_text = sprintf("\"<f:fb-font-38.pft:FFFFFF:000000><JC>%1\"", %text);
	%func = "Control::SetValue(\"FlappyBird::Txt\", " @ %_text @ "";
	%cmd = %func;
	$fb::eval = %cmd ~ ");";
	if(%delay == "") %delay = 0;
	Schedule::Add("eval($fb::eval);", %delay);
}

function FlappyBird::PrepObjects()
{	
	FlappyBird::UpdateImage();
	FlappyBird::ParallaxBG();
	FlappyBird::KeyMap();
	
	// Start game and move pipes
	Schedule::Add("FlappyBird::Game();", 0.01);
	Schedule::Add("FlappyBird::MovePipes();", 0.01);
	if($FB::Opt::ShowFPS) FlappyBird::UpdateFPS();
	//Control::SetVisible("FlappyBird::Txt", false);
	FlappyBird::WriteText("");
}

function FlappyBird::Init()
{
	if($FlappyBird::Loaded)
		return;
	
	$FlappyBird::Loaded = true;
	
	timestamp::array();
	
	HUD::New("FlappyBird::Container", 50, 50, 864, 512, FlappyBird::Wake, FlappyBird::Sleep, shaded);
	
	// Game container
	$GameContainer = newObject("FlappyBird::GC", SimGui::Control, 0, 0, 864, 512);

	// Fade effect object
	newObject("FlappyBird::Fade", FearGui::FGBitmapCtrl, 0, 155, 288, 36);
	
	// Image containers
	$BG = newObject("FlappyBird::BGContainer", FearGuiFormattedText, 0, 0, 864, 512);
	$BGGhost = newObject("FlappyBird::BGGhost", FearGuiFormattedText, 864, 0, 864, 512);
	
	// Base container
	newObject("FlappyBird::BaseContainer", FearGuiFormattedText, 0, 400, 864, 118);
	
	// Bird object
	$bird = newObject("FlappyBird::Bird", FearGuiFormattedText, 0, 100, 34, 24);

	// Game over object
	newObject("FlappyBird::GameOver", FearGuiFormattedText, 0, 200, 864, 42);

	// FPS display
	newObject("FlappyBird::FPSDisplay", FearGuiFormattedText, 10, 10, 160, 30);

	// Intro object 
	newObject("FlappyBird::Intro", FearGuiFormattedText, 0, 200, 864, 42);
	
	// Text object 
	newObject("FlappyBird::Txt", FearGuiFormattedText, 0, 220, 864, 140);
	
	// Score object
	$FB::Score = newObject("FlappyBird::Score", FearGuiFormattedText, -5, 20, 864, 36);
	
	// Level object
	newObject("FlappyBird::Level", FearGuiFormattedText, 0, 160, 288, 36);

	// Get ready object
	newObject("FlappyBird::GetReady", FearGuiFormattedText, 0, 185, 288, 36);

	// Medals objects
	newObject("FlappyBird::Medals", FearGuiFormattedText, 0, 210, 864, 512);
	
	// Pipes container
	newObject("FlappyBird::Pipes", SimGui::Control, 0, 0, 864, 512);

	// Options screen container
	newObject("FlappyBird::Options", SimGui::Control, 0, 0, 864, 512);
	newObject("FlappyBird::Opt::Title",      FearGuiFormattedText, 0,   60,  864, 40);
	newObject("FlappyBird::Opt::BirdLabel",  FearGuiFormattedText, 80, 130,  200, 30);
	newObject("FlappyBird::Opt::BirdBlue",   FearGuiFormattedText, 80, 170,  80,  30);
	newObject("FlappyBird::Opt::BirdRed",    FearGuiFormattedText, 170, 170, 80,  30);
	newObject("FlappyBird::Opt::BirdYellow", FearGuiFormattedText, 260, 170, 100, 30);
	newObject("FlappyBird::Opt::SoundLabel", FearGuiFormattedText, 80, 230,  200, 30);
	newObject("FlappyBird::Opt::SoundToggle",FearGuiFormattedText, 80, 265,  120, 30);
	newObject("FlappyBird::Opt::FPSLabel",   FearGuiFormattedText, 80, 310,  200, 30);
	newObject("FlappyBird::Opt::FPSToggle",  FearGuiFormattedText, 80, 345,  120, 30);
	newObject("FlappyBird::Opt::Hint",       FearGuiFormattedText, 0,  455,  864, 50);

	addToSet("FlappyBird::Container", $GameContainer);
	addToSet("FlappyBird::Container", "FlappyBird::Fade");
	addToSet($GameContainer, "FlappyBird::BGContainer");
	addToSet($GameContainer, "FlappyBird::BGGhost");
	addToSet($GameContainer, "FlappyBird::Pipes");
	addToSet($GameContainer, "FlappyBird::Bird");
	addToSet($GameContainer, "FlappyBird::BaseContainer");
	addToSet($GameContainer, "FlappyBird::Score");
	addToset($GameContainer, "FlappyBird::Level");
	addToSet($GameContainer, "FlappyBird::GetReady");
	addToSet($GameContainer, "FlappyBird::Medals");
	addToSet($GameContainer, "FlappyBird::GameOver");
	addToSet($GameContainer, "FlappyBird::Intro");
	addToSet($GameContainer, "FlappyBird::Txt");
	addToSet($GameContainer, "FlappyBird::Opt::Title");
	addToSet($GameContainer, "FlappyBird::Opt::BirdLabel");
	addToSet($GameContainer, "FlappyBird::Opt::BirdBlue");
	addToSet($GameContainer, "FlappyBird::Opt::BirdRed");
	addToSet($GameContainer, "FlappyBird::Opt::BirdYellow");
	addToSet($GameContainer, "FlappyBird::Opt::SoundLabel");
	addToSet($GameContainer, "FlappyBird::Opt::SoundToggle");
	addToSet($GameContainer, "FlappyBird::Opt::FPSLabel");
	addToSet($GameContainer, "FlappyBird::Opt::FPSToggle");
	addToSet($GameContainer, "FlappyBird::Opt::Hint");
	addToSet($GameContainer, "FlappyBird::FPSDisplay");

	// Hide specific objects
	Control::SetVisible("FlappyBird::Container", false);
	Control::SetVisible("FlappyBird::GameOver", false);
	Control::SetVisible("FlappyBird::Intro", false);
	Control::SetVisible("FlappyBird::Level", false);
	Control::SetVisible("FlappyBird::GetReady", false);
	Control::SetVisible("FlappyBird::Medals", false);
	Control::SetVisible("FlappyBird::Options", false);

	// Set the images
	FlappyBird::GetDay();
	FlappyBird::SelectBird("blue"); // initial default only - overridden by $FB::BirdType once set
	Control::SetValue("FlappyBird::BaseContainer", "<B0,0:Modules/FlappyBird/Sprites/Screen/base.png>");
	Control::SetValue("FlappyBird::GameOver", "<jc><B0,0:Modules/FlappyBird/Sprites/Screen/gameover.png>");
	Control::SetValue("FlappyBird::Intro", "<jc><B0,0:Modules/FlappyBird/Sprites/Screen/flappy-bird-logo.png>");
	Control::SetValue("FlappyBird::Score", "<jc><B0,0:Modules/FlappyBird/Sprites/Numbers/"@$FB::Score@".png>");
	Control::SetValue("FlapyBird::GetReady", "<jc><B0,0:Modules/FlappyBird/Sprites/Screen/get_ready.png>");
	Control::SetValue("FlappyBird::Txt", "<jc>Game by -|DF|- Link");
	
	// Fade control
	%fade = Control::getId("FlappyBird::Fade");
	%fade.position = "0 0";
	%fade.extent = "864 512";
	%fade.bmpTag = "IDBMP_FLAPPY_BG2";
	%fade.transparent = "True";
	%fade.alpha = "0";

	// Initialize the images
    for(%i = 1; %i <= 3; %i++)
        $FlappyBird::Images[%i - 1] = "Modules/FlappyBird/Sprites/Bird/"~$FB::BirdType~"bird-" @ %i @ ".png";

    $FlappyBird::CurrentImageIndex = 0;
	
	$bird.position = "115 5";
	$bird.extent = "34 24";
	$bird.y = getWord($bird.position, 1);

}

function FlappyBird::Wake() { return; }
function FlappyBird::Sleep() { return; }

function FlappyBird::FadeOut()
{
	%fade = Control::getId("FlappyBird::Fade");
	
	if($fadeOutCount == 0)
		%fade.alpha = "1.0";

	%fade.alpha = (0.01 * $fadeOutCount++);
	
	if($fadeOutCount == 100)
	{
		Schedule::Cancel("FlappyBirdFadeOut"); 
		$fadeOutCount = 0;
		return;
	}
	
	Schedule::Add("FlappyBird::FadeOut();", 0.009, "FlappyBirdFadeOut");
}

function FlappyBird::FadeIn()
{
	%fade = Control::getId("FlappyBird::Fade");
	
	%fade.alpha = (0.01 * $fadeInCount--);
	
	if($fadeInCount == 0)
	{
		Schedule::Cancel("FlappyBirdFadeIn");
		$fadeInCount = 100;
		return;
	}
	
	Schedule::Add("FlappyBird::FadeIn();", 0.009, "FlappyBirdFadeIn");
}

function FlappyBird::FadeAndGame()
{
	Control::SetValue("FlappyBird::Txt", "");
	if(!$FB::GameOver)
		Schedule::Add("moveBird();", 0.2);
	Schedule::Add("FlappyBird::FadeOut();", 0.2);
	Schedule::Add("FlappyBird::ClearScreen();", 1.2);
	Schedule::Add("FlappyBird::SelectBird($FB::BirdType);", 1.3);
	Schedule::Add("FlappyBird::FadeIn();", 1.7);
	Schedule::Add("FlappyBird::ShowScreen();", 1.74);
	Schedule::Add("FlappyBird::NewGame();", 1.75);
}

function FlappyBird::Center(%main, %obj)
{
	%scrMain = Control::getId(%main);	
	%ScreenX = getWord(%scrMain.extent,0);
	%ScreenY = getWord(%scrMain.extent,1);
		
	%obj = Control::getId(%obj);
	
	// Center horizontal
	%objWidth = getWord(%obj.extent,0);
	%scrWidth = ((%ScreenX / 2) - 17); //- (%objWidth / 2));
	
	// Center vertical
	%objHeight = getWord(%obj.extent,1);
	%scrHeight = (%ScreenY / 6); //- (%objHeight / 2));
	
	// Move to center
	%obj.position = %scrWidth @ " " @ %scrHeight;
}

function FlappyBird::SelectScene(%choice)
{
	// Clear the screen to load a new scene
	FlappyBird::ClearScreen();
	
	switch(%choice)
	{
		case "intro":
			//FlappyBird::FadeIn();
			FlappyBird::Intro();
			break;
		default:
			FlappyBird::NewGame();
			break;
	}
}

function FlappyBird::Intro()
{
	FlappyBird::FadeIn();
	
	// Clean-up (just in case)
	FlappyBird::KillAllPipes();
	FlappyBird::UpdateImage();
	
	// Set some control values
	FlappyBird::Sound("fb.intro", true);
	Control::SetValue("FlappyBird::Txt", "");
	Control::SetVisible("FlappyBird::Bird", true);
	Control::SetVisible("FlappyBird::Intro", true);
	Control::SetVisible("FlappyBird::Pipes", true);
	Control::SetVisible("FlappyBird::Txt", true);
	Control::SetVisible("FlappyBird::GameOver", false);
	Control::SetVisible("FlappyBird::GetReady", false);
	Control::SetVisible("FlappyBird::Score", false);
	
	FlappyBird::Center("FlappyBird::Container", "FlappyBird::Bird");
	FlappyBird::BounceLogo();
	
	// Schedule the intro and text
	Schedule::Add("FlappyBird::FadeIn();", 0.2);
	Schedule::Add("writetxt('Game by -|DF|- Link');", 2.0);
	Schedule::Add("writetxt('For the T1 community!');", 4.5);
	Schedule::Add("writetxt('Press spacebar to play!');", 7.0);
	Schedule::Add("FlappyBird::KeyMap();", 6.1);
}

function writetxt(%txt, %y)
{
	%id = Control::getId("FlappyBird::Txt");
	
	Control::SetPosition("FlappyBird::Txt", 0, (%y != "" ? %y : 220) );
	Control::SetValue("FlappyBird::Txt", "<jc><f2>" @ %txt);
}

function FlappyBird::BounceLogo()
{	
	if($logoTime >= 0 && $logoTime <= 20 && $flip == "down")
	{
		if($logoTime++ == 20) $flip = "up";
	} else if ($logoTime >= 0 && $flip == "up") {
		if($logoTime-- == 0) $flip = "down";
	}
		
	%intro = Control::getId("FlappyBird::Intro");
	%intro.position = getWord(%intro.position, 0) @ " " @ $logoTime + 120;
	$bird.position = getWord($bird.position, 0) @ " " @ $logoTime + 60;
	$bird.extent = "34 24";
	
	Schedule::Add("FlappyBird::BounceLogo();", 0.0898, "FlappyIntro");
}

function ConvertNumbers(%num)
{
	for(%i=0;getWord($Numbers,%i)!=-1;%i++)
	{
		%img = "<B0,0:Modules/FlappyBird/Sprites/Numbers/" @ getWord($Numbers,%i) @ ".png>";
		%num = String::Replace( %num, getWord($Numbers,%i), %img );
	}
	
	return ( %num );
}

// Update the HUD image
function FlappyBird::UpdateImage()
{
	Schedule::Add("FlappyBird::UpdateImage();", 0.11, "FlappyBirdUpdateImage");
		
	if($FB::isPaused) {
		return;
	}
	
    // Display the new image
    Control::SetValue("FlappyBird::Bird", "<B0,0:" @ $FlappyBird::Images[$FlappyBird::CurrentImageIndex] @ ">");
    
    // Increment the image index and wrap it back to zero if it exceeds the number of images
    $FlappyBird::CurrentImageIndex = ($FlappyBird::CurrentImageIndex + 1) % 3;
	
	//if(!$killSwitch)
	//Schedule::Add("FlappyBird::UpdateImage();", 0.11, "FlappyBirdUpdateImage");
}

function FlappyBird::Game()
{
	Schedule::Add("FlappyBird::Game();", $FB::GameTime, "FlappyGame");

	if($FB::isPaused) {
		return;
	}
	
	// Updates the velocity
	$FB::YSpeed += $FB::Gravity;
	if($FB::YSpeed > $FB::MaxFallSpeed) $FB::YSpeed = $FB::MaxFallSpeed;

	// x and y of the bird for positioning updates
	$bird.y += $FB::YSpeed;
	$bird.x = getWord($bird.position, 0);

	// Updates the bird position in game
	$bird.position = $bird.x @ " " @ $bird.y;
}

function FlappyBird::SetFPS(%fps)
{
	%scale = 20 / %fps;
	$FB::GameTime     = 1 / %fps;
	$FB::PipeMoveTime = $FB::GameTime * 0.6;
	$FB::Gravity      = 2 * %scale;
	$FB::MaxFallSpeed = 12 * %scale;
	$FB::JumpForce    = -12 * %scale;
	$FB::PipeSpeed    = 1 / %scale;
	echo("FPS=" @ %fps @ " scale=" @ %scale @ " grav=" @ $FB::Gravity @ " jump=" @ $FB::JumpForce @ " pipe=" @ $FB::PipeSpeed);
}

function FlappyBird::VerifyGame()
{
	//$FB::Pipes = 4; // Number of pipes to spawn at once
	//$FB::PipeGap = 90; // gap between pipes (x and y)
	//$FB::PipeSpacer = 140; // space between each pipe generated (x-axis)
	//$FB::PipeStart = 100; // start first pipe in x position
	//$FB::PipeCount = 0;
	
	if($FB::Pipes <= 0 || ($FB::PipeGap <= 0 || $FB::PipeGap < 52) || $FB::PipeSpacer <= 0 || $FB::PipeSpacer <= 0)
	{
		remoteBP( 2048, "<JC>ERROR: Found incorrect pipe variables. Please fix.", 3);
		$verified = false;
		$FlappyBird::Toggle = false;
		Control::SetVisible("FlappyBird::Container", false);
		PopActionMap("FBKeyMap.sae");
	} else {
		$verified = true;
		Control::SetVisible("FlappyBird::Container", true);
	}
}

function FlappyBird::CheckGroundCeiling()
{
	%birdY = getWord($bird.position, 1);
	%ceilingY = -30;
	%groundY = 394;

	%hitCeiling = (%birdY < (%ceilingY + 24));
	%hitGround = (%birdY >= %groundY);

	// Bird hit the ceiling
	if(%hitCeiling && !$birdHitCeiling) {
		$birdHitCeiling = true;
		if(!$birdHitGround && !$birdHitPipe) {
			FlappyBird::Sound("fb.hit");
			FlappyBird::Sound("fb.die", 0.3);
		}
	}
	
	// Bird hit the ground
	if(%hitGround && !$birdHitGround) {
		$birdHitGround = true;
		if(!$birdHitCeiling && !$birdHitPipe) {
			FlappyBird::Sound("fb.hit");
			FlappyBird::Sound("fb.die", 0.3);
		}
	}

	// Ground & ceiling hit logic = game over
	if(%hitCeiling || %hitGround) {
		if(%hitGround) FlappyBird::ResetBirdPosition();
		FlappyBird::GameOver();
	}

	Schedule::Add("FlappyBird::CheckGroundCeiling();", 0.01, "FlappyBirdCheckGC");
}

function FlappyBird::ResetBirdPosition(%y)
{
	if(%y == "") %y = 376;
	
	$bird.position = "115 " @ %y;
	$bird.y = getWord($bird.position, 1);
	FlappyBird::StopTimer("FlappyGame");
}

function FlappyBird::FinishedGame()
{
	if($levelsMode)
		Control::SetValue("FlappyBird::Level", "<f:fb-new-22.pft:FFFFFF:000000><JC>Level " @ $FB::Level @ " complete");
	Schedule::Add("Control::SetVisible('FlappyBird::Level', true);", 2.5);
	Schedule::Add("Control::SetVisible('FlappyBird::GetReady', true);", 4.5);
	Schedule::Cancel("FlappyMovePipes");
	Schedule::Cancel("FlappyGame");
	FlappyBird::WriteText("You win!\\n\\nPress spacebar to play again", 1.5, 120);
}

function FlappyBird::GameOver()
{
	$FB::GameOver = true;
	$FB::Game = false;
	
	FlappyBird::StopTimer(
		"FlappyMovePipes", 
		"FlappyBirdCheckGC", 
		"FlappyBirdMoveBG", 
		"FlappyBirdUpdateImage"
	);
	
	// Switch to dead bird, fall fast
	$FB::Gravity = $FB::Gravity * 3;
	Control::SetValue("FlappyBird::Bird", "<B0,0:Modules/FlappyBird/Sprites/Bird/"~$FB::BirdType~"deadbird.png>");
	Control::SetVisible("FlappyBird::Txt", true);
	Control::SetVisible("FlappyBird::GameOver", true);
	FlappyBird::WriteText("<f:fb-font-26.pft:FFFFFF:000000:1,1>Press spacebar to play again or Q to quit", 0, 140);
	$FB::Level = 1;
}

function FlappyBird::AddMedal(%medal)
{
	return "<B0,0:Modules/FlappyBird/Sprites/Screen/" @ %medal @ ".png>";
}

function FlappyBird::CheckMedals()
{
	$FB::MedalPrefix = "<B0,0:Modules/FlappyBird/Sprites/Screen/";
	
	$FB::Medals = "";
	
	if($FB::Score >= 2 && $FB::Score <= 4 && $FB::Bronze == 0)
	{
		$FB::Bronze++;
		$FB::Medals = FlappyBird::AddMedal("Bronze");
	}
	
	if($FB::Score >= 10 && $FB::Score <= 14 && $FB::Silver == 0)
	{
		$FB::Silver++;
		$FB::Medals = $FB::Medals @ " " @ FlappyBird::AddMedal("Silver");
	}
	
	if ($FB::Score >= 15 && $FB::Score <= 19 && $FB::Gold == 0)
	{
		$FB::Gold++;
		$FB::Medals = $FB::Medals @ " " @ FlappyBird::AddMedal("Gold");
	}
	
	if($FB::Score >= 20 && $FB::Platinum == 0)
	{
		$FB::Platinum++;
		$FB::Medals = $FB::Medals @ " " @ FlappyBird::AddMedal("Platinum");
	}
	
	if($FB::Medals!="") {
		echoc(3, $FB::Medals);
		Control::SetValue("FlappyBird::Medals", "<JC>" @ $FB::Medals);
		Schedule::Add("Control::SetValue(\"FlappyBird::Medals\", \"\");", 2.5, "FlappyBirdMedal");
	}
}	

function FlappyBird::ShowScreen()
{
	%objects = Group::objectCount("playGui\\FlappyBird::Container\\FlappyBird::GC");
	
	for (%i = 0; %i <= (%objects - 1); %i++)
	{
		%obj = Object::getName(Group::getObject("playGui\\FlappyBird::Container\\FlappyBird::GC", %i));
		
		if(%obj != "FlappyBird::BGContainer" && %obj != "FlappyBird::BGGhost" && %obj != "FlappyBird::BaseContainer" && %obj != "FlappyBird::Intro" && %obj != "FlappyBird::GameOver" && %obj != "FlappyBird::Score" && %obj != "FlappyBird::Opt::Title" && %obj != "FlappyBird::Opt::BirdLabel" && %obj != "FlappyBird::Opt::BirdBlue" && %obj != "FlappyBird::Opt::BirdRed" && %obj != "FlappyBird::Opt::BirdYellow" && %obj != "FlappyBird::Opt::SoundLabel" && %obj != "FlappyBird::Opt::SoundToggle" && %obj != "FlappyBird::Opt::FPSLabel" && %obj != "FlappyBird::Opt::FPSToggle" && %obj != "FlappyBird::Opt::Hint" && %obj != "FlappyBird::FPSDisplay")
			Control::SetVisible(%obj, true);
	}
}
	
function FlappyBird::ClearScreen()
{
	%objects = Group::objectCount("playGui\\FlappyBird::Container\\FlappyBird::GC");
	
	for (%i = 0; %i <= (%objects - 1); %i++)
	{
		%obj = Object::getName(Group::getObject("playGui\\FlappyBird::Container\\FlappyBird::GC", %i));
		
		if(%obj != "FlappyBird::BGContainer" && %obj != "FlappyBird::BGGhost" && %obj != "FlappyBird::BaseContainer")
			Control::SetVisible(%obj, false);
	}
}

function FlappyBird::GetDay()
{
	if($Time["hr"] >= 20) {
		Control::SetValue("FlappyBird::BGContainer", "<B0,0:Modules/FlappyBird/Sprites/Screen/night.png>");
		Control::SetValue("FlappyBird::BGGhost", "<B0,0:Modules/FlappyBird/Sprites/Screen/night.png>");
	} else {
		Control::SetValue("FlappyBird::BGContainer", "<B0,0:Modules/FlappyBird/Sprites/Screen/day.png>");
		Control::SetValue("FlappyBird::BGGhost", "<B0,0:Modules/FlappyBird/Sprites/Screen/day.png>");
	}
}

function FlappyBird::NewGame()
{
	FlappyBird::GetDay();
	
	FlappyBird::ResetBirdPosition(35);	
	FlappyBird::SelectBird($FB::BirdType);
	//Control::SetValue("FlappyBird::Bird", "<B0,0:Modules/FlappyBird/Sprites/Bird/"~$FB::BirdType~"bird-1.png>");
	FlappyBird::KillAllTimers();
	FlappyBird::KillAllPipes();
	FlappyBird::Default();

	if($FB::Opt::Open) {
		FlappyBird::Opt::SetVisible(false);
		$FB::Opt::Open = false;
	}

	Control::SetVisible("FlappyBird::Score", true);
	Control::SetVisible("FlappyBird::Level", false);
	Control::SetVisible("FlappyBird::GameOver", false);
	Control::SetVisible("FlappyBird::GetReady", false);
	Control::SetVisible("FlappyBird::Intro", false);
	Control::SetVisible("FlappyBird::Txt", true);
	Control::SetValue("FlappyBird::Score", "<jc><B0,0:Modules/FlappyBird/Sprites/Numbers/"@$FB::Score@".png>");

	if(!$FB::Game) $FB::Game = true;
}

function FlappyBird::ExportStats()
{
	export("$FB::Score", "config\\FlappyBirdStats.cs");
}

// true when the bird's box overlaps either pipe. $FB::Forgive shrinks the bird's box a little,
// so brushing a pipe with a see-through corner of the picture doesn't count.
// Sizes are the picture sizes: Tribes stretches these controls to the full width once they draw,
// so Control::GetExtent can't be used here.
$FB::Forgive = 3;
$FB::BirdW = 34;
$FB::BirdH = 24;
$FB::PipeW = 52;
$FB::PipeH = 320;
function FB::CheckPipeCollision(%bird, %top, %bot)
{
	%birdPos = Control::GetPosition(%bird);
	%pipeX = getWord(Control::GetPosition(%top), 0);

	%left = getWord(%birdPos, 0) + $FB::Forgive;
	%right = getWord(%birdPos, 0) + $FB::BirdW - $FB::Forgive;
	if(%right <= %pipeX || %left >= %pipeX + $FB::PipeW)
		return false;

	%head = getWord(%birdPos, 1) + $FB::Forgive;
	%feet = getWord(%birdPos, 1) + $FB::BirdH - $FB::Forgive;
	%gapTop = getWord(Control::GetPosition(%top), 1) + $FB::PipeH;
	%gapBot = getWord(Control::GetPosition(%bot), 1);
	return (%head < %gapTop || %feet > %gapBot);
}

function FlappyBird::CreatePipes(%pipes)
{	
	// Clean-up last made pipes
	deleteVariables("$pipe_top*");
	deleteVariables("$pipe_bot*");
	$FB::FirstPipe = 1;

	// Create top and bottom pipes 
	for(%i = 1; %i <= %pipes; %i++)
	{
		$FB::PipeCount = %i;
		
		$pipe_top[%i] = newObject("FlappyBird::PipeTOP" @ %i, FearGuiFormattedText, $FB::PipeStart, -100, 52, 320);
		$pipe_bot[%i] = newObject("FlappyBird::PipeBOT" @ %i, FearGuiFormattedText, $FB::PipeStart, 320, 52, 320);
		
		$pipe_top[%i].name = "FlappyBird::PipeTOP" @ %i;
		$pipe_bot[%i].name = "FlappyBird::PipeBOT" @ %i;
		
		$pipe_top[%i].status = "moving";
		$pipe_bot[%i].status = "moving";
		
		Debug::Game("Name: " @ $pipe_top[%i].name);
		
		// Add pipes to game container
		addToSet("playGui\\FlappyBird::Container\\FlappyBird::GC\\FlappyBird::Pipes", "FlappyBird::PipeTOP" @ %i);
		addToSet("playGui\\FlappyBird::Container\\FlappyBird::GC\\FlappyBird::Pipes", "FlappyBird::PipeBOT" @ %i);
		
		// Add PNG & colors to pipes
		Control::SetValue("FlappyBird::PipeTOP" @ %i, "<B0,0:Modules/FlappyBird/Sprites/Pipes/pipe-down.png:03FCD7>");
		Control::SetValue("FlappyBird::PipeBOT" @ %i, "<B0,0:Modules/FlappyBird/Sprites/Pipes/pipe-up.png:ADFC03>");
		
		// Move pipes to positions
		%rnd = floor(getRandom() * (200 - 0.01)) + 1; 
		%idx = (%i <= 1 ? %i : (%i - 1));
		
		//%botx = getWord($pipe_bot[%idx].position, 0);
		//$pipe_bot[%idx].position = (%botx + $FB::PipeSpacer) @ " " @ ( (250 - %rnd) + $FB::PipeGap);
		//
		//%topx = getWord($pipe_top[%idx].position, 0);
		//%y = getWord($pipe_bot[%idx].position, 1);
		//$pipe_top[%idx].position = (%topx + $FB::PipeSpacer) @ " " @ ( ( (320 - %y) * -1 ) - $FB::PipeGap );
		
		if(%i == 1)
		{
			%botx = getWord($pipe_bot[%i].position, 0);
			$pipe_bot[%i].position = (%botx + $FB::PipeSpacer) @ " " @ ( (250 - %rnd) + $FB::PipeGap);
			
			%topx = getWord($pipe_top[%i].position, 0);
			%y = getWord($pipe_bot[%i].position, 1);
			$pipe_top[%i].position = (%topx + $FB::PipeSpacer) @ " " @ ( ( (320 - %y) * -1 ) - $FB::PipeGap );
		}
		
		if(%i >= 2)
		{
			%botx = getWord($pipe_bot[%i-1].position, 0);
			$pipe_bot[%i].position = (%botx + $FB::PipeSpacer) @ " " @ ( (250 - %rnd) + $FB::PipeGap);
			
			%topx = getWord($pipe_top[%i-1].position, 0);
			%y = getWord($pipe_bot[%i].position, 1);
			$pipe_top[%i].position = (%topx + $FB::PipeSpacer) @ " " @ ( ( (320 - %y) * -1 ) - $FB::PipeGap );
		}
	}
}

function FlappyBird::MovePipes()
{
	Schedule::Add("FlappyBird::MovePipes();", $FB::PipeMoveTime, "FlappyMovePipes");
		
	if($FB::isPaused) {
		return;
	}
	
	// Check for ground & ceiling collisions
	FlappyBird::CheckGroundCeiling();
	if($FB::GameOver)
		return;

	for(%i = $FB::FirstPipe; $pipe_top[%i] != ""; %i++)
	{
		$pipe_top[%i].x = getWord($pipe_top[%i].position, 0);
		
		$pipe_bot[%i].x = getWord($pipe_bot[%i].position, 0);
		
		%x[%i] = getWord($pipe_top[%i].position, 0);
		%y[%i] = getWord($pipe_top[%i].position, 1);
		$pipe_top[%i].position = (%x[%i] - $FB::PipeSpeed) @ " " @ %y[%i];
		
		%x1[%i] = getWord($pipe_bot[%i].position, 0);
		%y1[%i] = getWord($pipe_bot[%i].position, 1);
		$pipe_bot[%i].position = (%x1[%i] - $FB::PipeSpeed) @ " " @ %y1[%i];
		
		// Pipe collision found! Game over sucka!
		if(FB::CheckPipeCollision($bird.name, $pipe_top[%i].name, $pipe_bot[%i].name))
		{
			$birdHitPipe = true;
			FlappyBird::Sound("fb.hit");
			FlappyBird::Sound("fb.die", 0.3);
			FlappyBird::StopTimer("FlappyMoveBird", "FlappyMovePipes");
			FlappyBird::GameOver();
			FlappyBird::ExportStats();
			FlappyBird::CheckGroundCeiling(); // keeps watching for the ground while he falls
			return;
		}
	
		// Pipe passed bird = good
		if(($pipe_top[%i].x + 64) < $bird.x && $pipe_top[%i].status == "moving")
		{
			if($pipe_bot[%i].status == "moving")
			{
				Debug::Game("Pipe #: " @ %i);
				Control::SetValue("FlappyBird::PipeTOP" @ %i, "<B0,0:Modules/FlappyBird/Sprites/Pipes/pipe-down.png:03FCD77F>");
				Control::SetValue("FlappyBird::PipeBOT" @ %i, "<B0,0:Modules/FlappyBird/Sprites/Pipes/pipe-up.png:ADFC037F>");
				FlappyBird::Sound("fb.point");
				%score = ConvertNumbers($FB::Score++);
				Control::SetValue("FlappyBird::Score", "<jc>" @ %score);
				FlappyBird::CheckMedals();
				$pipe_bot[%i].status = $pipe_top[%i].status = "passed";
			}
		}
		
		// Delete pipe after it passes game container
		if( ($pipe_top[%i].x + 54) <= getWord($GC,0) && $pipe_top[%i].status == "passed")
		{
			FlappyBird::DeletePipe(%i);
		}
	
		// Did we make it to the end? You win! Move bird!
		if( ($pipe_top[$FB::PipeCount].x + 104) < $bird.x && %i == $FB::PipeCount )
		{
			FlappyBird::PlayerWins();
		}
	}
}

function FlappyBird::PlayerWins()
{
	if(!$FB::Complete) {
		FlappyBird::Sound("fb.swooshing");
		Schedule::Cancel("FlappyGame");
		$FB::Complete = true;
		$FB::Game = false;
		$FB::PipeMoveTime = 0.01;
		if($levelsMode) {
			FlappyBird::Sound("fb.nextlevel");
			$FB::Level++;
		}
		FlappyBird::FinishedGame();
		moveBird();
	}	
}

function moveBird()
{
	$bird.x = getWord($bird.position, 0);
	$bird.y = getWord($bird.position, 1);
	
	if(getWord($bird.position, 0) >= 870) {
		Schedule::Cancel("FlappyMoveBird");
		$FB::Counter = 0;
		return;
	}
	
	$bird.position = ($bird.x + $FB::Counter++) @ " " @ $bird.y;
	
	if(!$killSwitch)
		Schedule::Add("moveBird();", 0.02, "FlappyMoveBird");
}

function Intro::moveBird(%dis)
{
	if(!$intro)
		return;
	
	$dis = %dis;
	$bird.x = getWord($bird.position, 0);
	$bird.y = getWord($bird.position, 1);
	
	$FB::Counter++;
	
	if($FB::Counter >= $dis)
	{
		$FB::Counter = 0;
		FlappyBird::StopTimer("FlappyMoveIntroBird");
	} else {
		$bird.position = ($bird.x + $FB::Counter) @ " " @ $bird.y;
		Schedule::Add("moveBird($dis);", 0.02, "FlappyMoveIntroBird");
	}
}

function FlappyBird::KillAllPipes()
{
	%pipes = "playGui\\FlappyBird::Container\\FlappyBird::GC\\FlappyBird::Pipes";
	
	%pipeCountTotal = Group::objectCount(%pipes);
	
	for (%i = 0; %i <= (%pipeCountTotal - 1); %i++)
	{
		%obj = Object::getName(Group::getObject(%pipes, %i));
		
		if(%pipeCountTotal > 0)
		{
			%pipeCountTotal--;
			
			if( isObject(%pipes @ "\\" @ %obj) != "False" )
			{
				removeFromSet(%pipes, %obj);
				deleteObject(%pipes @ "\\" @ %obj);
			}
		}
		
		// Stop timer once no pipes are found
		if(%pipeCountTotal == 0) {
			FlappyBird::StopTimer("DeletePipe");
		}
		
		// Keep looking for pipes
		Schedule::Add("FlappyBird::KillAllPipes();", 0.001, "DeletePipe");
	}
}

function FlappyBird::DeletePipe(%num)
{
	$FB::FirstPipe = %num + 1; // MovePipes starts after the deleted ones
	
	%pipes = "playGui\\FlappyBird::Container\\FlappyBird::GC\\FlappyBird::Pipes\\";
	
	if(isObject(%pipes @ $pipe_top[%num].name) && isObject(%pipes @ $pipe_bot[%num].name))
	{
		removeFromSet(%pipes, $pipe_top[%num].name);
		removeFromSet(%pipes, $pipe_bot[%num].name);	

		deleteObject(%pipes @ $pipe_top[%num].name);
		deleteObject(%pipes @ $pipe_bot[%num].name);
	}
}

function FlappyBird::ParallaxBG()
{
	Schedule::Add("FlappyBird::ParallaxBG();", 0.049, "FlappyBirdMoveBG");
		
	if($FB::isPaused) {
		return;
	}
	
	// Get $BG and $BGGhost x, y
	$BG.x = getWord($BG.position, 0);
	$BG.y = getWord($BG.position, 1);
	
	$BGGhost.x = getWord($BGGhost.position, 0);
	$BGGhost.y = getWord($BGGhost.position, 1);
	
	%x = getWord($BG.position, 0);
	$BG.position = (%x - 1) @ " " @ $BG.y;
		
	// Snap second BG behind first
	%x2 = getWord($BGGhost.position, 0);
	$BGGhost.position = (%x2 - 1) @ " " @ $BGGhost.y;
	
	if ( $BG.x == -864 )
		$BG.position = "863 0";
	else if ( $BGGhost.x == -864)
		$BGGhost.position = "863 0";
}

function DoMove()
{
	if($intro && !$FB::GameOver)
		Intro::moveBird();

	// Game over, restart the game
	if(!$FB::Game) {
		$birdHitCeiling = $birdHitGround = $birdHitPipe = false;
		if($FB::Opt::Open) {
			FlappyBird::Opt::SetVisible(false);
			$FB::Opt::Open = false;
		}
		Schedule::Add("FlappyBird::Start();", 1.0);
	}
}

function FlappyBird::KeyMap()
{
	EditActionMap("FBKeyMap.sae");
	PushActionMap("FBKeyMap.sae");
	
	bindCommand( keyboard, make, up, TO, "FlappyBird::FlapWing();" );
	bindCommand( keyboard, break, up, TO, "if($FB::Game) $FB::YSpeed = $FB::JumpForce;" );
	bindCommand( keyboard, make, down, TO, "doNothing();" );
	bindCommand( keyboard, break, down, TO, "doNothing();" );
	bindCommand( keyboard, make, "space", TO, "if(!$FB::Opt::Open) DoMove();");
	bindCommand( keyboard, break, "space", TO, "doNothing();");
	bindCommand( keyboard, make, "enter", TO, "FlappyBird::PauseGame();");
	bindCommand( keyboard, break, "enter", TO, "doNothing();");
	bindCommand( keyboard, make, "p", TO, "FlappyBird::PauseGame();");
	bindCommand( keyboard, break, "p", TO, "doNothing();");
	bindCommand( keyboard, make, "o", TO, "FlappyBird::ToggleOptions();");
	bindCommand( keyboard, break, "o", TO, "doNothing();");
	bindCommand( keyboard, make, "q", TO, "FlappyBird::QuitToIntro();");
	bindCommand( keyboard, break, "q", TO, "doNothing();");
	bindCommand( keyboard, make, "b", TO, "if($FB::Opt::Open) FlappyBird::Opt::CycleBird();");
	bindCommand( keyboard, break, "b", TO, "doNothing();");
	bindCommand( keyboard, make, "s", TO, "if($FB::Opt::Open) FlappyBird::Opt::ToggleSound();");
	bindCommand( keyboard, break, "s", TO, "doNothing();");
	bindCommand( keyboard, make, "f", TO, "if(!$FB::Game) FlappyBird::Opt::ToggleFPS();");
	bindCommand( keyboard, break, "f", TO, "doNothing();");
}

function FlappyBird::PauseGame()
{
	if($FB::GameOver || !$FB::Game)
		return;
	
	$FB::isPaused = !$FB::isPaused;
	
	if($FB::isPaused) {
		$FB::isPaused = true;
		FlappyBird::DimScreen(50); // 50% opacity
		FlappyBird::WriteText("Game Paused");
	} else {
		$FB::isPaused = false;
		FlappyBird::DimScreen(0); // 0% opacity
		FlappyBird::WriteText("");
	}
}

function FlappyBird::DimScreen(%alpha)
{
	%fade = Control::getId("FlappyBird::Fade");
	%fade.alpha = (0.01 * %alpha);
}

function FlappyBird::StopTimer(%t1, %t2, %t3, %t4, %t5, %t6, %t7, %t8, %t9)
{
	for(%i=1;%t[%i]!="";%i++) {
		if(Schedule::Check(%t[%i])) {
			eval(Schedule::Cancel(%t[%i]));
		}
	}
}

function FlappyBird::KillAllTimers()
{
	$FB::Game = false;
	
	FlappyBird::StopTimer(
		"FlappyGame",
		"FlappyIntro",
		"FlappyCreatePipes",
		"FlappyBirdUpdateImage",
		"FlappyMovePipes",
		"FlappyMoveBird",
		"FlappyMoveIntroBird",
		"FlappyBirdMoveBG"
	);
		
	// Let's pop the keymap too..
	PopActionMap("FBKeyMap.sae");
}

function Debug::Game(%str)
{
	if($debug == 1)
		echoc(2, %str);
}

// */* Future.. */*
function uplevel()
{
	switch($FB::Level)
	{
		case "2":
			$FB::PipeMoveTime++;
			$FB::PipeStart -= 2;
			break;
	}
}

function FlappyBird::FlapWing()
{
	if($FB::Game)
		FlappyBird::Sound("fb.wing", true, true);
}

function doNothing() { return false; }

function Mouse::isInside(%mx, %my, %x, %y, %width, %height)
{
    if(%mx > %x && %mx < %x + %width)
        if(%my > %y && %my < %y + %height)
        {
            return true;
        }
    return false;
}

function GetDimensions(%obj)
{
	if(%obj=="") return;
	
	%obj = Control::getId(%obj);
	%x = getWord(%obj.position, 0);
	%y = getWord(%obj.position, 1);
	%w = getWord(%obj.extent, 0);
	%h = getWord(%obj.extent, 1);
	
	return( sprintf("%1, %2, %3, %4", %x, %y, %w, %h) );
}

function GetChildObjectDimensions() 
{
	
	DeleteVariables("$ChildObject*");
	
	%pid = Control::getId("FlappyBird::Container");
	%mx = getWord(%pid.position, 0);
	%my = getWord(%pid.position, 1);
	%mw = getWord(%pid.extent, 0);
	%mh = getWord(%pid.extent, 1);
	%mt = (%mx + %mh);
	
	%parent = "playGui\\FlappyBird::Container\\FlappyBird::GC";
	
	for (%i = 0; %i <= Group::objectCount(%parent); %i++)
	{
		%obj = Object::getName(Group::getObject(%parent, %i));
		
		if(%obj != false && Control::getVisible(%obj)) {
			//echoc(2, %obj);
			%id = Control::getId(%obj);
			%x = getWord(%id.position, 0);
			%y = getWord(%id.position, 1);
			%w = getWord(%id.extent, 0);
			%h = getWord(%id.extent, 1);
			%l = getWord(%id.position, 0);
			%t = (%l + %h);
			
			%rX = (%mx - %x);
			%rY = (%mt - %y);
			
			%dims = sprintf("%1, %2", %rX, %rY);
			
			$ChildObject[%l, %t, %w, %h] = %id;
			
			echoc(3, %obj, " ", %rX, " ", %rY);
		}
	}
}

function omm()
{
	%coords = Bov::getCursorPos(mainWindow);
	%x = floor( getWord(%coords, 0) );
	%y = floor( getWord(%coords, 1) );
	
	%id = Control::getId("FlappyBird::Container");
	%mx = getWord(%id.position, 0);
	%my = getWord(%id.position, 1);
	%mw = getWord(%id.extent, 0);
	%mh = getWord(%id.extent, 1);
	
	%rmX = (%x - %mx);
	%rmY = (%y - %my);
	
	// Inside flappybird container
	if(Mouse::isInside(%x, %y, %mx, %my, %mw, %mh)) 
	{
	
		echoc(3, sprintf("X: %1, Y: %2", %rmX, %rmY) );
	
	}
	
	Schedule::Add("omm();", 0.4, "OMM");
	
}

function FB::Find(%obj)
{	
	%parent = "playGui\\FlappyBird::Container\\FlappyBird::GC";
	
	if(isObject($MoveHUD::BG)) {
		removeFromSet(%parent, $MoveHUD::BG);
		deleteObject($MoveHUD::BG);
		deleteVariables("$MoveHUD::BG");
	}
	
		$MoveHUD::EditingHUD = %obj;
		$MoveHUD::BG = newObject("MoveHUD::BG", SimGui::Control, 0, 0, 0, 0);

		// Some hacky tricky stuff to extend box
		$MoveHUD::mainID = Control::getId(%obj);
		
		$mainIDExtent    = $MoveHUD::mainID.extent;
		$mainIDPosition  = $MoveHUD::mainID.position;
		$MoveHUD::BG.extent = $mainIDExtent;
		$MoveHUD::BG.position = $mainIDPosition;
		$MoveHUD::BG.border = "True";
		$MoveHUD::BG.borderColor = "0 1 0";
		
		// Let's inject into the HUD
		addToSet(%parent, $MoveHUD::BG);
		
		// List all objects for this HUD
		//MoveHUD::GetObjects(%hud);
		//HudBUD::GetObjects(%hud);
	
	Schedule::Cancel("MoveHUDBlink");
	MoveHUD::Highlight($MoveHUD::EditingHUD);
}

$MoveHUD::Toggle = false;
function MoveHUD::Highlight(%obj)
{
	%obj = $MoveHUD::BG;
	$MoveHUD::Toggle = !$MoveHUD::Toggle;
	
	if ($MoveHUD::Toggle)
		%obj.border = "True";
	else
		%obj.border = "False";
	
	Schedule::Add("MoveHUD::Highlight(%obj);", 1.0, "MoveHUDBlink");
}

$isHovered = false;
$hasExit = false;
$lockObj = false;

function onMouseMove2()
{
	%coords = Bov::getCursorPos(mainWindow);
	
	%x = floor( getWord(%coords, 0) );
	%y = floor( getWord(%coords, 1) );
	
	%id = Control::getId("FlappyBird::Container");
	%mx = getWord(%id.position, 0);
	%my = getWord(%id.position, 1);
	%mw = getWord(%id.extent, 0);
	%mh = getWord(%id.extent, 1);
	
	// Inside flappybird container
	if(Mouse::isInside(%x, %y, %mx, %my, %mw, %mh))
	{
		if($hasExit) {
			$hasExit = false;
			$isHovered = false;
		}
		
		%rmX = (%x - %mx);
		%rmY = (%y - %my);
		
		for (%i = 0; %i <= Group::objectCount("playGui\\FlappyBird::Container\\FlappyBird::GC"); %i++)
		{
			%obj = Object::getName(Group::getObject("playGui\\FlappyBird::Container\\FlappyBird::GC", %i));
		
			if(%obj != false && %obj != "FlappyBird::BGContainer" && 
					%obj != "FlappyBird::BGGhost" && 
					%obj != "FlappyBird::BaseContainer" 
					&& Control::getVisible(%obj))
			{
				%ctrl = Control::getId(%obj);
				if(%ctrl != -1) {
					%cx = getWord(%ctrl.position, 0);
					%cy = getWord(%ctrl.position, 1);
					%cw = getWord(%ctrl.extent, 0);
					%ch = getWord(%ctrl.extent, 1);
				}
				
				if( (%rmX >= %cx && %rmX <= %cx + %cw) && (%rmY >= %cy && %rmY <= %cy + %ch) ) 
				{
					%x1 = %rmX;
					
					if(!$isHovered) {
						$isHovered = true;
						$lockObj = true;
					}
					$objName = %obj;
					$hoverObj = $objName;
				} else {
					if($hoverObj != "") 
						$hoverObj = "";
				}
			}
		}
		
		if($hoverObj != $tempObj && $isHovered) {
			$tempObj = $hoverObj;
			echoc(2, "Mouse Leave: " @ $enterObj);
			$isHovered = false;
		} else {
			if($lockObj) {
				echoc(3, "Mouse Enter: " @ $objName);
				echoc(3, %x1);
				$enterObj = $objName;
				$lockObj = false;
			}
		}
		
	} else {
		if(!$hasExit) {
			$hasExit = true;
			$lockObj = false;
			$hoverObj = "";
			$objName = "";
		}
	}
	
	Schedule::Add("onMouseMove2();", 0.8, "MouseMove");
}


function FlappyBird::QuitToIntro()
{
	if(!$FB::GameOver) return;
	FlappyBird::KillAllTimers();
	FlappyBird::KillAllPipes();
	FlappyBird::Default();
	Control::SetVisible("FlappyBird::GameOver", false);
	Control::SetVisible("FlappyBird::Txt", false);
	FlappyBird::Open();
}

// ===== OPTIONS =====

$FB::Opt::Sound   = true;
$FB::Opt::ShowFPS = false;

function FlappyBird::ToggleOptions()
{
	echo("ToggleOptions called. Game=" @ $FB::Game @ " Open=" @ $FB::Opt::Open);
	if($FB::Game || $FB::GameOver) return;

	$FB::Opt::Open = !$FB::Opt::Open;

	if($FB::Opt::Open) {
		$FB::Opt::WasIntro = Control::getVisible("FlappyBird::Intro");
		Control::SetVisible("FlappyBird::Intro",   false);
		Control::SetVisible("FlappyBird::Txt",     false);
		FlappyBird::Opt::SetVisible(true);
		FlappyBird::Opt::Draw();
	} else {
		FlappyBird::Opt::SetVisible(false);
		if($FB::Opt::WasIntro) Control::SetVisible("FlappyBird::Intro", true);
		Control::SetVisible("FlappyBird::Txt",     true);
	}
}

function FlappyBird::Opt::SetVisible(%v)
{
	echo("SetVisible " @ %v @ " title_id=" @ Control::getId("FlappyBird::Opt::Title"));
	Control::SetVisible("FlappyBird::Opt::Title",      %v);
	Control::SetVisible("FlappyBird::Opt::BirdLabel",  %v);
	Control::SetVisible("FlappyBird::Opt::BirdBlue",   %v);
	Control::SetVisible("FlappyBird::Opt::BirdRed",    %v);
	Control::SetVisible("FlappyBird::Opt::BirdYellow", %v);
	Control::SetVisible("FlappyBird::Opt::SoundLabel", %v);
	Control::SetVisible("FlappyBird::Opt::SoundToggle",%v);
	Control::SetVisible("FlappyBird::Opt::FPSLabel",   %v);
	Control::SetVisible("FlappyBird::Opt::FPSToggle",  %v);
	Control::SetVisible("FlappyBird::Opt::Hint",       %v);
}

function FlappyBird::Opt::Draw()
{
	Control::SetValue("FlappyBird::Opt::Title",
		"<jc><f:fb-font-26.pft:FFDD00:000000:1,1>OPTIONS");

	Control::SetValue("FlappyBird::Opt::BirdLabel",
		"<f:fb-font-26.pft:FFFFFF:000000:1,1>Bird Color:");

	%blue   = ($FB::BirdType == "blue"   ? ":0070FF" : ":AAAAAA");
	%red    = ($FB::BirdType == "red"    ? ":FF3333" : ":AAAAAA");
	%yellow = ($FB::BirdType == "yellow" ? ":FFDD00" : ":AAAAAA");

	Control::SetValue("FlappyBird::Opt::BirdBlue",
		"<f:fb-font-26.pft" @ %blue   @ ":000000:1,1>[ Blue ]");
	Control::SetValue("FlappyBird::Opt::BirdRed",
		"<f:fb-font-26.pft" @ %red    @ ":000000:1,1>[ Red ]");
	Control::SetValue("FlappyBird::Opt::BirdYellow",
		"<f:fb-font-26.pft" @ %yellow @ ":000000:1,1>[ Yellow ]");

	%snd    = ($FB::Opt::Sound    ? ":00FF00" : ":FF4444");
	%sndTxt = ($FB::Opt::Sound    ? "ON"      : "OFF");
	Control::SetValue("FlappyBird::Opt::SoundLabel",
		"<f:fb-font-26.pft:FFFFFF:000000:1,1>Sound:");
	Control::SetValue("FlappyBird::Opt::SoundToggle",
		"<f:fb-font-26.pft" @ %snd @ ":000000:1,1>[ " @ %sndTxt @ " ]");

	%fps    = ($FB::Opt::ShowFPS  ? ":00FF00" : ":FF4444");
	%fpsTxt = ($FB::Opt::ShowFPS  ? "ON"      : "OFF");
	Control::SetValue("FlappyBird::Opt::FPSLabel",
		"<f:fb-font-26.pft:FFFFFF:000000:1,1>Show FPS:");
	Control::SetValue("FlappyBird::Opt::FPSToggle",
		"<f:fb-font-26.pft" @ %fps @ ":000000:1,1>[ " @ %fpsTxt @ " ]");

	Control::SetValue("FlappyBird::Opt::Hint",
		"<jc><f:fb-font-26.pft:888888:000000:1,1>B=Bird  S=Sound  F=FPS  O=Back");
}

function FlappyBird::Opt::CycleBird()
{
	if($FB::BirdType == "blue")      $FB::BirdType = "red";
	else if($FB::BirdType == "red")  $FB::BirdType = "yellow";
	else                             $FB::BirdType = "blue";
	FlappyBird::SelectBird($FB::BirdType);
	FlappyBird::Opt::Draw();
}

// every game sound goes through here, so the Sound option can turn them off
function FlappyBird::Sound(%name, %arg, %now)
{
	if(!$FB::Opt::Sound) return;
	if(%now) localSound(%name, %arg);
	else if(%arg == "") localSoundAsync(%name);
	else localSoundAsync(%name, %arg);
}

function FlappyBird::Opt::ToggleSound()
{
	$FB::Opt::Sound = !$FB::Opt::Sound;
	FlappyBird::Opt::Draw();
}

function FlappyBird::Opt::ToggleFPS()
{
	$FB::Opt::ShowFPS = !$FB::Opt::ShowFPS;
	if($FB::Opt::ShowFPS) {
		Control::SetVisible("FlappyBird::FPSDisplay", true);
		FlappyBird::UpdateFPS();
	} else {
		Schedule::Cancel("FlappyBirdFPS");
		Control::SetVisible("FlappyBird::FPSDisplay", false);
	}
	FlappyBird::Opt::Draw();
}

function FlappyBird::UpdateFPS()
{
	if(!$FB::Opt::ShowFPS) return;
	Control::SetVisible("FlappyBird::FPSDisplay", true);
	Control::SetValue("FlappyBird::FPSDisplay", "<f:fb-font-26.pft:FFFFFF:000000:1,1>" @ floor(getWord($ConsoleWorld::FrameRate, 0)) @ " FPS");
	Schedule::Add("FlappyBird::UpdateFPS();", 1.0, "FlappyBirdFPS");
}

// ===== END OPTIONS =====

FlappyBird::Init();
FlappyBird::IntroVars();

Event::Attach( eventExit, FlappyBird::KillAllPipes );