// SpeedTrace.acs.cs - your speed over the last 10 seconds, as 50 thin bars. The newest is on the
// right and they slide left. Made to sit under SpeedHud.
//
// Each bar is one image control; the script picks the picture that is as tall as the speed. A bar's
// color shows how fast you were.

$SpeedTrace::Dir = "Modules/SpeedTrace/";
$SpeedTrace::Max = 200;        // km/h at the top of the graph
$SpeedTrace::Every = 0.2;      // seconds per bar (50 bars)

function SpeedTrace::Init() {
	if ( $SpeedTrace::Loaded )
		return;
	$SpeedTrace::Loaded = true;

	Hud::New("SpeedTrace::Container", 395, 530, 240, 80, SpeedTrace::Wake, SpeedTrace::Sleep);

	newObject("SpeedTrace::Bg", FearGuiFormattedText, 0, 0, 240, 80);
	Hud::Add("SpeedTrace::Container", "SpeedTrace::Bg");
	Control::SetValue("SpeedTrace::Bg", "<B0,0:" @ $SpeedTrace::Dir @ "spt_bg.png>");

	for ( %i = 0; %i < 50; %i++ ) {
		newObject("SpeedTrace::Bar" @ %i, FearGuiFormattedText, 30 + %i * 4, 14, 8, 52);
		Hud::Add("SpeedTrace::Container", "SpeedTrace::Bar" @ %i);
		$SpeedTrace::Value[%i] = 0;
	}
}

// bar %i, %h pixels tall (1 to 52)
function SpeedTrace::Bar(%i, %h) {
	if ( %h == $SpeedTrace::Height[%i] )
		return;
	$SpeedTrace::Height[%i] = %h;
	Control::SetValue("SpeedTrace::Bar" @ %i, "<B0,0:" @ $SpeedTrace::Dir @ "spt_h" @ %h @ ".png>");
}

function SpeedTrace::Wake() {
	for ( %i = 0; %i < 50; %i++ )
		$SpeedTrace::Height[%i] = -1;     // draw everything again
	SpeedTrace::Tick();
}

function SpeedTrace::Sleep() {
	Schedule::Cancel("SpeedTrace");
}

function SpeedTrace::Tick() {
	%kmh = $Speed * 3.6;
	if ( $SpeedTrace::Fake != "" )        // a test speed in km/h
		%kmh = $SpeedTrace::Fake;

	// everything moves one bar left, the newest goes on the right
	for ( %i = 0; %i < 49; %i++ )
		$SpeedTrace::Value[%i] = $SpeedTrace::Value[%i + 1];
	$SpeedTrace::Value[49] = %kmh;

	for ( %i = 0; %i < 50; %i++ ) {
		%h = floor(52 * $SpeedTrace::Value[%i] / $SpeedTrace::Max + 0.5);
		if ( %h > 52 )
			%h = 52;
		if ( %h < 1 )
			%h = 1;
		SpeedTrace::Bar(%i, %h);
	}
	Schedule::Add("SpeedTrace::Tick();", $SpeedTrace::Every, "SpeedTrace");
}

SpeedTrace::Init();
