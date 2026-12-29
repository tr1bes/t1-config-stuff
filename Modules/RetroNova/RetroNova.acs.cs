// RetroNova.acs.cs - the rest of the Retro Nova set, next to Eclipse, Rack and Vitals:
//   Line    score, clock and both flags. A flag that is out slides along the line the longer it is
//           gone, with its time under it. A dropped flag blinks and counts down to its return.
//   Speed   how fast you are going, in km/h
//   News    one line when a flag moves
//   Kill    a ring that closes on your aim when you get a kill
//   Lost    the screen shuts off when you die
// Drag Line, Speed and News like any other HUD. To turn a piece off, set it to false here.

$RetroNova::Use["Line"] = true;
$RetroNova::Use["Speed"] = true;
$RetroNova::Use["News"] = true;
$RetroNova::Use["Kill"] = true;
$RetroNova::Use["Lost"] = true;

$RetroNova::Dir = "Modules/RetroNova/";
$RetroNova::Slide = 40;         // seconds for a taken flag to cross the line
$RetroNova::Fast = 100;         // km/h that lights every speed tick

// the letters there are pictures for, and how wide each one is
$RetroNova::Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.-_!'[]()/*+=<>|&#@$^";
$RetroNova::Widths = "13 14 13 14 12 12 14 14 6 12 13 12 16 14 14 13 14 14 13 12 14 13 18 13 13 12 13 8 12 12 12 12 13 11 13 13 5 9 10 6 5 7 7 7 7 11 8 12 12 13 13 6 13 14 17 13 13";

function RetroNova::Init() {
	if ( $RetroNova::Loaded )
		return;
	$RetroNova::Loaded = true;
	for ( %i = 0; %i < String::len($RetroNova::Letters); %i++ )
		$RetroNova::Width[%i] = getWord($RetroNova::Widths, %i);

	RetroNova::Hud("Line", 420, 64, RetroNova::Wake, RetroNova::Sleep);
	RetroNova::Add("Line", "Track", 0, 8, 420, 24);
	RetroNova::Window("Line", "Run0", 420, 24);
	RetroNova::Window("Line", "Run1", 420, 24);
	RetroNova::Add("Line", "Empty0", 44, 4, 32, 32);
	RetroNova::Add("Line", "Empty1", 344, 4, 32, 32);
	RetroNova::Add("Line", "Mark0", 44, 4, 32, 32);
	RetroNova::Add("Line", "Mark1", 344, 4, 32, 32);
	RetroNova::Digits("Line", "ScoreA", 2, 30, 40);
	RetroNova::Digits("Line", "ScoreB", 2, 30, 40);
	RetroNova::Digits("Line", "Clock", 5, 16, 20);
	RetroNova::Digits("Line", "Time0", 5, 12, 16);
	RetroNova::Digits("Line", "Time1", 5, 12, 16);

	RetroNova::Hud("Speed", 124, 60, RetroNova::Idle, RetroNova::Idle);
	RetroNova::Digits("Speed", "Num", 3, 26, 34);
	RetroNova::Add("Speed", "Ticks", 2, 36, 120, 20);
	RetroNova::Window("Speed", "Lit", 120, 20);

	RetroNova::Hud("News", 560, 52, RetroNova::Idle, RetroNova::Idle);
	RetroNova::Digits("News", "Say", 32, 26, 28);
	RetroNova::Window("News", "Under", 560, 16);

	RetroNova::Hud("Kill", 420, 200, RetroNova::Idle, RetroNova::Idle);
	RetroNova::Add("Kill", "Ring", 130, 20, 160, 160);
	RetroNova::Digits("Kill", "Name", 24, 26, 28);

	RetroNova::Hud("Lost", 720, 60, RetroNova::Idle, RetroNova::Idle);
	RetroNova::Window("Lost", "Tv", 720, 40);
	RetroNova::Add("Lost", "Text", 180, 0, 360, 60);

	Event::Attach(eventUpdateTime, RetroNova::SetTime);
	Event::Attach(eventFlagGrab, RetroNova::Taken);
	Event::Attach(eventFlagPickup, RetroNova::Taken);
	Event::Attach(eventFlagDrop, RetroNova::Dropped);
	Event::Attach(eventFlagReturn, RetroNova::Returned);
	Event::Attach(EventFlagReturned, RetroNova::Returned);
	Event::Attach(eventFlagCap, RetroNova::Capped);
	Event::Attach(eventClientKilled, RetroNova::Killed);
}

// ---- small tools ----

function RetroNova::Idle() { }  // the Line HUD runs all of them

function RetroNova::Hud(%h, %w, %t, %wake, %sleep) {
	$RetroNova::Size[%h] = %w @ " " @ %t;
	Hud::New("RetroNova::" @ %h, 0, 0, %w, %t, %wake, %sleep);
}

function RetroNova::Add(%h, %n, %x, %y, %w, %t) {
	$RetroNova::Id[%n] = newObject("RetroNova::p" @ %n, FearGuiFormattedText, %x, %y, %w, %t);
	Hud::Add("RetroNova::" @ %h, "RetroNova::p" @ %n);
}

function RetroNova::Digits(%h, %n, %count, %w, %t) {
	for ( %i = 0; %i < %count; %i++ )
		RetroNova::Add(%h, %n @ "_" @ %i, 0, 0, %w, %t);
	$RetroNova::Count[%n] = %count;
}

// a picture seen through a window, so part of it can show
function RetroNova::Window(%h, %n, %w, %t) {
	$RetroNova::Id[%n @ "Win"] = newObject("RetroNova::w" @ %n, SimGui::Control, 0, 0, %w, %t);
	$RetroNova::Id[%n @ "In"] = newObject("RetroNova::i" @ %n, SimGui::Control, 0, 0, %w, %t);
	$RetroNova::Id[%n] = newObject("RetroNova::p" @ %n, FearGuiFormattedText, 0, 0, %w, %t);
	$RetroNova::Tall[%n] = %t;
	addToSet("RetroNova::i" @ %n, "RetroNova::p" @ %n);
	addToSet("RetroNova::w" @ %n, "RetroNova::i" @ %n);
	Hud::Add("RetroNova::" @ %h, "RetroNova::w" @ %n);
}

// show the picture from %from to %to, with its left edge at %x %y
function RetroNova::Cut(%n, %x, %y, %from, %to) {
	%from = floor(%from);
	%w = floor(%to) - %from;
	if ( %w < 0 )
		%w = 0;
	RetroNova::Move(%n @ "Win", %x + %from, %y);
	RetroNova::Move(%n @ "In", 0 - %from, 0);
	if ( String::Compare($RetroNova::Wide[%n], %w) != 0 ) {
		$RetroNova::Wide[%n] = %w;
		%c = $RetroNova::Id[%n @ "Win"];
		%c.extent = %w @ " " @ $RetroNova::Tall[%n];
	}
}

// put a picture in a control, only when it changes ("" empties it)
function RetroNova::Draw(%n, %img) {
	if ( String::Compare($RetroNova::Shown[%n], %img) == 0 )
		return;
	$RetroNova::Shown[%n] = %img;
	if ( String::Compare(%img, "") != 0 )
		%img = "<B0,0:" @ $RetroNova::Dir @ "rn_" @ %img @ ".png>";
	Control::SetValue("RetroNova::p" @ %n, %img);
}

function RetroNova::Move(%n, %x, %y) {
	%at = floor(%x) @ " " @ floor(%y);
	if ( String::Compare($RetroNova::At[%n], %at) == 0 )
		return;
	$RetroNova::At[%n] = %at;
	%c = $RetroNova::Id[%n];
	%c.position = %at;
}

// a number (or a time) centered on %x; ":" and "." have their own pictures
function RetroNova::Number(%n, %num, %set, %x, %y, %step, %pic) {
	%len = String::len(%num);
	if ( String::Compare(%num, "") == 0 )
		%len = 0;
	%wide = 0;
	for ( %i = 0; %i < %len; %i++ ) {
		%c = String::getSubStr(%num, %i, 1);
		%w[%i] = %step;
		if ( String::Compare(%c, ":") == 0 ) {
			%c = "x";
			%w[%i] = %step / 2;
		}
		if ( String::Compare(%c, ".") == 0 ) {
			%c = "y";
			%w[%i] = %step / 2;
		}
		%d[%i] = %set @ %c;
		%wide += %w[%i];
	}
	%at = %x - %wide / 2;
	for ( %i = 0; %i < $RetroNova::Count[%n]; %i++ ) {
		if ( %i < %len ) {
			RetroNova::Move(%n @ "_" @ %i, %at + %w[%i] / 2 - %pic / 2, %y);
			RetroNova::Draw(%n @ "_" @ %i, %d[%i]);
			%at += %w[%i];
		}
		else
			RetroNova::Draw(%n @ "_" @ %i, "");
	}
}

function RetroNova::Near(%now, %goal, %step) {
	if ( %now < %goal - %step )
		return %now + %step;
	if ( %now > %goal + %step )
		return %now - %step;
	return %goal;
}

// ---- on and off ----

function RetroNova::Put(%h, %x, %y) {
	%c = $Hud::Huds["RetroNova::" @ %h];
	%c.position = floor(%x) @ " " @ floor(%y);
}

function RetroNova::Fresh(%h) { return $pref::hudPositions["RetroNova::" @ %h] == ""; }

function RetroNova::Wake() {
	%size = Control::getExtent("playGui");
	%w = getWord(%size, 0);
	%t = getWord(%size, 1);
	if ( RetroNova::Fresh("Line") )
		RetroNova::Put("Line", %w / 2 - 210, 6);
	if ( RetroNova::Fresh("Speed") )
		RetroNova::Put("Speed", %w - 144, %t - 112);
	if ( RetroNova::Fresh("News") )
		RetroNova::Put("News", %w / 2 - 280, 92);
	RetroNova::Put("Kill", %w / 2 - 210, %t / 2 - 100);
	RetroNova::Put("Lost", %w / 2 - 360, %t / 2 - 30);
	RetroNova::Draw("Track", "line");
	RetroNova::Draw("Ticks", "ticks");
	RetroNova::Draw("Lit", "lit");
	RetroNova::Draw("Tv", "tv");
	RetroNova::Draw("Run0", "run_p");
	RetroNova::Draw("Run1", "run_t");
	$RetroNova::Alive = false;
	$RetroNova::DeadAt = 0;
	RetroNova::See("News", false);
	RetroNova::See("Kill", false);
	RetroNova::See("Lost", false);
	RetroNova::Tick();
}

function RetroNova::Sleep() { Schedule::Cancel("RetroNova"); }

function RetroNova::See(%h, %on) {
	%c = $Hud::Huds["RetroNova::" @ %h];
	if ( %on )
		%c.visible = "True";
	else
		%c.visible = "False";
	$RetroNova::Up[%h] = %on;
}

function RetroNova::Tick() {
	if ( $RetroNova::Use["Line"] )
		RetroNova::Line();
	else
		RetroNova::See("Line", false);
	%alive = $Health > 0;
	RetroNova::See("Speed", %alive && $RetroNova::Use["Speed"]);
	if ( $RetroNova::Up["Speed"] )
		RetroNova::Speed();
	if ( $RetroNova::Alive && !%alive )
		RetroNova::Died();
	$RetroNova::Alive = %alive;
	if ( $RetroNova::Up["News"] )
		RetroNova::News();
	if ( $RetroNova::Up["Kill"] )
		RetroNova::Kill();
	if ( $RetroNova::Up["Lost"] )
		RetroNova::Lost();
	Schedule::Add("RetroNova::Tick();", 0.03, "RetroNova");
}

// ---- Line ----

// the server sends the time now and then; in between, count along
function RetroNova::SetTime(%min, %sec) {
	$RetroNova::Left = %min * 60 + %sec;
	$RetroNova::LeftAt = getSimTime();
}

function RetroNova::Minutes(%s) {
	%s = floor(%s);
	%m = floor(%s / 60);
	%s = %s - %m * 60;
	if ( %s < 10 )
		%s = "0" @ %s;
	return %m @ ":" @ %s;
}

function RetroNova::Line() {
	if ( $RetroNova::LeftAt != "" ) {
		%left = $RetroNova::Left - (getSimTime() - $RetroNova::LeftAt);
		if ( %left < 0 )            // no time limit: the clock counts up
			%left = 0 - %left;
		RetroNova::Number("Clock", RetroNova::Minutes(%left), "c", 210, 10, 10, 16);
	}
	RetroNova::Side(0, Team::Friendly(), "o", "p", 60, 1, "ScoreA", 22);
	RetroNova::Side(1, Team::Enemy(), "t", "t", 360, -1, "ScoreB", 398);
}

// one team's half: %home is where its flag lives on the line, %dir which way it slides
function RetroNova::Side(%i, %team, %color, %out, %home, %dir, %score, %x) {
	%now = getSimTime();
	%s = Team::Score(%team);
	if ( String::Compare($RetroNova::Score[%i], %s) != 0 ) {
		if ( %s > $RetroNova::Score[%i] && $RetroNova::Score[%i] != "" )
			$RetroNova::Pop[%i] = %now;
		$RetroNova::Score[%i] = %s;
	}
	if ( $RetroNova::Pop[%i] > 0 && %now - $RetroNova::Pop[%i] < 1.2 && %now >= $RetroNova::Pop[%i] )
		RetroNova::Number(%score, %s, "b", %x, 0, 22, 30);
	else
		RetroNova::Number(%score, %s, "s", %x, 5, 16, 22);

	%loc = Team::Flag::Location(%team);
	if ( String::Compare(%loc, "") == 0 )
		%loc = "home";
	%blink = floor(%now * 4) - floor(%now * 2) * 2;
	if ( String::Compare(%loc, "home") == 0 ) {
		$RetroNova::OutAt[%i] = "";
		%goal = 0;
		%mark = "m" @ %color;
		%time = "";
		RetroNova::Draw("Empty" @ %i, "");
	}
	else {
		if ( $RetroNova::OutAt[%i] == "" )
			$RetroNova::OutAt[%i] = %now;
		%out4 = %now - $RetroNova::OutAt[%i];
		%goal = 280 * %out4 / $RetroNova::Slide;
		if ( %goal > 270 )
			%goal = 270;
		if ( %goal < 16 )
			%goal = 16;
		%time = RetroNova::Minutes(%out4);
		%mark = "m" @ %out;
		if ( String::Compare(%loc, "field") == 0 ) {
			%time = Team::Flag::Timer(%team);
			%goal = $RetroNova::Gone[%i];       // it stopped moving
			if ( %blink )
				%mark = %mark @ "2";
		}
		else if ( %blink )
			%mark = %mark @ "1";
		RetroNova::Draw("Empty" @ %i, "empty");
	}
	$RetroNova::Gone[%i] = RetroNova::Near($RetroNova::Gone[%i], %goal, 14);
	%gone = $RetroNova::Gone[%i];
	%at = %home + %dir * %gone;
	RetroNova::Draw("Mark" @ %i, %mark);
	RetroNova::Move("Mark" @ %i, %at - 16, 4);
	if ( %dir > 0 )
		RetroNova::Cut("Run" @ %i, 0, 8, %home, %at);
	else
		RetroNova::Cut("Run" @ %i, 0, 8, %at, %home);
	RetroNova::Number("Time" @ %i, %time, "p", %at, 36, 7, 12);
}

// ---- Speed ----

function RetroNova::Speed() {
	%kmh = floor($Speed * 3.6 + 0.5);
	%set = "w";
	if ( %kmh >= 50 )
		%set = "a";
	if ( %kmh >= 80 )
		%set = "h";
	%len = String::len(%kmh);
	RetroNova::Number("Num", %kmh, %set, 112 - %len * 9, 2, 18, 26);
	%lit = %kmh * 16 / $RetroNova::Fast;
	if ( %lit > 16 )
		%lit = 16;
	RetroNova::Cut("Lit", 2, 36, 0, floor(%lit) * 7 + 2);
}

// ---- News and Kill: words made of letter pictures ----

function RetroNova::Write(%n, %text, %mid, %y) {
	%text = String::toupper(%text);
	%max = $RetroNova::Count[%n];
	%count = 0;
	%wide = 0;
	for ( %i = 0; %i < String::len(%text) && %count < %max; %i++ ) {
		%c = String::getSubStr(%text, %i, 1);
		if ( String::Compare(%c, " ") == 0 ) {
			%wide += 7;
			continue;
		}
		%l = String::findSubStr($RetroNova::Letters, %c);
		if ( %l < 0 )
			continue;
		%letter[%count] = %l;
		%at[%count] = %wide + $RetroNova::Width[%l] / 2;
		%wide += $RetroNova::Width[%l];
		%count++;
	}
	for ( %i = 0; %i < %max; %i++ ) {
		RetroNova::Draw(%n @ "_" @ %i, "");
		if ( %i < %count ) {
			$RetroNova::Letter[%n, %i] = %letter[%i];
			$RetroNova::Off[%n, %i] = %at[%i] - %wide / 2;
			RetroNova::Move(%n @ "_" @ %i, %mid + %at[%i] - %wide / 2 - 13, %y);
		}
	}
	$RetroNova::Long[%n] = %count;
	$RetroNova::Half[%n] = %wide / 2;
}

// letters settle out of noise, and only the ones within %reach of the middle show
function RetroNova::Settle(%n, %t, %reach) {
	%count = $RetroNova::Long[%n];
	for ( %i = 0; %i < %count; %i++ ) {
		%off = $RetroNova::Off[%n, %i];
		%img = "l" @ $RetroNova::Letter[%n, %i];
		if ( %t < 0.4 && %i >= %count * %t / 0.4 )
			%img = "l" @ floor(getRandom() * 36);
		if ( %off > %reach || %off < 0 - %reach )
			%img = "";
		RetroNova::Draw(%n @ "_" @ %i, %img);
	}
}

function RetroNova::Tell(%text, %color) {
	if ( !$RetroNova::Use["News"] )
		return;
	RetroNova::Write("Say", %text, 280, 4);
	RetroNova::Draw("Under", "under_" @ %color);
	$RetroNova::NewsAt = getSimTime();
	RetroNova::News();
	RetroNova::See("News", true);
}

function RetroNova::News() {
	%t = getSimTime() - $RetroNova::NewsAt;
	if ( %t > 2.4 ) {
		RetroNova::See("News", false);
		return;
	}
	%full = $RetroNova::Half["Say"] + 40;
	if ( %full > 278 )
		%full = 278;
	%reach = %full;
	if ( %t < 0.2 )
		%reach = %full * %t / 0.2;
	if ( %t > 2.15 )
		%reach = %full * (2.4 - %t) / 0.25;
	RetroNova::Cut("Under", 0, 32, 280 - %reach, 280 + %reach);
	RetroNova::Settle("Say", %t, %reach);
}

function RetroNova::Taken(%team, %cl) {
	%name = Client::getName(%cl);
	if ( %cl == getManagerId() )
		RetroNova::Tell("You have the flag", "a");
	else if ( %team == Team::Friendly() )
		RetroNova::Tell(%name @ " has your flag", "p");
	else
		RetroNova::Tell(%name @ " has their flag", "o");
}

function RetroNova::Dropped(%team, %cl) {
	if ( %team == Team::Friendly() )
		RetroNova::Tell("Your flag dropped", "o");
	else
		RetroNova::Tell("Their flag dropped", "t");
}

function RetroNova::Returned(%team, %cl) {
	if ( %team == Team::Friendly() )
		RetroNova::Tell("Flag returned", "o");
	else
		RetroNova::Tell("Their flag returned", "t");
}

// %team is the team whose flag was captured
function RetroNova::Capped(%team, %cl) {
	if ( %team == Team::Friendly() )
		RetroNova::Tell("They captured your flag", "p");
	else
		RetroNova::Tell("Flag captured", "a");
}

function RetroNova::Killed(%killer, %victim, %type) {
	if ( !$RetroNova::Use["Kill"] || %killer != getManagerId() || %victim == %killer )
		return;
	RetroNova::Write("Name", Client::getName(%victim) @ " down", 210, 146);
	$RetroNova::KillAt = getSimTime();
	RetroNova::Kill();
	RetroNova::See("Kill", true);
}

function RetroNova::Kill() {
	%t = getSimTime() - $RetroNova::KillAt;
	if ( %t > 1.4 ) {
		RetroNova::See("Kill", false);
		return;
	}
	%f = floor(%t / 0.035);
	if ( %f > 5 )
		%f = 5;
	RetroNova::Draw("Ring", "ring" @ %f);
	%reach = 210;
	if ( %t > 1.2 )
		%reach = 210 * (1.4 - %t) / 0.2;
	RetroNova::Settle("Name", %t, %reach);
}

// ---- Lost ----

function RetroNova::Died() {
	if ( !$RetroNova::Use["Lost"] )
		return;
	$RetroNova::DeadAt = getSimTime();
	RetroNova::Draw("Text", "");
	RetroNova::Lost();
	RetroNova::See("Lost", true);
}

function RetroNova::Lost() {
	%t = getSimTime() - $RetroNova::DeadAt;
	if ( $Health > 0 || %t > 5 ) {
		RetroNova::See("Lost", false);
		return;
	}
	// a bright line snaps shut, then the words flicker on
	%half = 360;
	if ( %t > 0.12 )
		%half = 360 * (0.45 - %t) / 0.33;
	if ( %half < 0 )
		%half = 0;
	RetroNova::Cut("Tv", 0, 10, 360 - %half, 360 + %half);
	%img = "";
	if ( %t > 0.55 )
		%img = "lost0";
	%f = floor(%t * 20);
	if ( %f == 12 || %f == 14 || (%t > 1.2 && getRandom() < 0.06) )
		%img = "lost1";
	RetroNova::Draw("Text", %img);
}

RetroNova::Init();
