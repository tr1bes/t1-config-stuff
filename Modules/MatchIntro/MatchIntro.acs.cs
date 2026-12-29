// MatchIntro.acs.cs - at the start of the countdown the two teams fly in and clash.
//
// To see it any time, type in the console:  MatchIntro::Show();

$MatchIntro::Dir = "Modules/MatchIntro/";
$MatchIntro::Every = 0.03;     // seconds per frame

function MatchIntro::Init() {
	if ( $MatchIntro::Loaded )
		return;
	$MatchIntro::Loaded = true;

	for ( %k = 0; %k < 2; %k++ ) {
		%s = getWord("l r", %k);
		Hud::New("MatchIntro::Card" @ %s, 0, 0, 256, 96, MatchIntro::Wake, MatchIntro::Sleep);
		newObject("MatchIntro::Back" @ %s, FearGuiFormattedText, 0, 0, 256, 96);
		// the game shows at most 8 pictures in one of these, so a name is split over two
		newObject("MatchIntro::Name" @ %s @ "0", FearGuiFormattedText, 14, 40, 114, 28);
		newObject("MatchIntro::Name" @ %s @ "1", FearGuiFormattedText, 128, 40, 114, 28);
		Hud::Add("MatchIntro::Card" @ %s, "MatchIntro::Back" @ %s);
		Hud::Add("MatchIntro::Card" @ %s, "MatchIntro::Name" @ %s @ "0");
		Hud::Add("MatchIntro::Card" @ %s, "MatchIntro::Name" @ %s @ "1");
	}
	Hud::New("MatchIntro::Middle", 0, 0, 240, 240, MatchIntro::Wake, MatchIntro::Sleep);
	newObject("MatchIntro::Clash", FearGuiFormattedText, 0, 0, 240, 240);
	Hud::Add("MatchIntro::Middle", "MatchIntro::Clash");
}

function MatchIntro::Wake() { }

function MatchIntro::Sleep() {
	MatchIntro::Clear();
}

function MatchIntro::Clear() {
	Schedule::Cancel("MatchIntro");
	for ( %k = 0; %k < 2; %k++ ) {
		%s = getWord("l r", %k);
		Control::SetValue("MatchIntro::Back" @ %s, "");
		Control::SetValue("MatchIntro::Name" @ %s @ "0", "");
		Control::SetValue("MatchIntro::Name" @ %s @ "1", "");
	}
	Control::SetValue("MatchIntro::Clash", "");
}

// a name in the big letters, up to 16 of them, centered on card %s
function MatchIntro::Name(%s, %name) {
	%out[0] = "";
	%out[1] = "";
	%n = 0;
	%len = String::len(%name);
	for ( %i = 0; %i < %len && %n < 16; %i++ ) {
		%c = String::getSubStr(%name, %i, 1);
		if ( %c == " " )
			%c = "space";
		else if ( String::findSubStr("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", %c) == -1 )
			continue;
		%part = floor(%n / 8);
		%out[%part] = %out[%part] @ "<B0,0:" @ $MatchIntro::Dir @ "mi_c_" @ %c @ ".png>";
		%n++;
	}
	%x = 128 - %n * 7;                  // each letter is 14 wide
	for ( %part = 0; %part < 2; %part++ ) {
		%c = Control::getId("MatchIntro::Name" @ %s @ %part);
		%c.position = (%x + %part * 112) @ " 40";
		%c.extent = "114 28";
		Control::SetValue("MatchIntro::Name" @ %s @ %part, %out[%part]);
	}
}

function MatchIntro::Move(%s, %x, %y) {
	%c = Control::getId("MatchIntro::Card" @ %s);
	%c.position = %x @ " " @ %y;
}

function MatchIntro::Show() {
	%screen = Control::getExtent("playGui");
	$MatchIntro::W = getWord(%screen, 0);
	$MatchIntro::Y = floor(getWord(%screen, 1) * 0.22);
	MatchIntro::Clear();

	%m = Control::getId("MatchIntro::Middle");
	%m.position = floor($MatchIntro::W / 2 - 120) @ " " @ ($MatchIntro::Y - 72);

	%mine = Team::Friendly();
	for ( %k = 0; %k < 2; %k++ ) {
		%s = getWord("l r", %k);
		MatchIntro::Move(%s, -300, -200);        // off the screen until the first frame
		Control::SetValue("MatchIntro::Back" @ %s, "<B0,0:" @ $MatchIntro::Dir @ "mi_card_" @ %s @ ".png>");
		MatchIntro::Name(%s, $Team::Name[%mine ^ %k]);
	}
	$MatchIntro::Frame = 0;
	MatchIntro::Tick();
}

// frames 0 to 12 fly in, 13 clash, hold, then 100 to 112 fly out
function MatchIntro::Tick() {
	%f = $MatchIntro::Frame;
	if ( %f > 112 ) {
		MatchIntro::Clear();
		return;
	}
	%mid = floor($MatchIntro::W / 2);
	%gap = 4;                                            // half the space between the cards
	if ( %f <= 12 ) {
		%t = 1 - %f / 12;
		%gap = 4 + floor(%t * %t * %mid);
	}
	else if ( %f <= 20 ) {                               // the cards bounce off each other and settle
		%bounce = getWord("30 40 34 26 20 18 19 20", %f - 13);
		%gap = %bounce;
	}
	else if ( %f < 100 )
		%gap = 20;
	else {
		%t = (%f - 100) / 12;
		%gap = 20 + floor(%t * %t * %mid);
	}
	MatchIntro::Move(l, %mid - %gap - 256, $MatchIntro::Y);
	MatchIntro::Move(r, %mid + %gap, $MatchIntro::Y);

	if ( %f >= 12 && %f < 22 )
		Control::SetValue("MatchIntro::Clash", "<B0,0:" @ $MatchIntro::Dir @ "mi_vs" @ (%f - 12) @ ".png>");
	if ( %f == 100 )
		Control::SetValue("MatchIntro::Clash", "");

	$MatchIntro::Frame = %f + 1;
	Schedule::Add("MatchIntro::Tick();", $MatchIntro::Every, "MatchIntro");
}

// once per match, on the first "Match starts in ..." the server sends
function MatchIntro::onMessage(%msg) {
	if ( $MatchIntro::Played || String::findSubStr(%msg, "Match starts in") != 0 )
		return;
	$MatchIntro::Played = true;
	MatchIntro::Show();
}

function MatchIntro::Reset() {
	$MatchIntro::Played = false;
}

MatchIntro::Init();

Event::Attach( eventServerMessage, MatchIntro::onMessage );
Event::Attach( eventMatchStarted, MatchIntro::Reset );
Event::Attach( eventChangeMission, MatchIntro::Reset );
