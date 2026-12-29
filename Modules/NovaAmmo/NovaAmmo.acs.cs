// NovaAmmo.acs.cs - Retro Nova ammo: a small starburst that loses its rays as you fire.
// It shows with any weapon that uses ammo, and hides for the rest. Drag it like any other HUD.
// The game does not tell scripts how much you can carry, so "full" is the most you have had
// with that weapon since you died, and at least what light armor carries.

$NovaAmmo::Dir = "Modules/NovaAmmo/";
$NovaAmmo::Low = 0.2;           // coral at this much of full, or less
$NovaAmmo::Rays = 40;

// what each weapon fires, and what light armor carries of it
$NovaAmmo::Item["Chaingun"] = "Bullet";
$NovaAmmo::Item["Plasma Gun"] = "Plasma Bolt";
$NovaAmmo::Item["Disc Launcher"] = "Disc";
$NovaAmmo::Item["Grenade Launcher"] = "Grenade Ammo";
$NovaAmmo::Item["Mortar"] = "Mortar Ammo";
$NovaAmmo::Light["Chaingun"] = 100;
$NovaAmmo::Light["Plasma Gun"] = 30;
$NovaAmmo::Light["Disc Launcher"] = 15;
$NovaAmmo::Light["Grenade Launcher"] = 10;
$NovaAmmo::Light["Mortar"] = 10;

function NovaAmmo::Init() {
	if ( $NovaAmmo::Loaded )
		return;
	$NovaAmmo::Loaded = true;
	$NovaAmmo::Life = 0;
	Hud::New("NovaAmmo::Container", 466, 640, 92, 92, NovaAmmo::Wake, NovaAmmo::Sleep);
	NovaAmmo::Add("Ring", 0, 0, 92, 92);
	NovaAmmo::Add("Flash", 0, 0, 92, 92);
	for ( %i = 0; %i < 3; %i++ )
		NovaAmmo::Add("Digit" @ %i, 26 + %i * 13, 34, 14, 24);
	Event::Attach(eventClientDied, NovaAmmo::Died);
}

function NovaAmmo::Add(%name, %x, %y, %w, %h) {
	$NovaAmmo::Id[%name] = newObject("NovaAmmo::" @ %name, FearGuiFormattedText, %x, %y, %w, %h);
	Hud::Add("NovaAmmo::Container", "NovaAmmo::" @ %name);
}

// put a picture in a control, only when it changes ("" empties it)
function NovaAmmo::Draw(%name, %img) {
	if ( String::Compare($NovaAmmo::Shown[%name], %img) == 0 )
		return;
	$NovaAmmo::Shown[%name] = %img;
	if ( String::Compare(%img, "") != 0 )
		%img = "<B0,0:" @ $NovaAmmo::Dir @ "na_" @ %img @ ".png>";
	Control::SetValue("NovaAmmo::" @ %name, %img);
}

function NovaAmmo::Wake() {
	// bottom middle, until you drag it somewhere
	if ( $pref::hudPositions["NovaAmmo::Container"] == "" ) {
		%size = Control::getExtent("playGui");
		%c = $Hud::Huds["NovaAmmo::Container"];
		%c.position = floor(getWord(%size, 0) / 2 - 46) @ " " @ (getWord(%size, 1) - 128);
	}
	NovaAmmo::Show("");
	NovaAmmo::Tick();
}

function NovaAmmo::Sleep() { Schedule::Cancel("NovaAmmo"); }

// a new life starts "full" over again
function NovaAmmo::Died(%cl) {
	if ( %cl == getManagerId() )
		$NovaAmmo::Life++;
}

function NovaAmmo::Show(%gun) {
	$NovaAmmo::Gun = %gun;
	$NovaAmmo::Ammo = -1;
	$NovaAmmo::Lit = 0;         // the rays sweep in from none
	$NovaAmmo::Hit = 0;
	NovaAmmo::Draw("Flash", "");
	%c = $Hud::Huds["NovaAmmo::Container"];
	%c.visible = "False";
	if ( String::Compare(%gun, "") != 0 )
		%c.visible = "True";
}

function NovaAmmo::Tick() {
	%gun = getItemDesc(getMountedItem(0));
	if ( $NovaAmmo::Item[%gun] == "" )
		%gun = "";
	if ( String::Compare(%gun, $NovaAmmo::Gun) != 0 )
		NovaAmmo::Show(%gun);
	%wait = 0.1;
	if ( String::Compare(%gun, "") != 0 ) {
		%wait = 0.02;
		NovaAmmo::Count(%gun, getItemCount($NovaAmmo::Item[%gun]));
		NovaAmmo::Rays();
	}
	Schedule::Add("NovaAmmo::Tick();", %wait, "NovaAmmo");
}

function NovaAmmo::Count(%gun, %ammo) {
	%was = $NovaAmmo::Ammo;
	if ( %ammo == %was )
		return;
	$NovaAmmo::Ammo = %ammo;
	%key = %gun @ $NovaAmmo::Life;
	if ( $NovaAmmo::Max[%key] == "" )
		$NovaAmmo::Max[%key] = $NovaAmmo::Light[%gun];
	if ( %ammo > $NovaAmmo::Max[%key] )
		$NovaAmmo::Max[%key] = %ammo;
	%part = %ammo / $NovaAmmo::Max[%key];

	$NovaAmmo::Goal = floor(%part * $NovaAmmo::Rays + 0.99);
	$NovaAmmo::Set = "n";
	if ( %part <= $NovaAmmo::Low )
		$NovaAmmo::Set = "c";
	// one to three less is a shot: light up the ray that is going out
	if ( %was > %ammo && %was - %ammo <= 3 ) {
		$NovaAmmo::Hit = getSimTime();
		$NovaAmmo::Ray = floor(%part * $NovaAmmo::Rays);
	}

	%len = String::len(%ammo);
	for ( %i = 0; %i < 3; %i++ ) {
		%img = "";
		if ( %i < %len )
			%img = $NovaAmmo::Set @ String::getSubStr(%ammo, %i, 1);
		NovaAmmo::Draw("Digit" @ %i, %img);
		%c = $NovaAmmo::Id["Digit" @ %i];
		%c.position = floor(46 - %len * 6.5 + %i * 13) @ " 34";
	}
}

// move the ring toward the ammo you have, and fade the flash
function NovaAmmo::Rays() {
	%lit = $NovaAmmo::Lit;
	%goal = $NovaAmmo::Goal;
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
	$NovaAmmo::Lit = %lit;
	if ( String::Compare($NovaAmmo::Set, "c") == 0 ) {
		if ( %lit > 8 )
			%lit = 8;
		NovaAmmo::Draw("Ring", "l" @ %lit);
	}
	else
		NovaAmmo::Draw("Ring", "r" @ %lit);

	%t = getSimTime() - $NovaAmmo::Hit;
	%img = "";
	if ( $NovaAmmo::Hit > 0 && %t < 0.14 ) {
		%fade = 0;
		if ( %t > 0.07 )
			%fade = 1;
		%img = "f" @ $NovaAmmo::Ray @ "_" @ %fade;
	}
	NovaAmmo::Draw("Flash", %img);
}

NovaAmmo::Init();
