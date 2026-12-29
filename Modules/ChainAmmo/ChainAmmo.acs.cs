// ChainAmmo.acs.cs - a chaingun ammo panel that throws a brass casing for every shot.
// It shows while the chaingun is in your hands. Drag it like any other HUD.
// To see a casing without firing, type in the console:  ChainAmmo::Eject();

$ChainAmmo::Dir = "Modules/ChainAmmo/";
$ChainAmmo::Every = 0.02;       // seconds per step while the chaingun is out
$ChainAmmo::Shells = 8;         // casings in the air at once
$ChainAmmo::Gravity = 900;      // pixels a second, each second

function ChainAmmo::Init() {
	if ( $ChainAmmo::Loaded )
		return;
	$ChainAmmo::Loaded = true;
	$ChainAmmo::Max = 100;

	Hud::New("ChainAmmo::Container", 60, 560, 490, 200, ChainAmmo::Wake, ChainAmmo::Sleep);
	ChainAmmo::Add("Panel", 12, 108, 324, 88);
	ChainAmmo::Add("Max", 0, 140, 48, 16);
	for ( %i = 0; %i < 3; %i++ )
		ChainAmmo::Add("Digit" @ %i, 214 + %i * 25, 116, 25, 42);
	for ( %i = 0; %i < $ChainAmmo::Shells; %i++ )
		ChainAmmo::Add("Shell" @ %i, 0, 0, 24, 24);

	// the bar is a full picture in a box that gets narrower. Both colors are loaded here and shown
	// or hidden later: a picture set after the box has shrunk does not draw.
	$ChainAmmo::Clip = newObject("ChainAmmo::Clip", SimGui::Control, 214, 163, 80, 4);
	ChainAmmo::Bar("n");
	ChainAmmo::Bar("l");
	Hud::Add("ChainAmmo::Container", "ChainAmmo::Clip");
	ChainAmmo::Draw("Panel", "panel");
}

function ChainAmmo::Add(%name, %x, %y, %w, %h) {
	$ChainAmmo::Id[%name] = newObject("ChainAmmo::" @ %name, FearGuiFormattedText, %x, %y, %w, %h);
	Hud::Add("ChainAmmo::Container", "ChainAmmo::" @ %name);
}

function ChainAmmo::Bar(%set) {
	$ChainAmmo::Id["Bar" @ %set] = newObject("ChainAmmo::Bar" @ %set, FearGuiFormattedText, 0, 0, 80, 4);
	addToSet("ChainAmmo::Clip", "ChainAmmo::Bar" @ %set);
	ChainAmmo::Draw("Bar" @ %set, "bar" @ %set);
}

function ChainAmmo::Visible(%c, %on) {
	%c.visible = "False";
	if ( %on )
		%c.visible = "True";
}

function ChainAmmo::Image(%name) { return "<B0,0:" @ $ChainAmmo::Dir @ "ca_" @ %name @ ".png>"; }

// put a picture in a control, only when it changes ("" empties it)
function ChainAmmo::Draw(%name, %img) {
	if ( String::Compare($ChainAmmo::Shown[%name], %img) == 0 )
		return;
	$ChainAmmo::Shown[%name] = %img;
	if ( String::Compare(%img, "") != 0 )
		%img = ChainAmmo::Image(%img);
	Control::SetValue("ChainAmmo::" @ %name, %img);
}

function ChainAmmo::Move(%name, %x, %y) {
	%c = $ChainAmmo::Id[%name];
	%c.position = floor(%x) @ " " @ floor(%y);
}

function ChainAmmo::Wake() {
	// bottom left, until you drag it somewhere
	if ( $pref::hudPositions["ChainAmmo::Container"] == "" ) {
		%c = $Hud::Huds["ChainAmmo::Container"];
		%c.position = "60 " @ (getWord(Control::getExtent("playGui"), 1) - 200);
	}
	ChainAmmo::Show(false);
	ChainAmmo::Tick();
}

function ChainAmmo::Sleep() { Schedule::Cancel("ChainAmmo"); }

function ChainAmmo::Show(%on) {
	$ChainAmmo::On = %on;
	$ChainAmmo::Ammo = -1;
	for ( %i = 0; %i < $ChainAmmo::Shells; %i++ ) {
		$ChainAmmo::Live[%i] = false;
		ChainAmmo::Draw("Shell" @ %i, "");
	}
	ChainAmmo::Visible($Hud::Huds["ChainAmmo::Container"], %on);
}

function ChainAmmo::Tick() {
	%on = String::Compare(getItemDesc(getMountedItem(0)), "Chaingun") == 0;
	if ( %on != $ChainAmmo::On )
		ChainAmmo::Show(%on);
	%wait = 0.1;
	if ( %on ) {
		%wait = $ChainAmmo::Every;
		ChainAmmo::Count(getItemCount("Bullet"));
		ChainAmmo::Fly();
	}
	Schedule::Add("ChainAmmo::Tick();", %wait, "ChainAmmo");
}

// show %ammo; a drop of one to three is shots, so throw that many casings
function ChainAmmo::Count(%ammo) {
	%was = $ChainAmmo::Ammo;
	%now = getSimTime();
	if ( %ammo != %was ) {
		$ChainAmmo::Ammo = %ammo;
		if ( %ammo > $ChainAmmo::Max )
			$ChainAmmo::Max = %ammo;
		if ( %was - %ammo <= 3 )
			for ( %i = %ammo; %i < %was; %i++ )
				ChainAmmo::Eject();

		%set = "n";
		if ( %ammo <= $ChainAmmo::Max * 0.2 )
			%set = "l";                 // red when low
		%len = String::len(%ammo);
		for ( %i = 0; %i < 3; %i++ ) {
			%img = "";
			if ( %i < %len )
				%img = %set @ String::getSubStr(%ammo, %i, 1);
			if ( String::Compare($ChainAmmo::Shown["Digit" @ %i], %img) != 0 )
				$ChainAmmo::Drop[%i] = %now;
			ChainAmmo::Draw("Digit" @ %i, %img);
		}

		%text = ChainAmmo::Image("sl");
		for ( %i = 0; %i < String::len($ChainAmmo::Max); %i++ )
			%text = %text @ ChainAmmo::Image("s" @ String::getSubStr($ChainAmmo::Max, %i, 1));
		Control::SetValue("ChainAmmo::Max", %text);
		ChainAmmo::Move("Max", 219 + %len * 25, 140);

		ChainAmmo::Visible($ChainAmmo::Id["Barn"], String::Compare(%set, "n") == 0);
		ChainAmmo::Visible($ChainAmmo::Id["Barl"], String::Compare(%set, "l") == 0);
		%c = $ChainAmmo::Clip;
		%c.extent = floor(80 * %ammo / $ChainAmmo::Max + 0.5) @ " 4";
	}
	// a digit that changed drops into place
	for ( %i = 0; %i < 3; %i++ ) {
		%left = 1 - (%now - $ChainAmmo::Drop[%i]) / 0.12;
		if ( %left < 0 )
			%left = 0;
		ChainAmmo::Move("Digit" @ %i, 214 + %i * 25, 116 - 9 * %left * %left);
	}
}

// throw one casing out of the right side of the number
function ChainAmmo::Eject() {
	%i = $ChainAmmo::Next;
	$ChainAmmo::Next = (%i + 1) % $ChainAmmo::Shells;
	$ChainAmmo::Live[%i] = true;
	$ChainAmmo::Born[%i] = getSimTime();
	$ChainAmmo::VX[%i] = 130 + 90 * getRandom();
	$ChainAmmo::VY[%i] = -190 - 90 * getRandom();
	$ChainAmmo::Spin[%i] = 13 + 18 * getRandom();      // pictures a second, 16 to a turn
}

function ChainAmmo::Fly() {
	%now = getSimTime();
	for ( %i = 0; %i < $ChainAmmo::Shells; %i++ ) {
		if ( !$ChainAmmo::Live[%i] )
			continue;
		%t = %now - $ChainAmmo::Born[%i];
		%y = 118 + $ChainAmmo::VY[%i] * %t + $ChainAmmo::Gravity / 2 * %t * %t;
		if ( %y > 196 ) {
			$ChainAmmo::Live[%i] = false;
			ChainAmmo::Draw("Shell" @ %i, "");
			continue;
		}
		%fade = 0;
		if ( %y > 170 )
			%fade = 1;
		if ( %y > 184 )
			%fade = 2;
		ChainAmmo::Move("Shell" @ %i, 312 + $ChainAmmo::VX[%i] * %t, %y);
		ChainAmmo::Draw("Shell" @ %i, "c" @ %fade @ "_" @ (floor(%t * $ChainAmmo::Spin[%i]) % 16));
	}
}

ChainAmmo::Init();
