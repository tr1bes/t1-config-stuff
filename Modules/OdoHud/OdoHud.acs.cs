// OdoHud.acs.cs - your speed in km/h on rolling wheels, like a car's mileage counter.
// Each digit is a tall strip (0-9, then 0) behind a small window. The window stays put
// and the strip slides.

$OdoHud::Dir = "Modules/OdoHud/";
$OdoHud::Ease = 0.08;       // how much of the way to the real speed it rolls each update

function OdoHud::Init() {
	if ( $OdoHud::Loaded )
		return;
	$OdoHud::Loaded = true;

	Hud::New::Shaded("OdoHud::Container", 420, 330, 102, 32, OdoHud::Wake, OdoHud::Sleep);

	for ( %i = 0; %i < 3; %i++ ) {
		newObject("OdoHud::Window" @ %i, SimGui::Control, 8 + %i * 18, 5, 16, 22);
		newObject("OdoHud::Strip" @ %i, FearGuiFormattedText, 0, 0, 16, 242);
		addToSet("OdoHud::Window" @ %i, "OdoHud::Strip" @ %i);
		Hud::Add("OdoHud::Container", "OdoHud::Window" @ %i);
		Control::SetValue("OdoHud::Strip" @ %i, "<B0,0:" @ $OdoHud::Dir @ "odo_strip.png>");
	}
	newObject("OdoHud::Unit", FearGuiFormattedText, 64, 9, 34, 14);
	Hud::Add("OdoHud::Container", "OdoHud::Unit");
	Control::SetValue("OdoHud::Unit", "<f1>km/h");
}

// slide wheel %i so that digit %d shows; 4.5 is halfway from 4 to 5
function OdoHud::Wheel(%i, %d) {
	%s = Control::getId("OdoHud::Strip" @ %i);
	%s.position = "0 " @ (0 - floor(%d * 22 + 0.5));
}

function OdoHud::Wake() {
	OdoHud::Tick();
}

function OdoHud::Sleep() {
	Schedule::Cancel("OdoHud");
}

function OdoHud::Tick() {
	%kmh = $Speed * 3.6;
	if ( $OdoHud::Fake != "" )          // a test speed in km/h
		%kmh = $OdoHud::Fake;

	%kmh = floor(%kmh + 0.5);        // aim at a whole number so the wheels stop squarely on a digit

	$OdoHud::Shown += (%kmh - $OdoHud::Shown) * $OdoHud::Ease;
	if ( $OdoHud::Shown - %kmh < 0.05 && %kmh - $OdoHud::Shown < 0.05 )
		$OdoHud::Shown = %kmh;
	%v = $OdoHud::Shown;

	// a wheel only turns while the one to its right goes from 9 back to 0
	%ones = %v - floor(%v / 10) * 10;
	%tens = floor(%v / 10) - floor(%v / 100) * 10;
	if ( %ones > 9 )
		%tens += %ones - 9;
	%hundreds = floor(%v / 100);
	%low = %v - %hundreds * 100;
	if ( %low > 99 )
		%hundreds += %low - 99;

	OdoHud::Wheel(0, %hundreds);
	OdoHud::Wheel(1, %tens);
	OdoHud::Wheel(2, %ones);

	Schedule::Add("OdoHud::Tick();", 0.01, "OdoHud");
}

OdoHud::Init();
