// Rack.acs.cs - Retro Nova weapon list: every gun you carry and its ammo, the one in hand bigger.
// Numbers turn pink when that gun is low. Drag it like any other HUD.
// To turn off the green weapon list it replaces, press K in the game.
// The game does not tell scripts how much ammo you can carry, so "low" is a fifth of the most you
// have had with that weapon since you died, and at least what light armor carries.

$Rack::Dir = "Modules/Rack/";
$Rack::Low = 0.2;
$Rack::Small = 21;              // row heights, resting and in hand
$Rack::Big = 36;

function Rack::Init() {
	if ( $Rack::Loaded )
		return;
	$Rack::Loaded = true;
	$Rack::Life = 0;
	$Rack::Rows = 0;
	Hud::New("Rack::Container", 4, 300, 162, 240, Rack::Wake, Rack::Sleep);
	// top to bottom: the weapon, its picture, what it fires, and what light armor carries of it
	Rack::Gun("Blaster", "blaster", "", 0);
	Rack::Gun("Plasma Gun", "plasma", "Plasma Bolt", 30);
	Rack::Gun("Chaingun", "chaingun", "Bullet", 100);
	Rack::Gun("Disc Launcher", "disc", "Disc", 15);
	Rack::Gun("Grenade Launcher", "grenade", "Grenade Ammo", 10);
	Rack::Gun("Mortar", "mortar", "Mortar Ammo", 10);
	Rack::Gun("Laser Rifle", "sniper", "", 0);
	Rack::Gun("ELF Gun", "elf", "", 0);
	Rack::Gun("Targeting Laser", "target", "", 0);
	Rack::Gun("Repair Gun", "repair", "", 0);
	Rack::Add("Bar", 14, 36);
	for ( %i = 0; %i < $Rack::Rows; %i++ ) {
		Rack::Add("Gun" @ %i, 112, 44);
		for ( %d = 0; %d < 3; %d++ )
			Rack::Add("Num" @ %i @ "_" @ %d, 17, 24);
	}
	Event::Attach(eventClientDied, Rack::Died);
}

function Rack::Gun(%name, %pic, %ammo, %light) {
	%i = $Rack::Rows;
	$Rack::Name[%i] = %name;
	$Rack::Pic[%i] = %pic;
	$Rack::Ammo[%i] = %ammo;
	$Rack::Light[%i] = %light;
	$Rack::Grow[%i] = 0;        // 0 resting to 8 in hand
	$Rack::Rows++;
}

function Rack::Add(%name, %w, %h) {
	$Rack::Id[%name] = newObject("Rack::" @ %name, FearGuiFormattedText, 0, 0, %w, %h);
	Hud::Add("Rack::Container", "Rack::" @ %name);
}

// put a picture in a control, only when it changes ("" empties it)
function Rack::Draw(%name, %img) {
	if ( String::Compare($Rack::Shown[%name], %img) == 0 )
		return;
	$Rack::Shown[%name] = %img;
	if ( String::Compare(%img, "") != 0 )
		%img = "<B0,0:" @ $Rack::Dir @ "rk_" @ %img @ ".png>";
	Control::SetValue("Rack::" @ %name, %img);
}

function Rack::Move(%name, %x, %y) {
	%at = floor(%x) @ " " @ floor(%y);
	if ( String::Compare($Rack::At[%name], %at) == 0 )
		return;
	$Rack::At[%name] = %at;
	%c = $Rack::Id[%name];
	%c.position = %at;
}

function Rack::Wake() {
	// left side, until you drag it somewhere
	if ( $pref::hudPositions["Rack::Container"] == "" ) {
		%c = $Hud::Huds["Rack::Container"];
		%c.position = "4 " @ floor(getWord(Control::getExtent("playGui"), 1) / 2 - 90);
	}
	Rack::Tick();
}

function Rack::Sleep() { Schedule::Cancel("Rack"); }

// a new life starts "full" over again
function Rack::Died(%cl) {
	if ( %cl == getManagerId() )
		$Rack::Life++;
}

function Rack::Tick() {
	%hand = getItemDesc(getMountedItem(0));
	$Rack::Y = 6;
	$Rack::Moving = false;
	%bar = false;
	for ( %i = 0; %i < $Rack::Rows; %i++ ) {
		%held = String::Compare($Rack::Name[%i], %hand) == 0;
		// the item counts outlive you, so check that you are alive too
		if ( $Health > 0 && (%held || getItemCount($Rack::Name[%i]) > 0) ) {
			Rack::Row(%i, %held);
			if ( %held )
				%bar = true;
		}
		else
			Rack::Hide(%i);
	}
	if ( !%bar )
		Rack::Draw("Bar", "");
	%wait = 0.05;
	if ( $Rack::Moving )
		%wait = 0.02;
	Schedule::Add("Rack::Tick();", %wait, "Rack");
}

function Rack::Hide(%i) {
	$Rack::Grow[%i] = 0;
	Rack::Draw("Gun" @ %i, "");
	for ( %d = 0; %d < 3; %d++ )
		Rack::Draw("Num" @ %i @ "_" @ %d, "");
}

function Rack::Row(%i, %held) {
	// grow into the hand, shrink out of it
	%g = $Rack::Grow[%i];
	if ( %held && %g < 8 )
		%g++;
	if ( !%held && %g > 0 )
		%g--;
	if ( %g != $Rack::Grow[%i] )
		$Rack::Moving = true;
	$Rack::Grow[%i] = %g;
	%high = $Rack::Small + ($Rack::Big - $Rack::Small) * %g / 8;
	%mid = $Rack::Y + %high / 2;
	$Rack::Y += %high;

	%ammo = "";
	%low = false;
	if ( String::Compare($Rack::Ammo[%i], "") != 0 ) {
		%ammo = getItemCount($Rack::Ammo[%i]);
		%key = %i @ "_" @ $Rack::Life;
		if ( $Rack::Max[%key] == "" )
			$Rack::Max[%key] = $Rack::Light[%i];
		if ( %ammo > $Rack::Max[%key] )
			$Rack::Max[%key] = %ammo;
		%low = %ammo <= $Rack::Max[%key] * $Rack::Low;
		// one to three less is a shot: the gun kicks back
		%less = $Rack::Was[%i] - %ammo;
		if ( %held && %less > 0 && %less <= 3 )
			$Rack::Hit = getSimTime();
		$Rack::Was[%i] = %ammo;
	}

	%kick = 0;
	if ( %held && $Rack::Hit > 0 && getSimTime() - $Rack::Hit < 0.08 )
		%kick = 2;
	%step = floor(%g / 2);
	Rack::Draw("Gun" @ %i, $Rack::Pic[%i] @ %step);
	Rack::Move("Gun" @ %i, 50 - %kick, %mid - 22);
	Rack::Number(%i, %ammo, %low, %g > 4, %mid);

	if ( %held ) {
		%img = "bar_o";
		if ( String::Compare(%ammo, "") == 0 )
			%img = "bar_t";
		if ( %low )
			%img = "bar_p";
		Rack::Draw("Bar", %img);
		Rack::Move("Bar", 2, %mid - 18);
	}
}

function Rack::Number(%i, %num, %low, %big, %mid) {
	%set = "s";
	%w = 7;
	%up = 8;
	if ( %big ) {
		%set = "b";
		%w = 11;
		%up = 12;
	}
	if ( %low )
		%set = %set @ "p";
	else
		%set = %set @ "n";
	%len = 0;
	if ( String::Compare(%num, "") != 0 )
		%len = String::len(%num);
	for ( %d = 0; %d < 3; %d++ ) {
		%img = "";
		if ( %d < %len )
			%img = %set @ String::getSubStr(%num, %d, 1);
		Rack::Draw("Num" @ %i @ "_" @ %d, %img);
		Rack::Move("Num" @ %i @ "_" @ %d, 34 - %len * %w / 2 + %d * %w, %mid - %up);
	}
}

Rack::Init();
