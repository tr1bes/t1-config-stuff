// MapTitle.acs.cs - a movie style title when a map starts: the HUDs step aside, black bars slide
// in, the map name types itself out and the game type shows under it.
//
// To see it any time, type in the console:  MapTitle::Show();

$MapTitle::Dir = "Modules/MapTitle/";
$MapTitle::Every = 0.03;     // seconds per frame
$MapTitle::Last = 175;       // the frame it ends on

function MapTitle::Init() {
	if ( $MapTitle::Loaded )
		return;
	$MapTitle::Loaded = true;

	for ( %k = 0; %k < 2; %k++ ) {
		%s = getWord("Top Bottom", %k);
		Hud::New("MapTitle::" @ %s, 0, -60, 256, 48, MapTitle::Wake, MapTitle::Sleep);
		for ( %i = 0; %i < 8; %i++ ) {
			newObject("MapTitle::" @ %s @ %i, FearGuiFormattedText, %i * 256, 0, 256, 48);
			Hud::Add("MapTitle::" @ %s, "MapTitle::" @ %s @ %i);
		}
	}
	Hud::New("MapTitle::Words", 0, 0, 256, 100, MapTitle::Wake, MapTitle::Sleep);
	// the game shows at most 8 pictures in one of these, so each line of text is split in three
	for ( %i = 0; %i < 3; %i++ ) {
		newObject("MapTitle::Name" @ %i, FearGuiFormattedText, 0, 0, 320, 58);
		newObject("MapTitle::Type" @ %i, FearGuiFormattedText, 0, 74, 128, 24);
		Hud::Add("MapTitle::Words", "MapTitle::Name" @ %i);
		Hud::Add("MapTitle::Words", "MapTitle::Type" @ %i);
	}
	newObject("MapTitle::Line", FearGuiFormattedText, -256, 60, 256, 6);
	Hud::Add("MapTitle::Words", "MapTitle::Line");
}

function MapTitle::Wake() { }

function MapTitle::Sleep() {
	MapTitle::Clear();
}

// turn off every HUD that is showing, and remember which ones so only those come back
function MapTitle::HideHuds() {
	%top = Control::getId("MapTitle::Top");
	%bottom = Control::getId("MapTitle::Bottom");
	%words = Control::getId("MapTitle::Words");
	$MapTitle::Hidden = 0;
	for ( %i = 0; %i < Group::objectCount("playGui"); %i++ ) {
		%c = Group::getObject("playGui", %i);
		if ( %c != %top && %c != %bottom && %c != %words && String::ICompare(%c.visible, "True") == 0 ) {
			%c.visible = "False";
			$MapTitle::Hid[$MapTitle::Hidden] = %c;
			$MapTitle::Hidden++;
		}
	}
}

function MapTitle::ShowHuds() {
	for ( %i = 0; %i < $MapTitle::Hidden; %i++ ) {
		%c = $MapTitle::Hid[%i];
		%c.visible = "True";
	}
	$MapTitle::Hidden = 0;
}

function MapTitle::Clear() {
	Schedule::Cancel("MapTitle");
	MapTitle::ShowHuds();
	for ( %i = 0; %i < 8; %i++ ) {
		Control::SetValue("MapTitle::Top" @ %i, "");
		Control::SetValue("MapTitle::Bottom" @ %i, "");
	}
	for ( %i = 0; %i < 3; %i++ ) {
		Control::SetValue("MapTitle::Name" @ %i, "");
		Control::SetValue("MapTitle::Type" @ %i, "");
	}
	Control::SetValue("MapTitle::Line", "");
}

// the first %count letters of %text, centered for its whole length, in the three controls named %row
function MapTitle::Write(%row, %set, %wide, %high, %y, %text, %count) {
	%len = String::len(%text);
	%max = floor($MapTitle::W / %wide);     // as many as fit across the screen, up to 24
	if ( %max > 24 )
		%max = 24;
	if ( %len > %max )
		%len = %max;
	for ( %part = 0; %part < 3; %part++ )
		%out[%part] = "";
	for ( %i = 0; %i < %len && %i < %count; %i++ ) {
		%c = String::getSubStr(%text, %i, 1);
		if ( String::Compare(%c, "-") == 0 )       // not ==, which says "e" and "-" are equal
			%c = "dash";
		else if ( String::findSubStr("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", %c) == -1 )
			%c = "space";
		%part = floor(%i / 8);
		%out[%part] = %out[%part] @ "<B0,0:" @ $MapTitle::Dir @ "mt_" @ %set @ %c @ ".png>";
	}
	%x = floor(($MapTitle::W - %len * %wide) / 2);
	for ( %part = 0; %part < 3; %part++ ) {
		%c = Control::getId("MapTitle::" @ %row @ %part);
		%c.position = (%x + %part * 8 * %wide) @ " " @ %y;
		%c.extent = (8 * %wide) @ " " @ %high;
		Control::SetValue("MapTitle::" @ %row @ %part, %out[%part]);
	}
}

function MapTitle::Place(%name, %x, %y, %w, %h) {
	%c = Control::getId("MapTitle::" @ %name);
	%c.position = %x @ " " @ %y;
	%c.extent = %w @ " " @ %h;
}

function MapTitle::Show() {
	%screen = Control::getExtent("playGui");
	$MapTitle::W = getWord(%screen, 0);
	$MapTitle::H = getWord(%screen, 1);
	MapTitle::Clear();
	MapTitle::HideHuds();
	for ( %i = 0; %i < 8; %i++ ) {
		Control::SetValue("MapTitle::Top" @ %i, "<B0,0:" @ $MapTitle::Dir @ "mt_bar.png>");
		Control::SetValue("MapTitle::Bottom" @ %i, "<B0,0:" @ $MapTitle::Dir @ "mt_bar.png>");
	}
	MapTitle::Place("Words", 0, floor($MapTitle::H * 0.66), $MapTitle::W, 100);
	Control::SetValue("MapTitle::Line", "<B0,0:" @ $MapTitle::Dir @ "mt_line.png>");
	$MapTitle::Frame = 0;
	MapTitle::Tick();
}

function MapTitle::Tick() {
	%f = $MapTitle::Frame;
	if ( %f > $MapTitle::Last ) {
		MapTitle::Clear();
		MapTitle::Place("Top", 0, -60, $MapTitle::W, 48);
		MapTitle::Place("Bottom", 0, -60, $MapTitle::W, 48);
		return;
	}

	// the black bars ease in over the first 35 frames, and out over the last 35
	%t = 1;
	if ( %f < 35 )
		%t = %f / 35;
	if ( %f > $MapTitle::Last - 35 )
		%t = ($MapTitle::Last - %f) / 35;
	%in = floor(48 * %t * %t * (3 - 2 * %t));
	MapTitle::Place("Top", 0, %in - 48, $MapTitle::W, 48);
	MapTitle::Place("Bottom", 0, $MapTitle::H - %in, $MapTitle::W, 48);

	// the line sweeps in from the left to the middle, and leaves to the right
	%mid = floor(($MapTitle::W - 256) / 2);
	%x = %mid;
	if ( %f < 34 ) {
		%t = 1 - %f / 34;
		%x = %mid - floor(%t * %t * (%mid + 256));
	}
	if ( %f > 148 ) {
		%t = (%f - 148) / 20;
		%x = %mid + floor(%t * %t * (%mid + 256));
	}
	MapTitle::Place("Line", %x, 60, 256, 6);

	// the name types out, one letter every other frame
	if ( %f >= 26 && %f <= 74 && %f - floor(%f / 2) * 2 == 0 )
		MapTitle::Write("Name", "b", 40, 58, 0, $ServerMission, (%f - 24) / 2);
	if ( %f == 76 )
		MapTitle::Write("Type", "s", 16, 24, 74, $ServerMissionType, 24);
	if ( %f == 150 ) {
		MapTitle::Write("Name", "b", 40, 58, 0, "", 0);
		MapTitle::Write("Type", "s", 16, 24, 74, "", 0);
	}

	$MapTitle::Frame = %f + 1;
	Schedule::Add("MapTitle::Tick();", $MapTitle::Every, "MapTitle");
}

// once per map, when you first see it
function MapTitle::onGui(%gui) {
	if ( String::ICompare(%gui, "playGui") != 0 || $ServerMission == "" || String::Compare($MapTitle::Shown, $ServerMission) == 0 )
		return;
	$MapTitle::Shown = $ServerMission;
	Schedule::Add("MapTitle::Show();", 1, "MapTitle");
}

function MapTitle::Reset() {
	$MapTitle::Shown = "";
}

MapTitle::Init();

Event::Attach( eventGuiOpen, MapTitle::onGui );
Event::Attach( eventChangeMission, MapTitle::Reset );
Event::Attach( eventLeaveServer, MapTitle::Reset );
