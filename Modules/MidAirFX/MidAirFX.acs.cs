// MidAirFX.acs.cs - a shockwave on your crosshair when you land a mid-air.
//
//   LONG SHOT        at $MidAir::LongShot meters or more: a scope snaps in and the distance counts up
//   DOUBLE MID-AIR   a second one within $MidAir::DoubleWindow seconds: gold, with two rings
//
// To see them without landing one, type in the console:  MidAir::Show(30);  twice quickly, or MidAir::Show(84);

$MidAir::Dir = "Modules/MidAirFX/";
$MidAir::Every = 0.03;          // seconds per frame
$MidAir::LongShot = 60;         // meters
$MidAir::DoubleWindow = 6;      // seconds

function MidAir::Init() {
	if ( $MidAir::Loaded )
		return;
	$MidAir::Loaded = true;

	Hud::New("MidAir::Container", 0, 0, 256, 256, MidAir::Wake, MidAir::Sleep);
	newObject("MidAir::Scope", FearGuiFormattedText, 0, 0, 256, 256);
	newObject("MidAir::Ring", FearGuiFormattedText, 0, 0, 256, 256);
	newObject("MidAir::Word", FearGuiFormattedText, 8, 36, 240, 60);
	newObject("MidAir::Dist", FearGuiFormattedText, 88, 172, 130, 48);
	Hud::Add("MidAir::Container", "MidAir::Scope");
	Hud::Add("MidAir::Container", "MidAir::Ring");
	Hud::Add("MidAir::Container", "MidAir::Word");
	Hud::Add("MidAir::Container", "MidAir::Dist");
}

function MidAir::Wake() { MidAir::Clear(); }
function MidAir::Sleep() { MidAir::Clear(); }

function MidAir::Clear() {
	Schedule::Cancel("MidAir");
	Control::SetValue("MidAir::Scope", "");
	Control::SetValue("MidAir::Ring", "");
	Control::SetValue("MidAir::Word", "");
	Control::SetValue("MidAir::Dist", "");
}

function MidAir::Image(%name) {
	return "<B0,0:" @ $MidAir::Dir @ "maf_" @ %name @ ".png>";
}

// the distance under the crosshair, centered; big gold digits for a long shot
function MidAir::Distance(%meters) {
	%set = "d";
	%wide = 20;
	%m = "m";
	if ( $MidAir::Long ) {
		%set = "l";
		%wide = 28;
		%m = "lm";
	}
	%out = "";
	%len = String::len(%meters);
	for ( %i = 0; %i < %len; %i++ )
		%out = %out @ MidAir::Image(%set @ String::getSubStr(%meters, %i, 1));
	%c = Control::getId("MidAir::Dist");
	%c.position = (128 - floor((%len * %wide + %wide + 5) / 2)) @ " 172";
	%c.extent = "130 48";
	Control::SetValue("MidAir::Dist", %out @ MidAir::Image(%m));
}

// play it for a mid-air of %meters
function MidAir::Show(%meters) {
	// center on the screen, whatever its size
	%screen = Control::getExtent("playGui");
	%c = Control::getId("MidAir::Container");
	%c.position = floor((getWord(%screen, 0) - 256) / 2) @ " " @ floor((getWord(%screen, 1) - 256) / 2);

	MidAir::Clear();
	%now = getSimTime();
	$MidAir::Double = false;
	if ( $MidAir::Last != "" && %now >= $MidAir::Last && %now - $MidAir::Last <= $MidAir::DoubleWindow )
		$MidAir::Double = true;
	$MidAir::Last = %now;

	$MidAir::Meters = %meters;
	$MidAir::Long = false;
	if ( %meters >= $MidAir::LongShot )
		$MidAir::Long = true;
	$MidAir::Frames = 40;            // the whole effect is this many frames
	if ( $MidAir::Long )
		$MidAir::Frames = 60;
	if ( !$MidAir::Long )
		MidAir::Distance(%meters);

	$MidAir::Frame = 0;
	MidAir::Tick();
}

function MidAir::Tick() {
	%f = $MidAir::Frame;
	%end = $MidAir::Frames;
	if ( %f >= %end ) {
		MidAir::Clear();
		return;
	}

	// the ring: 16 pictures (gold for a double), then nothing
	%ring = "r";
	if ( $MidAir::Double )
		%ring = "g";
	if ( %f < 16 )
		Control::SetValue("MidAir::Ring", MidAir::Image(%ring @ %f));
	else if ( %f == 16 )
		Control::SetValue("MidAir::Ring", "");

	// long shot: the scope snaps in and stays, and the distance counts up
	if ( $MidAir::Long ) {
		if ( %f < 10 )
			Control::SetValue("MidAir::Scope", MidAir::Image("z" @ %f));
		if ( %f == %end - 8 )
			Control::SetValue("MidAir::Scope", "");
		if ( %f <= 24 )
			MidAir::Distance(floor($MidAir::Meters * %f / 24 + 0.5));
	}

	// the word: punch in (0 to 2), hold (3), fade at the end (4 to 6)
	%set = "w";
	if ( $MidAir::Long )
		%set = "y";
	if ( $MidAir::Double )
		%set = "x";
	%w = 3;
	if ( %f < 3 )
		%w = %f;
	if ( %f >= %end - 6 )
		%w = 4 + floor((%f - (%end - 6)) / 2);
	Control::SetValue("MidAir::Word", MidAir::Image(%set @ %w));

	$MidAir::Frame = %f + 1;
	Schedule::Add("MidAir::Tick();", $MidAir::Every, "MidAir");
}

// the server says "NAME lands [ 57 meter ] mid-air on VICTIM!", some servers
// "You just hit a [ 49 meter ] mid-air on VICTIM!"
// eventServerMessage is only the server's own messages, so chat can't set it off
function MidAir::onMessage(%msg) {
	if ( String::findSubStr(%msg, "mid-air on ") == -1 )
		return;
	if ( String::findSubStr(%msg, Client::getName(getManagerId()) @ " lands [ ") != 0
		&& String::findSubStr(%msg, "You just hit a [ ") != 0 )
		return;             // somebody else's
	%start = String::findSubStr(%msg, "[ ") + 2;
	%end = String::findSubStr(%msg, " meter");
	MidAir::Show(floor(String::getSubStr(%msg, %start, %end - %start)));
}

MidAir::Init();

Event::Attach( eventServerMessage, MidAir::onMessage );
