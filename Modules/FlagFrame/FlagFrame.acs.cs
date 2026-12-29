// FlagFrame.acs.cs - lightning around the edge of the screen while you carry the flag.
//
// To see it without a flag, type in the console:  FlagFrame::Start();   and  FlagFrame::Stop();

$FlagFrame::Dir = "Modules/FlagFrame/";
$FlagFrame::Every = 0.06;     // seconds per frame

function FlagFrame::Init() {
	if ( $FlagFrame::Loaded )
		return;
	$FlagFrame::Loaded = true;

	// one box per screen edge; %s is t(op), b(ottom), l(eft) or r(ight)
	for ( %k = 0; %k < 4; %k++ ) {
		%s = getWord("t b l r", %k);
		Hud::New("FlagFrame::Edge" @ %s, 0, 0, 40, 40, FlagFrame::Wake, FlagFrame::Sleep);
		for ( %i = 0; %i < 8; %i++ ) {
			if ( %k < 2 )
				newObject("FlagFrame::" @ %s @ %i, FearGuiFormattedText, %i * 256, 0, 256, 40);
			else
				newObject("FlagFrame::" @ %s @ %i, FearGuiFormattedText, 0, %i * 256, 40, 256);
			Hud::Add("FlagFrame::Edge" @ %s, "FlagFrame::" @ %s @ %i);
		}
	}
}

function FlagFrame::Wake() {
	if ( $FlagFrame::On )
		FlagFrame::Start();
}

function FlagFrame::Sleep() {
	Schedule::Cancel("FlagFrame");
}

function FlagFrame::Place(%s, %x, %y, %w, %h) {
	%c = Control::getId("FlagFrame::Edge" @ %s);
	%c.position = %x @ " " @ %y;
	%c.extent = %w @ " " @ %h;
}

function FlagFrame::Start() {
	%screen = Control::getExtent("playGui");
	%w = getWord(%screen, 0);
	%h = getWord(%screen, 1);
	FlagFrame::Place(t, 0, 0, %w, 40);
	FlagFrame::Place(b, 0, %h - 40, %w, 40);
	FlagFrame::Place(l, 0, 0, 40, %h);
	FlagFrame::Place(r, %w - 40, 0, 40, %h);
	$FlagFrame::Across = floor((%w + 255) / 256);     // how many strips reach across, and down
	$FlagFrame::Down = floor((%h + 255) / 256);
	$FlagFrame::On = true;
	FlagFrame::Tick();
}

function FlagFrame::Stop() {
	$FlagFrame::On = false;
	Schedule::Cancel("FlagFrame");
	for ( %i = 0; %i < 8; %i++ )
		for ( %k = 0; %k < 4; %k++ )
			Control::SetValue("FlagFrame::" @ getWord("t b l r", %k) @ %i, "");
}

function FlagFrame::Tick() {
	$FlagFrame::Frame++;
	for ( %k = 0; %k < 4; %k++ ) {
		%s = getWord("t b l r", %k);
		%n = $FlagFrame::Across;
		if ( %k > 1 )
			%n = $FlagFrame::Down;
		for ( %i = 0; %i < %n; %i++ ) {
			// neighbors show different pictures, so it doesn't look repeated
			%f = $FlagFrame::Frame + %i * 2 + %k;
			%f = %f - floor(%f / 6) * 6;
			Control::SetValue("FlagFrame::" @ %s @ %i, "<B0,0:" @ $FlagFrame::Dir @ "ff_" @ %s @ %f @ ".png>");
		}
	}
	Schedule::Add("FlagFrame::Tick();", $FlagFrame::Every, "FlagFrame");
}

function FlagFrame::onTake(%team, %cl) {
	if ( %cl == getManagerId() )
		FlagFrame::Start();
}

function FlagFrame::onLose(%team, %cl) {
	if ( %cl == getManagerId() )
		FlagFrame::Stop();
}

FlagFrame::Init();

Event::Attach( eventFlagGrab, FlagFrame::onTake );
Event::Attach( eventFlagPickup, FlagFrame::onTake );
Event::Attach( eventFlagDrop, FlagFrame::onLose );
Event::Attach( eventFlagCap, FlagFrame::onLose );
Event::Attach( eventMatchStarted, FlagFrame::Stop );
Event::Attach( eventChangeMission, FlagFrame::Stop );
