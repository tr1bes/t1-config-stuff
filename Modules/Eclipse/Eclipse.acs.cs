// Eclipse.acs.cs - Retro Nova ammo and energy: light around a dark sun that shrinks as you run out.
// Guns with ammo get orange light and a count. Guns that run on energy get teal light and your
// energy in percent. It hides with empty hands. Drag it like any other HUD.
// The game does not tell scripts how much ammo you can carry, so "full" is the most you have had
// with that weapon since you died, and at least what light armor carries.

$Eclipse::Dir = "Modules/Eclipse/";
$Eclipse::Low = 0.2;            // ammo turns pink at this much of full, or less
$Eclipse::Steps = 40;           // light levels

// what each weapon fires, and what light armor carries of it
$Eclipse::Item["Chaingun"] = "Bullet";
$Eclipse::Item["Plasma Gun"] = "Plasma Bolt";
$Eclipse::Item["Disc Launcher"] = "Disc";
$Eclipse::Item["Grenade Launcher"] = "Grenade Ammo";
$Eclipse::Item["Mortar"] = "Mortar Ammo";
$Eclipse::Light["Chaingun"] = 100;
$Eclipse::Light["Plasma Gun"] = 30;
$Eclipse::Light["Disc Launcher"] = 15;
$Eclipse::Light["Grenade Launcher"] = 10;
$Eclipse::Light["Mortar"] = 10;

// these run on energy; delete a line to hide the HUD for that one
$Eclipse::Item["Blaster"] = "energy";
$Eclipse::Item["Laser Rifle"] = "energy";
$Eclipse::Item["ELF Gun"] = "energy";
$Eclipse::Item["Targeting Laser"] = "energy";
$Eclipse::Item["Repair Gun"] = "energy";

function Eclipse::Init() {
	if ( $Eclipse::Loaded )
		return;
	$Eclipse::Loaded = true;
	$Eclipse::Life = 0;
	Hud::New("Eclipse::Container", 460, 634, 104, 104, Eclipse::Wake, Eclipse::Sleep);
	Eclipse::Add("Sun", 0, 0, 104, 104);
	Eclipse::Add("Flare", 0, 0, 104, 104);
	for ( %i = 0; %i < 3; %i++ )
		Eclipse::Add("Digit" @ %i, 30 + %i * 14, 38, 16, 26);
	Event::Attach(eventClientDied, Eclipse::Died);
}

function Eclipse::Add(%name, %x, %y, %w, %h) {
	$Eclipse::Id[%name] = newObject("Eclipse::" @ %name, FearGuiFormattedText, %x, %y, %w, %h);
	Hud::Add("Eclipse::Container", "Eclipse::" @ %name);
}

// put a picture in a control, only when it changes ("" empties it)
function Eclipse::Draw(%name, %img) {
	if ( String::Compare($Eclipse::Shown[%name], %img) == 0 )
		return;
	$Eclipse::Shown[%name] = %img;
	if ( String::Compare(%img, "") != 0 )
		%img = "<B0,0:" @ $Eclipse::Dir @ "ec_" @ %img @ ".png>";
	Control::SetValue("Eclipse::" @ %name, %img);
}

function Eclipse::Wake() {
	// bottom middle, until you drag it somewhere
	if ( $pref::hudPositions["Eclipse::Container"] == "" ) {
		%size = Control::getExtent("playGui");
		%c = $Hud::Huds["Eclipse::Container"];
		%c.position = floor(getWord(%size, 0) / 2 - 52) @ " " @ (getWord(%size, 1) - 134);
	}
	Eclipse::Show("");
	Eclipse::Tick();
}

function Eclipse::Sleep() { Schedule::Cancel("Eclipse"); }

// a new life starts "full" over again
function Eclipse::Died(%cl) {
	if ( %cl == getManagerId() )
		$Eclipse::Life++;
}

function Eclipse::Show(%gun) {
	$Eclipse::Gun = %gun;
	$Eclipse::Now = -1;
	$Eclipse::Lit = 0;          // the light sweeps in from none
	$Eclipse::Hit = 0;
	Eclipse::Draw("Flare", "");
	%c = $Hud::Huds["Eclipse::Container"];
	%c.visible = "False";
	if ( String::Compare(%gun, "") != 0 )
		%c.visible = "True";
}

function Eclipse::Tick() {
	%gun = getItemDesc(getMountedItem(0));
	%item = $Eclipse::Item[%gun];
	if ( String::Compare(%item, "") == 0 )
		%gun = "";
	if ( String::Compare(%gun, $Eclipse::Gun) != 0 )
		Eclipse::Show(%gun);
	%wait = 0.1;
	if ( String::Compare(%gun, "") != 0 ) {
		%wait = 0.02;
		if ( String::Compare(%item, "energy") == 0 )
			Eclipse::Energy();
		else
			Eclipse::Ammo(%gun, getItemCount(%item));
		Eclipse::Glow();
	}
	Schedule::Add("Eclipse::Tick();", %wait, "Eclipse");
}

function Eclipse::Ammo(%gun, %ammo) {
	%was = $Eclipse::Now;
	if ( %ammo == %was )
		return;
	%key = %gun @ $Eclipse::Life;
	if ( $Eclipse::Max[%key] == "" )
		$Eclipse::Max[%key] = $Eclipse::Light[%gun];
	if ( %ammo > $Eclipse::Max[%key] )
		$Eclipse::Max[%key] = %ammo;
	%part = %ammo / $Eclipse::Max[%key];
	%sun = "r";
	%set = "n";
	if ( %part <= $Eclipse::Low ) {
		%sun = "l";
		%set = "c";
	}
	// one to three less is a shot
	Eclipse::Count(%ammo, %part, %sun, %set, %was > %ammo && %was - %ammo <= 3);
}

// $Energy is your energy in percent. Jets drain it a little at a time, a shot takes a bite.
function Eclipse::Energy() {
	%now = floor($Energy);
	%was = $Eclipse::Now;
	if ( %now == %was )
		return;
	%shot = %was - %now >= 4;
	Eclipse::Count(%now, %now / 100, "t", "n", %shot);
	if ( %shot )
		$Eclipse::Size = floor(%was / 5 + 0.5);     // a laser shot can empty you, so flare from before it
}

function Eclipse::Count(%num, %part, %sun, %set, %shot) {
	$Eclipse::Now = %num;
	$Eclipse::Goal = floor(%part * $Eclipse::Steps + 0.99);
	$Eclipse::Sun = %sun;
	if ( %shot ) {
		$Eclipse::Hit = getSimTime();
		$Eclipse::Size = floor(%part * 20 + 0.5);
	}
	%len = String::len(%num);
	for ( %i = 0; %i < 3; %i++ ) {
		%img = "";
		if ( %i < %len )
			%img = %set @ String::getSubStr(%num, %i, 1);
		Eclipse::Draw("Digit" @ %i, %img);
		%c = $Eclipse::Id["Digit" @ %i];
		%c.position = (51 - %len * 7 + %i * 14) @ " 38";
	}
}

// move the light toward where it should be, and fade the flare
function Eclipse::Glow() {
	%lit = $Eclipse::Lit;
	%goal = $Eclipse::Goal;
	if ( %lit < %goal ) {
		%lit += 3;
		if ( %lit > %goal )
			%lit = %goal;
	}
	if ( %lit > %goal ) {
		%lit -= 3;
		if ( %lit < %goal )
			%lit = %goal;
	}
	$Eclipse::Lit = %lit;
	if ( String::Compare($Eclipse::Sun, "l") == 0 && %lit > 8 )
		%lit = 8;
	Eclipse::Draw("Sun", $Eclipse::Sun @ %lit);

	%t = getSimTime() - $Eclipse::Hit;
	%img = "";
	if ( $Eclipse::Hit > 0 && %t < 0.14 ) {
		%fade = 0;
		if ( %t > 0.07 )
			%fade = 1;
		%img = "f" @ $Eclipse::Size @ "_" @ %fade;
	}
	Eclipse::Draw("Flare", %img);
}

Eclipse::Init();
