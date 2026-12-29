// Vitals.acs.cs - Retro Nova armor and energy bars, in two styles:
//   Vitals::Style("wings");    either side of Eclipse, and they follow it when you drag it
//   Vitals::Style("stack");    one above the other in the bottom left corner
// Type either one in the console; the game remembers it. Armor you just lost flashes white,
// then drains away. To move the bars, drag the armor one: energy follows it.

$Vitals::Dir = "Modules/Vitals/";
$Vitals::Low = 30;              // armor turns pink at this, or less
$Vitals::Long = 200;            // bar length in pixels, as drawn in the pictures

function Vitals::Init() {
	if ( $Vitals::Loaded )
		return;
	$Vitals::Loaded = true;
	if ( $pref::Vitals::Style == "" )
		$pref::Vitals::Style = "wings";
	Hud::New("Vitals::Armor", 20, 660, 270, 44, Vitals::Wake, Vitals::Sleep);
	Hud::New("Vitals::Energy", 20, 688, 270, 44, Vitals::Idle, Vitals::Idle);
	Vitals::Build("Armor");
	Vitals::Build("Energy");
}

// a bar is a full length picture inside a window that is only as wide as what you have
function Vitals::Build(%b) {
	Vitals::Add(%b, "Track", 226, 22);
	Vitals::Window(%b, "Ghost");
	Vitals::Window(%b, "Fill");
	Vitals::Add(%b, "Tip", 6, 18);
	for ( %i = 0; %i < 3; %i++ )
		Vitals::Add(%b, "Digit" @ %i, 16, 22);
	Vitals::Draw(%b @ "Track", "track");
	Vitals::Draw(%b @ "Ghost", "ghost");
	Vitals::Draw(%b @ "Tip", "tip");
}

function Vitals::Add(%b, %part, %w, %h) {
	$Vitals::Id[%b @ %part] = newObject("Vitals::" @ %b @ %part, FearGuiFormattedText, 0, 0, %w, %h);
	Hud::Add("Vitals::" @ %b, "Vitals::" @ %b @ %part);
}

function Vitals::Window(%b, %part) {
	%n = %b @ %part;
	$Vitals::Id[%n @ "Win"] = newObject("Vitals::" @ %n @ "Win", SimGui::Control, 0, 0, 226, 22);
	$Vitals::Id[%n @ "In"] = newObject("Vitals::" @ %n @ "In", SimGui::Control, 0, 0, 226, 22);
	$Vitals::Id[%n] = newObject("Vitals::" @ %n, FearGuiFormattedText, 0, 0, 226, 22);
	addToSet("Vitals::" @ %n @ "In", "Vitals::" @ %n);
	addToSet("Vitals::" @ %n @ "Win", "Vitals::" @ %n @ "In");
	Hud::Add("Vitals::" @ %b, "Vitals::" @ %n @ "Win");
}

// put a picture in a control, only when it changes ("" empties it)
function Vitals::Draw(%name, %img) {
	if ( String::Compare($Vitals::Shown[%name], %img) == 0 )
		return;
	$Vitals::Shown[%name] = %img;
	if ( String::Compare(%img, "") != 0 )
		%img = "<B0,0:" @ $Vitals::Dir @ "vt_" @ %img @ ".png>";
	Control::SetValue("Vitals::" @ %name, %img);
}

function Vitals::Move(%name, %x, %y) {
	%at = floor(%x) @ " " @ floor(%y);
	if ( String::Compare($Vitals::At[%name], %at) == 0 )
		return;
	$Vitals::At[%name] = %at;
	%c = $Vitals::Id[%name];
	%c.position = %at;
}

function Vitals::Style(%style) {
	$pref::Vitals::Style = %style;
	Vitals::Home();
}

// where each style starts out
function Vitals::Home() {
	%size = Control::getExtent("playGui");
	%c = $Hud::Huds["Vitals::Armor"];
	if ( Vitals::Wings() )
		%c.position = floor(getWord(%size, 0) / 2 - 307) @ " " @ (getWord(%size, 1) - 106);
	else
		%c.position = "16 " @ (getWord(%size, 1) - 92);
}

function Vitals::Wings() { return String::Compare($pref::Vitals::Style, "stack") != 0; }

function Vitals::Wake() {
	if ( $pref::hudPositions["Vitals::Armor"] == "" )
		Vitals::Home();
	$Vitals::Hp = 0;            // the bars fill up from empty
	$Vitals::En = 0;
	$Vitals::Ghost = 0;
	Vitals::Tick();
}

function Vitals::Idle() { }    // the armor bar runs the energy bar too

function Vitals::Sleep() { Schedule::Cancel("Vitals"); }

function Vitals::Tick() {
	%a = $Hud::Huds["Vitals::Armor"];
	%e = $Hud::Huds["Vitals::Energy"];
	%wait = 0.1;
	if ( $Health > 0 ) {
		%wait = 0.02;
		Vitals::Place(%a, %e);
		Vitals::Values();
		%a.visible = "True";
		%e.visible = "True";
	}
	else {
		%a.visible = "False";
		%e.visible = "False";
		$Vitals::Hp = 0;
		$Vitals::En = 0;
		$Vitals::Ghost = 0;
	}
	Schedule::Add("Vitals::Tick();", %wait, "Vitals");
}

function Vitals::Place(%a, %e) {
	%ring = $Hud::Huds["Eclipse::Container"];
	if ( Vitals::Wings() && %ring != "" )
		Vitals::Put(%a, getWord(%ring.position, 0) - 255, getWord(%ring.position, 1) + 28);
	%x = getWord(%a.position, 0);
	%y = getWord(%a.position, 1);
	if ( Vitals::Wings() )
		Vitals::Put(%e, %x + 344, %y);
	else
		Vitals::Put(%e, %x, %y + 26);
}

function Vitals::Put(%c, %x, %y) {
	%at = %x @ " " @ %y;
	if ( String::Compare(%c.position, %at) != 0 )
		%c.position = %at;
}

function Vitals::Near(%now, %goal, %step) {
	if ( %now < %goal - %step )
		return %now + %step;
	if ( %now > %goal + %step )
		return %now - %step;
	return %goal;
}

function Vitals::Values() {
	%hp = floor($Health + 0.5);
	%now = getSimTime();
	// lost armor: the bar drops at once, and the white part waits a moment before it drains
	if ( %hp < $Vitals::Hp ) {
		$Vitals::Hurt = %now;
		$Vitals::Hp = %hp;
	}
	$Vitals::Hp = Vitals::Near($Vitals::Hp, %hp, 4);
	if ( $Vitals::Ghost < $Vitals::Hp )
		$Vitals::Ghost = $Vitals::Hp;
	if ( %now - $Vitals::Hurt > 0.4 )
		$Vitals::Ghost = Vitals::Near($Vitals::Ghost, $Vitals::Hp, 2);
	$Vitals::En = Vitals::Near($Vitals::En, $Energy, 4);

	%fill = "fill_o";
	%set = "n";
	if ( %hp <= $Vitals::Low || ($Vitals::Hurt > 0 && %now - $Vitals::Hurt < 0.4) ) {
		%fill = "fill_p";
		%set = "p";
	}
	%wings = Vitals::Wings();
	Vitals::Bar("Armor", $Vitals::Hp, $Vitals::Ghost, %fill, %wings);
	Vitals::Bar("Energy", $Vitals::En, 0, "fill_t", false);
	Vitals::Number("Armor", %hp, %set, %wings);
	Vitals::Number("Energy", floor($Energy), "n", false);
}

// %back: fills from the right end toward the left
function Vitals::Bar(%b, %part, %ghost, %fill, %back) {
	%x = 44;
	%y = 11;
	if ( Vitals::Wings() ) {
		%y = 19;
		if ( !%back )
			%x = 0;
	}
	// a hit shakes the armor bar
	if ( $Vitals::Hurt > 0 && getSimTime() - $Vitals::Hurt < 0.2 && String::Compare(%b, "Armor") == 0 )
		%x += floor(getRandom() * 9) - 4;
	Vitals::Move(%b @ "Track", %x, %y);
	Vitals::Draw(%b @ "Fill", %fill);
	Vitals::Cut(%b @ "Fill", %part, %x, %y, %back);
	Vitals::Cut(%b @ "Ghost", %ghost, %x, %y, %back);
	%at = %part * $Vitals::Long / 100;
	if ( %back )
		%at = $Vitals::Long - %at;
	Vitals::Move(%b @ "Tip", %x + 10 + %at, %y + 2);
}

function Vitals::Cut(%name, %part, %x, %y, %back) {
	%w = 0;
	if ( %part > 0 )
		%w = 13 + floor(%part * $Vitals::Long / 100);
	if ( %part >= 100 )
		%w = 226;
	%skip = 0;
	if ( %back )
		%skip = 226 - %w;
	Vitals::Move(%name @ "Win", %x + %skip, %y);
	Vitals::Move(%name @ "In", 0 - %skip, 0);
	if ( $Vitals::Wide[%name] != %w || $Vitals::Wide[%name] == "" ) {
		$Vitals::Wide[%name] = %w;
		%c = $Vitals::Id[%name @ "Win"];
		%c.extent = %w @ " 22";
	}
}

function Vitals::Number(%b, %num, %set, %right) {
	%len = String::len(%num);
	%x = 10;                    // wings: above the end nearest the ring
	%y = 0;
	if ( %right )
		%x = 255 - %len * 10;
	if ( !Vitals::Wings() ) {   // stack: left of the bar
		%x = 46 - %len * 10;
		%y = 11;
	}
	for ( %i = 0; %i < 3; %i++ ) {
		%img = "";
		if ( %i < %len )
			%img = %set @ String::getSubStr(%num, %i, 1);
		Vitals::Draw(%b @ "Digit" @ %i, %img);
		Vitals::Move(%b @ "Digit" @ %i, %x + %i * 10, %y);
	}
}

Vitals::Init();
