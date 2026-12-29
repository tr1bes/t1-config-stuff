// FlagBlow.acs.cs - a big celebration when a flag is captured: gold for your team, red for theirs.
//
// To see it without a capture, type in the console:  FlagBlow::Show("g", "PlayerName");   ("r" for theirs)

$FlagBlow::Dir = "Modules/FlagBlow/";
$FlagBlow::Every = 0.04;     // seconds per frame
$FlagBlow::Frames = 70;      // the whole show is this many frames

function FlagBlow::Init() {
	if ( $FlagBlow::Loaded )
		return;
	$FlagBlow::Loaded = true;

	Hud::New("FlagBlow::Container", 0, 0, 256, 310, FlagBlow::Wake, FlagBlow::Sleep);
	newObject("FlagBlow::Rays",   FearGuiFormattedText, 0, 0,   256, 256);
	newObject("FlagBlow::Badge",  FearGuiFormattedText, 0, 0,   256, 256);
	newObject("FlagBlow::Sparks", FearGuiFormattedText, 0, 0,   256, 256);
	newObject("FlagBlow::Banner", FearGuiFormattedText, 0, 214, 256, 48);
	newObject("FlagBlow::Name",   FearGuiFormattedText, 0, 268, 256, 20);
	Hud::Add("FlagBlow::Container", "FlagBlow::Rays");
	Hud::Add("FlagBlow::Container", "FlagBlow::Badge");
	Hud::Add("FlagBlow::Container", "FlagBlow::Sparks");
	Hud::Add("FlagBlow::Container", "FlagBlow::Banner");
	Hud::Add("FlagBlow::Container", "FlagBlow::Name");
}

function FlagBlow::Wake() { FlagBlow::Clear(); }
function FlagBlow::Sleep() { FlagBlow::Clear(); }

function FlagBlow::Clear() {
	Schedule::Cancel("FlagBlow");
	Control::SetValue("FlagBlow::Rays", "");
	Control::SetValue("FlagBlow::Badge", "");
	Control::SetValue("FlagBlow::Sparks", "");
	Control::SetValue("FlagBlow::Banner", "");
	Control::SetValue("FlagBlow::Name", "");
}

// show picture %name in the control %ctl ("" for nothing)
function FlagBlow::Pic(%ctl, %name) {
	if ( %name == "" )
		Control::SetValue("FlagBlow::" @ %ctl, "");
	else
		Control::SetValue("FlagBlow::" @ %ctl, "<B0,0:" @ $FlagBlow::Dir @ "cap_" @ $FlagBlow::Set @ "_" @ %name @ ".png>");
}

// %set is "g" or "r", %who is the player who capped
function FlagBlow::Show(%set, %who) {
	%screen = Control::getExtent("playGui");
	%y = floor(getWord(%screen, 1) * 0.27) - 128;       // above the crosshair
	if ( %y < 0 )
		%y = 0;
	%c = Control::getId("FlagBlow::Container");
	%c.position = floor((getWord(%screen, 0) - 256) / 2) @ " " @ %y;

	FlagBlow::Clear();
	$FlagBlow::Set = %set;
	$FlagBlow::Who = %who;
	$FlagBlow::Frame = 0;
	FlagBlow::Tick();
}

function FlagBlow::Tick() {
	%f = $FlagBlow::Frame;
	%end = $FlagBlow::Frames;
	if ( %f >= %end ) {
		FlagBlow::Clear();
		return;
	}

	// the badge slams in (0 to 4), sits there, and fades (5 and 6)
	if ( %f <= 4 )
		FlagBlow::Pic("Badge", "badge" @ %f);
	else if ( %f == %end - 4 )
		FlagBlow::Pic("Badge", "badge5");
	else if ( %f == %end - 2 )
		FlagBlow::Pic("Badge", "badge6");

	// spinning rays from the moment it lands
	if ( %f >= 2 && %f < %end - 5 )
		FlagBlow::Pic("Rays", "ray" @ ((%f - 2) % 6));
	else
		FlagBlow::Pic("Rays", "");

	// sparks: one burst when it lands and a second one halfway through
	%s = -1;
	if ( %f >= 2 && %f < 20 )
		%s = %f - 2;
	if ( %f >= 34 && %f < 52 )
		%s = %f - 34;
	if ( %s >= 0 )
		FlagBlow::Pic("Sparks", "spark" @ %s);
	else
		FlagBlow::Pic("Sparks", "");

	if ( %f == 5 ) {
		FlagBlow::Pic("Banner", "banner");
		Control::SetValue("FlagBlow::Name", "<jc><f2>" @ $FlagBlow::Who);
	}
	if ( %f == %end - 4 ) {
		FlagBlow::Pic("Banner", "");
		Control::SetValue("FlagBlow::Name", "");
	}

	$FlagBlow::Frame = %f + 1;
	Schedule::Add("FlagBlow::Tick();", $FlagBlow::Every, "FlagBlow");
}

// %team is the team whose flag was captured, %cl is who capped it
function FlagBlow::onCap(%team, %cl) {
	%set = "g";
	if ( %team == Team::Friendly() )
		%set = "r";
	FlagBlow::Show(%set, Client::getName(%cl));
}

FlagBlow::Init();

Event::Attach( eventFlagCap, FlagBlow::onCap );
