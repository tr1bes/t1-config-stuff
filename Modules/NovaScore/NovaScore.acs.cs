// NovaScore.acs.cs - the Tab score screen in the Retro Nova style.
// Your team is on the left. Click a player for their info and options, same as before; the vote and
// team menu is at the bottom: press its number or click it. The original list comes back by itself when there are not two teams,
// and when the game is less than 860 pixels wide. To always use the original:
//   $NovaScore::Use = false;
// With the NovaPing plugin there is a ping column too; without it the board is the same minus that.
// Kills, deaths, caps and returns are counted from the moment you join.

$NovaScore::Use = true;
$NovaScore::Dir = "Modules/NovaScore/";
$NovaScore::Max = 16;                   // rows per team

IDFNT_NS_W15 = 00150901, "ns_w15.pft";
IDFNT_NS_O15 = 00150902, "ns_o15.pft";
IDFNT_NS_T15 = 00150903, "ns_t15.pft";
IDFNT_NS_D15 = 00150904, "ns_d15.pft";
IDFNT_NS_G11 = 00150905, "ns_g11.pft";
IDFNT_NS_Y11 = 00150906, "ns_y11.pft";
IDFNT_NS_W20 = 00150907, "ns_w20.pft";
IDFNT_NS_O34 = 00150908, "ns_o34.pft";
IDFNT_NS_T34 = 00150909, "ns_t34.pft";
IDFNT_NS_W13 = 00150910, "ns_w13.pft";
IDFNT_NS_T13 = 00150911, "ns_t13.pft";
IDFNT_NS_N15 = 00150912, "ns_n15.pft";
IDFNT_NS_Y15 = 00150913, "ns_y15.pft";
IDFNT_NS_R15 = 00150914, "ns_r15.pft";

// what the game calls a kill, and the picture for it
$NovaScore::Pic["Blaster"] = "blaster";
$NovaScore::Pic["Plasma"] = "plasma";
$NovaScore::Pic["Chaingun"] = "chaingun";
$NovaScore::Pic["Disc"] = "disc";
$NovaScore::Pic["Explosive"] = "grenade";
$NovaScore::Pic["Laser"] = "sniper";
$NovaScore::Pic["ELF"] = "elf";
$NovaScore::Pic["Mortar"] = "mortar";

function NovaScore::Init() {
	if ( $NovaScore::Loaded )
		return;
	$NovaScore::Loaded = true;
	NovaScore::Clear();
	Event::Attach(eventConnectionAccepted, NovaScore::Clear);
	Event::Attach(eventChangeMission, NovaScore::Clear);
	Event::Attach(eventMatchStarted, NovaScore::Clear);
	Event::Attach(eventClientJoin, NovaScore::Forget);
	Event::Attach(eventUpdateTime, NovaScore::SetTime);
	Event::Attach(eventClientKilled, NovaScore::Killed);
	Event::Attach(eventClientTeamKilled, NovaScore::TeamKilled);
	Event::Attach(eventClientSuicided, NovaScore::Died);
	Event::Attach(eventClientDied, NovaScore::Died);
	Event::Attach(eventFlagGrab, NovaScore::Grab);
	Event::Attach(eventFlagCap, NovaScore::Cap);
	Event::Attach(eventFlagReturn, NovaScore::Return);
	Event::Attach(eventGuiOpen, NovaScore::Open);
	Event::Attach(eventGuiClose, NovaScore::Close);
}

// ---- counting ----

function NovaScore::Clear() {
	deleteVariables("$NovaScore::N*");
	$NovaScore::Streak = 0;
	$NovaScore::Best = 0;
	$NovaScore::Fast = 0;
}

// a new player can get the number of one who left
function NovaScore::Forget(%cl) { deleteVariables("$NovaScore::N" @ %cl @ "_*"); }

function NovaScore::Count(%cl, %what) { $NovaScore::N[%cl, %what]++; }

function NovaScore::Get(%cl, %what) { return floor($NovaScore::N[%cl, %what]); }

function NovaScore::Killed(%killer, %victim, %type) {
	if ( !NovaScore::Died(%victim) || %killer == %victim )
		return;
	NovaScore::Count(%killer, "k");
	NovaScore::Count(%killer, %type);
	// the first gun to get there stays on top when two are level
	if ( $NovaScore::Pic[%type] != "" && $NovaScore::N[%killer, %type] > $NovaScore::N[%killer, "most"] ) {
		$NovaScore::N[%killer, "most"] = $NovaScore::N[%killer, %type];
		$NovaScore::N[%killer, "gun"] = $NovaScore::Pic[%type];
	}
	if ( %killer == getManagerId() ) {
		$NovaScore::Streak++;
		if ( $NovaScore::Streak > $NovaScore::Best )
			$NovaScore::Best = $NovaScore::Streak;
	}
}

function NovaScore::TeamKilled(%killer, %victim) { NovaScore::Died(%victim); }

// a kill is told twice on some servers (killed, then died): count it once
function NovaScore::Died(%cl) {
	%now = getSimTime();
	%was = $NovaScore::N[%cl, "at"];
	if ( %was != "" && %now >= %was && %now - %was < 0.3 )
		return false;
	$NovaScore::N[%cl, "at"] = %now;
	NovaScore::Count(%cl, "d");
	if ( %cl == getManagerId() )
		$NovaScore::Streak = 0;
	return true;
}

function NovaScore::Grab(%team, %cl) { NovaScore::Count(%cl, "g"); }
function NovaScore::Cap(%team, %cl) { NovaScore::Count(%cl, "c"); }
function NovaScore::Return(%team, %cl) { NovaScore::Count(%cl, "r"); }

// your top speed, checked while you are in a game
function NovaScore::Watch() {
	%kmh = floor($Speed * 3.6 + 0.5);
	if ( %kmh > $NovaScore::Fast )
		$NovaScore::Fast = %kmh;
	Schedule::Add("NovaScore::Watch();", 0.2, "NovaScoreWatch");
}

// the server sends the time now and then; in between, count along
function NovaScore::SetTime(%min, %sec) {
	$NovaScore::Left = %min * 60 + %sec;
	$NovaScore::LeftAt = getSimTime();
}

function NovaScore::Clock() {
	if ( $NovaScore::LeftAt == "" )
		return "";
	%s = $NovaScore::Left - (getSimTime() - $NovaScore::LeftAt);
	if ( %s < 0 )                       // no time limit: the clock counts up
		%s = 0 - %s;
	%s = floor(%s);
	%m = floor(%s / 60);
	%s = %s - %m * 60;
	if ( %s < 10 )
		%s = "0" @ %s;
	return %m @ ":" @ %s;
}

// ---- small tools ----

function NovaScore::Add(%n, %x, %y, %w, %t) {
	$NovaScore::Id[%n] = newObject("NovaScore::" @ %n, FearGuiFormattedText, %x, %y, %w, %t);
	addToSet($NovaScore::Id["Board"], $NovaScore::Id[%n]);
}

function NovaScore::Words(%n, %font, %align, %x, %y, %w, %t) {
	%name = "NovaScore::" @ %n;
	eval("instant SimGui::SimpleText \"" @ %name @ "\" { active = \"False\"; fontNameTag = \"" @ %font @ "\"; fontNameTagHL = \"" @ %font @ "\"; fontNameTagDisabled = \"" @ %font @ "\"; text = \"\"; align = \"" @ %align @ "\"; textVPosDelta = \"0\"; };");
	%c = nameToId(%name);
	addToSet($NovaScore::Id["Board"], %c);
	%c.position = %x @ " " @ %y;
	%c.extent = %w @ " " @ %t;
	$NovaScore::Id[%n] = %c;
}

function NovaScore::Say(%n, %text) {
	if ( String::Compare($NovaScore::Shown[%n], "=" @ %text) == 0 )
		return;
	$NovaScore::Shown[%n] = "=" @ %text;
	Control::setText("NovaScore::" @ %n, %text);
}

// put a picture in a control, only when it changes ("" empties it)
function NovaScore::Draw(%n, %img) {
	if ( String::Compare($NovaScore::Shown[%n], "=" @ %img) == 0 )
		return;
	$NovaScore::Shown[%n] = "=" @ %img;
	if ( String::Compare(%img, "") != 0 )
		%img = "<B0,0:" @ $NovaScore::Dir @ "ns_" @ %img @ ".png>";
	Control::SetValue("NovaScore::" @ %n, %img);
}

function NovaScore::Place(%n, %x, %y) {
	%c = $NovaScore::Id[%n];
	%c.position = floor(%x) @ " " @ floor(%y);
}

// "DangerousCrossing" and "Dangerous_Crossing" become "DANGEROUS CROSSING"
function NovaScore::Map() {
	%name = $ServerMission;
	for ( %i = 0; %i < String::len(%name); %i++ ) {
		%c = String::getSubStr(%name, %i, 1);
		if ( String::Compare(%c, "_") == 0 )
			%c = " ";
		%big = String::Compare(%c, String::toupper(%c)) == 0;
		if ( %big && %small )
			%out = %out @ " ";
		%small = !%big;
		%out = %out @ %c;
	}
	return String::toupper(%out);
}

// ---- opening and closing ----

// Tab brings up ScoreGui. The game has no event for that, but it closes and opens the play screen
// each time, and a moment later ScoreGui is there.
function NovaScore::Open(%gui) {
	if ( String::Compare(%gui, "playGui") != 0 )
		return;
	NovaScore::Watch();
	$NovaScore::Up = false;
	deleteVariables("$NovaScore::Info*");
	Schedule::Add("NovaScore::Show();", 0, "NovaScoreShow");
}

function NovaScore::Show() {
	if ( $NovaScore::Up || !$NovaScore::Use || !isObject("ScoreGui") )
		return;
	%size = Control::getExtent("playGui");
	%w = getWord(%size, 0);
	if ( %w < 860 || !NovaScore::Teams() )
		return;
	deleteVariables("$NovaScore::Shown*");
	$NovaScore::Tall = getWord(%size, 1);
	$NovaScore::X = floor((%w - 840) / 2);
	$NovaScore::Rows[0] = 0;
	$NovaScore::Rows[1] = 0;
	$NovaScore::Look = "";
	$NovaScore::Pick = "";

	// where the columns start: flag, gun, kills, deaths, caps, returns
	$NovaScore::Ping = isFunction("Client::getPing");
	$NovaScore::At = "146 168 226 266 303 348";
	if ( $NovaScore::Ping )
		$NovaScore::At = "128 146 197 231 263 306";

	// the original window still takes the number keys, but shrinks out of sight (see Tick)
	%menu = Group::getObject(nameToId("ScoreGui"), 0);
	$NovaScore::Menu = %menu;
	%c = Group::getObject(%menu, 1);
	%c.visible = "False";
	%c = Group::getObject(%menu, 4);
	%c.visible = "False";
	%c = Group::getObject(%menu, 0);
	%c.position = "16 10";
	%c.extent = "390 136";
	%c = Control::getId("InfoCtrlLine1");
	%c.position = "430 8";
	%c.extent = "400 17";
	%c = Control::getId("InfoCtrlBox");
	%c.position = "430 28";
	%c.extent = "396 114";

	$NovaScore::Id["Board"] = newObject("NovaScore::Board", SimGui::Control, $NovaScore::X, 0, 840, 500);
	addToSet(nameToId("ScoreGui"), $NovaScore::Id["Board"]);
	NovaScore::Add("Top", 0, 0, 840, 64);
	NovaScore::Draw("Top", "top");
	NovaScore::Words("Name0", "IDFNT_NS_W20", "left", 20, 19, 300, 26);
	NovaScore::Words("Name1", "IDFNT_NS_W20", "right", 520, 19, 300, 26);
	NovaScore::Words("Score0", "IDFNT_NS_O34", "center", 260, 10, 80, 44);
	NovaScore::Words("Score1", "IDFNT_NS_T34", "center", 500, 10, 80, 44);
	NovaScore::Words("Clock", "IDFNT_NS_W20", "center", 370, 11, 100, 26);
	NovaScore::Words("Map", "IDFNT_NS_G11", "center", 340, 40, 160, 15);
	for ( %s = 0; %s < 2; %s++ ) {
		%x = %s * 426;
		%h = "Head" @ %s;
		NovaScore::Add(%h, %x, 74, 414, 28);
		NovaScore::Words(%h @ "p", "IDFNT_NS_G11", "left", %x + 14, 80, 100, 15);
		NovaScore::Words(%h @ "g", "IDFNT_NS_G11", "center", %x + getWord($NovaScore::At, 1) - 18, 80, 80, 15);
		NovaScore::Words(%h @ "k", "IDFNT_NS_G11", "center", %x + getWord($NovaScore::At, 2), 80, 40, 15);
		NovaScore::Words(%h @ "d", "IDFNT_NS_G11", "center", %x + getWord($NovaScore::At, 3), 80, 40, 15);
		NovaScore::Words(%h @ "c", "IDFNT_NS_G11", "center", %x + getWord($NovaScore::At, 4), 80, 50, 15);
		NovaScore::Words(%h @ "r", "IDFNT_NS_G11", "center", %x + getWord($NovaScore::At, 5), 80, 66, 15);
		if ( $NovaScore::Ping ) {
			NovaScore::Words(%h @ "i", "IDFNT_NS_G11", "center", %x + 366, 80, 48, 15);
			NovaScore::Say(%h @ "i", "PING");
		}
		NovaScore::Say(%h @ "p", "PLAYER");
		NovaScore::Say(%h @ "g", "TOP GUN");
		NovaScore::Say(%h @ "k", "K");
		NovaScore::Say(%h @ "d", "D");
		NovaScore::Say(%h @ "c", "CAPS");
		NovaScore::Say(%h @ "r", "RETURNS");
	}
	NovaScore::Draw("Head0", "head_o");
	NovaScore::Draw("Head1", "head_t");
	NovaScore::Say("Map", NovaScore::Map());

	NovaScore::Add("Foot", 0, 0, 840, 46);
	NovaScore::Draw("Foot", "foot");
	NovaScore::Words("Mine", "IDFNT_NS_Y11", "left", 20, 0, 100, 15);
	NovaScore::Say("Mine", "YOUR MATCH");
	%label = "KILLS PER DEATH,BEST STREAK,FLAG GRABS,TOP SPEED KM/H";
	String::explode(%label, ",", "NovaScore::Label");
	for ( %i = 0; %i < 4; %i++ ) {
		NovaScore::Words("Big" @ %i, "IDFNT_NS_W20", "right", 140 + %i * 172, 0, 56, 26);
		NovaScore::Words("Small" @ %i, "IDFNT_NS_G11", "left", 202 + %i * 172, 0, 110, 15);
		NovaScore::Say("Small" @ %i, $NovaScore::Label[%i]);
	}
	NovaScore::Add("Strip", 0, 0, 840, 20);
	NovaScore::Words("Watching", "IDFNT_NS_G11", "left", 20, 0, 800, 15);
	NovaScore::Panel();
	$NovaScore::Up = true;
	NovaScore::Tick();
}

function NovaScore::Close(%gui) {
	if ( String::Compare(%gui, "playGui") != 0 )
		return;
	$NovaScore::Up = false;
	Schedule::Cancel("NovaScore");
	Schedule::Cancel("NovaScoreShow");
	Schedule::Cancel("NovaScoreFill");
	Schedule::Cancel("NovaScoreWatch");
}

// two teams, and nobody on a third
function NovaScore::Teams() {
	for ( %cl = Client::getFirst(); %cl != -1; %cl = Client::getNext(%cl) ) {
		if ( Client::getTeam(%cl) > 1 )
			return false;
	}
	return $Team::Name[0] != "" && $Team::Name[1] != "";
}

function NovaScore::Row(%s, %i) {
	%n = %s @ "_" @ %i;
	%x = %s * 426;
	NovaScore::Add("Bg" @ %n, %x, 0, 414, 30);
	NovaScore::Add("Flag" @ %n, %x + 146, 0, 11, 14);
	NovaScore::Add("Gun" @ %n, %x + 168, 0, 44, 18);
	NovaScore::Words("Who" @ %n, "IDFNT_NS_W15", "left", %x + 14, 0, getWord($NovaScore::At, 0) - 16, 20);
	if ( $NovaScore::Ping ) {
		NovaScore::Words("PN" @ %n, "IDFNT_NS_N15", "center", %x + 366, 0, 48, 20);
		NovaScore::Words("PY" @ %n, "IDFNT_NS_Y15", "center", %x + 366, 0, 48, 20);
		NovaScore::Words("PR" @ %n, "IDFNT_NS_R15", "center", %x + 366, 0, 48, 20);
	}
	NovaScore::Words("K" @ %n, getWord("IDFNT_NS_O15 IDFNT_NS_T15", %s), "center", %x + 226, 0, 40, 20);
	NovaScore::Words("D" @ %n, "IDFNT_NS_W15", "center", %x + 266, 0, 40, 20);
	NovaScore::Words("C" @ %n, "IDFNT_NS_W15", "center", %x + 303, 0, 50, 20);
	NovaScore::Words("R" @ %n, "IDFNT_NS_W15", "center", %x + 348, 0, 66, 20);
	NovaScore::Words("k" @ %n @ "z", "IDFNT_NS_D15", "center", %x + 226, 0, 40, 20);
	NovaScore::Words("d" @ %n @ "z", "IDFNT_NS_D15", "center", %x + 266, 0, 40, 20);
	NovaScore::Words("c" @ %n @ "z", "IDFNT_NS_D15", "center", %x + 303, 0, 50, 20);
	NovaScore::Words("r" @ %n @ "z", "IDFNT_NS_D15", "center", %x + 348, 0, 66, 20);
	%b = newObject("NovaScore::Hit" @ %n, FearGui::FGUniversalButton, %x, 0, 414, 30);
	addToSet($NovaScore::Id["Board"], %b);
	%b.active = "True";
	%b.consoleCommand = "NovaScore::Click(" @ %s @ ", " @ %i @ ");";
	$NovaScore::Id["Hit" @ %n] = %b;
}

// ---- drawing ----

// who is on side %s, best first
function NovaScore::Sort(%s, %team) {
	%n = 0;
	for ( %cl = Client::getFirst(); %cl != -1; %cl = Client::getNext(%cl) ) {
		if ( Client::getTeam(%cl) != %team )
			continue;
		%rank = NovaScore::Get(%cl, "k") * 100 - NovaScore::Get(%cl, "d");
		for ( %i = %n; %i > 0 && %rank > %r[%i - 1]; %i-- ) {
			%r[%i] = %r[%i - 1];
			%l[%i] = %l[%i - 1];
		}
		%r[%i] = %rank;
		%l[%i] = %cl;
		%n++;
	}
	if ( %n > $NovaScore::Max )
		%n = $NovaScore::Max;
	for ( %i = 0; %i < %n; %i++ )
		$NovaScore::List[%s, %i] = %l[%i];
	$NovaScore::Size[%s] = %n;
}

// place everything for %most rows
function NovaScore::Layout(%most, %watch) {
	%look = %most @ " " @ %watch @ " " @ $NovaScore::Rows[0] @ " " @ $NovaScore::Rows[1];
	if ( String::Compare($NovaScore::Look, %look) == 0 )
		return;
	$NovaScore::Look = %look;
	%h = 30;
	if ( %most > 9 )
		%h = 22;
	$NovaScore::RowH = %h;
	for ( %s = 0; %s < 2; %s++ ) {
		for ( %i = 0; %i < $NovaScore::Rows[%s]; %i++ ) {
			%n = %s @ "_" @ %i;
			%x = %s * 426;
			%y = 104 + %i * (%h + 2);
			%mid = %y + %h / 2;
			NovaScore::Place("Bg" @ %n, %x, %y);
			NovaScore::Place("Hit" @ %n, %x, %y);
			%c = $NovaScore::Id["Hit" @ %n];
			%c.extent = "414 " @ %h;
			NovaScore::Place("Flag" @ %n, %x + getWord($NovaScore::At, 0), %mid - 7);
			NovaScore::Place("Gun" @ %n, %x + getWord($NovaScore::At, 1), %mid - 9);
			if ( $NovaScore::Ping ) {
				NovaScore::Place("PN" @ %n, %x + 366, %mid - 10);
				NovaScore::Place("PY" @ %n, %x + 366, %mid - 10);
				NovaScore::Place("PR" @ %n, %x + 366, %mid - 10);
			}
			NovaScore::Place("Who" @ %n, %x + 14, %mid - 10);
			for ( %k = 0; %k < 4; %k++ ) {
				%l = getWord("K D C R", %k);
				NovaScore::Place(%l @ %n, %x + getWord($NovaScore::At, %k + 2), %mid - 10);
				NovaScore::Place(%l @ %n @ "z", %x + getWord($NovaScore::At, %k + 2), %mid - 10);
			}
		}
	}
	%y = 104 + %most * (%h + 2) + 8;
	NovaScore::Place("Foot", 0, %y);
	NovaScore::Place("Mine", 20, %y + 16);
	for ( %i = 0; %i < 4; %i++ ) {
		NovaScore::Place("Big" @ %i, 140 + %i * 172, %y + 10);
		NovaScore::Place("Small" @ %i, 202 + %i * 172, %y + 17);
	}
	%y += 46;
	NovaScore::Place("Strip", 0, %y);
	NovaScore::Place("Watching", 20, %y + 3);
	if ( %watch )
		%y += 20;
	%y += 8;
	NovaScore::PlacePanel(%y);
	%y += 162;
	%top = floor(($NovaScore::Tall - %y) / 2);
	if ( %top < 0 )
		%top = 0;
	%c = $NovaScore::Id["Board"];
	%c.position = $NovaScore::X @ " " @ %top;
	%c.extent = "840 " @ %y;
	$NovaScore::MenuAt = $NovaScore::X @ " " @ (%top + %y - 162);
}

// a number, gray when it is 0
function NovaScore::Number(%n, %num) {
	if ( %num == 0 ) {
		NovaScore::Say(%n, "");
		NovaScore::Say(%n @ "z", "0");
	}
	else {
		NovaScore::Say(%n, %num);
		NovaScore::Say(%n @ "z", "");
	}
}

// green, yellow or red, by the game's own idea of a good and a poor ping
function NovaScore::ShowPing(%n, %ms) {
	%good = $pref::ConnectionGoodPing;
	if ( %good < 1 )
		%good = 125;
	%poor = $pref::ConnectionPoorPing;
	if ( %poor < 1 )
		%poor = 250;
	%which = "N";
	if ( %ms >= %good )
		%which = "Y";
	if ( %ms >= %poor )
		%which = "R";
	for ( %i = 0; %i < 3; %i++ ) {
		%c = getWord("N Y R", %i);
		if ( String::Compare(%c, %which) == 0 )
			NovaScore::Say("P" @ %c @ %n, %ms);
		else
			NovaScore::Say("P" @ %c @ %n, "");
	}
}

function NovaScore::Side(%s, %team) {
	NovaScore::Say("Name" @ %s, String::toupper($Team::Name[%team]));
	NovaScore::Say("Score" @ %s, floor(Team::Score(%team)));
	%loc = Team::Flag::Location(%team ^ 1);
	for ( %i = 0; %i < $NovaScore::Rows[%s]; %i++ ) {
		%n = %s @ "_" @ %i;
		%c = $NovaScore::Id["Hit" @ %n];
		if ( %i >= $NovaScore::Size[%s] ) {
			// this player left
			NovaScore::Draw("Bg" @ %n, "");
			NovaScore::Draw("Flag" @ %n, "");
			NovaScore::Draw("Gun" @ %n, "");
			NovaScore::Say("Who" @ %n, "");
			for ( %k = 0; %k < 4; %k++ ) {
				NovaScore::Say(getWord("K D C R", %k) @ %n, "");
				NovaScore::Say(getWord("K D C R", %k) @ %n @ "z", "");
			}
			if ( $NovaScore::Ping )
				NovaScore::ShowPing(%n, "");
			%c.visible = "False";
			continue;
		}
		%c.visible = "True";
		%cl = $NovaScore::List[%s, %i];
		%bg = "a";
		if ( %i % 2 )
			%bg = "b";
		if ( %cl == getManagerId() )
			%bg = "me";
		if ( %cl == $NovaScore::Pick )
			%bg = "sel";
		NovaScore::Draw("Bg" @ %n, %bg @ $NovaScore::RowH);
		%img = "";
		if ( %loc == %cl )
			%img = "flag";
		NovaScore::Draw("Flag" @ %n, %img);
		%img = $NovaScore::N[%cl, "gun"];
		if ( %img != "" )
			%img = "g_" @ %img;
		NovaScore::Draw("Gun" @ %n, %img);
		NovaScore::Say("Who" @ %n, Client::getName(%cl));
		if ( $NovaScore::Ping )
			NovaScore::ShowPing(%n, Client::getPing(%cl));
		NovaScore::Number("K" @ %n, NovaScore::Get(%cl, "k"));
		NovaScore::Number("D" @ %n, NovaScore::Get(%cl, "d"));
		NovaScore::Number("C" @ %n, NovaScore::Get(%cl, "c"));
		NovaScore::Number("R" @ %n, NovaScore::Get(%cl, "r"));
	}
}

function NovaScore::Tick() {
	if ( !$NovaScore::Up || !isObject("ScoreGui") )
		return;
	%a = Team::Friendly();
	NovaScore::Sort(0, %a);
	NovaScore::Sort(1, %a ^ 1);
	%most = 1;
	for ( %s = 0; %s < 2; %s++ ) {
		if ( $NovaScore::Size[%s] > %most )
			%most = $NovaScore::Size[%s];
		while ( $NovaScore::Rows[%s] < $NovaScore::Size[%s] ) {
			NovaScore::Row(%s, $NovaScore::Rows[%s]);
			$NovaScore::Rows[%s]++;
		}
	}
	%watch = "";
	for ( %cl = Client::getFirst(); %cl != -1; %cl = Client::getNext(%cl) ) {
		if ( Client::getTeam(%cl) == -1 ) {
			if ( %watch != "" )
				%watch = %watch @ ", ";
			%watch = %watch @ Client::getName(%cl);
		}
	}
	if ( %watch != "" )
		%watch = "WATCHING:  " @ %watch;
	NovaScore::Layout(%most, %watch != "");
	NovaScore::Say("Watching", %watch);
	%img = "";
	if ( %watch != "" )
		%img = "strip";
	NovaScore::Draw("Strip", %img);
	if ( $NovaScore::Items > 0 && !isObject("CurServerMenu") ) {
		$NovaScore::Items = 0;          // the menu was used or closed
		NovaScore::Bottom();
	}
	// the game stretches the screen to full size after it opens, which moves the original: put it back
	%c = $NovaScore::Menu;
	%at = "0 0";
	%size = "1 1";
	if ( !$NovaScore::Heard ) {
		%at = $NovaScore::MenuAt;
		%size = "840 162";
	}
	if ( String::Compare(%c.position, %at) != 0 || String::Compare(%c.extent, %size) != 0 ) {
		%c.position = %at;
		%c.extent = %size;
		%soon = true;
	}
	NovaScore::Side(0, %a);
	NovaScore::Side(1, %a ^ 1);
	NovaScore::Say("Clock", NovaScore::Clock());

	%me = getManagerId();
	%k = NovaScore::Get(%me, "k");
	%d = NovaScore::Get(%me, "d");
	if ( %d > 0 )
		%k = floor(%k / %d * 10 + 0.5) / 10;
	NovaScore::Say("Big0", %k);
	NovaScore::Say("Big1", $NovaScore::Best);
	NovaScore::Say("Big2", NovaScore::Get(%me, "g"));
	NovaScore::Say("Big3", $NovaScore::Fast);
	if ( %soon )
		Schedule::Add("NovaScore::Tick();", 0.02, "NovaScore");
	else
		Schedule::Add("NovaScore::Tick();", 0.25, "NovaScore");
}

// the same thing the original list sends when you click a name
// ---- the bottom panel: the server's menu on the left, player info on the right ----
// these three only attach when the names in the brackets match the game's own, in Core/Menu.cs and
// Core/Misc.cs; if the menu can't be heard, the original one is shown in the panel's place

function NovaScore::NewMenu(%sv, %title) before remoteNewMenu {
	if ( %sv != 2048 )
		return;
	$NovaScore::Title = %title;
	$NovaScore::Items = 0;
	NovaScore::Bottom();
}
function NovaScore::NewItem(%sv, %title, %code) before remoteAddMenuItem {
	if ( %sv != 2048 )
		return;
	%i = floor($NovaScore::Items);
	$NovaScore::Item[%i] = %title;
	$NovaScore::Code[%i] = %code;
	$NovaScore::Items = %i + 1;
	$NovaScore::Heard = true;
	NovaScore::Bottom();
}
function NovaScore::NewInfo(%mgr, %lineNum, %text) before remoteSetInfoLine {
	if ( %mgr != 2048 )
		return;
	$NovaScore::Info[floor(%lineNum)] = %text;
	NovaScore::Bottom();
}

// draw once, after all the lines have come in
function NovaScore::Bottom() {
	if ( $NovaScore::Up )
		Schedule::Add("NovaScore::Fill();", 0, "NovaScoreFill");
}

function NovaScore::Panel() {
	NovaScore::Add("Panel", 0, 0, 840, 162);
	NovaScore::Words("Title", "IDFNT_NS_Y11", "left", 14, 0, 380, 15);
	NovaScore::Words("InfoTop", "IDFNT_NS_Y11", "left", 444, 0, 380, 15);
	NovaScore::Words("InfoName", "IDFNT_NS_W20", "left", 444, 0, 380, 26);
	for ( %i = 2; %i < 7; %i++ ) {
		NovaScore::Words("InfoA" @ %i, "IDFNT_NS_G11", "left", 444, 0, 380, 15);
		NovaScore::Words("InfoB" @ %i, "IDFNT_NS_W15", "left", 560, 0, 266, 20);
	}
	for ( %i = 0; %i < 24; %i++ ) {
		NovaScore::Add("Key" @ %i, 0, 0, 15, 15);
		NovaScore::Words("Num" @ %i, "IDFNT_NS_T13", "center", 0, 0, 15, 17);
		NovaScore::Words("Item" @ %i, "IDFNT_NS_W13", "left", 0, 0, 376, 17);
		%b = newObject("NovaScore::Pick" @ %i, FearGui::FGUniversalButton, 0, 0, 200, 16);
		addToSet($NovaScore::Id["Board"], %b);
		%b.active = "True";
		%b.visible = "False";
		%b.consoleCommand = "NovaScore::Choose(" @ %i @ ");";
		$NovaScore::Id["Pick" @ %i] = %b;
	}
}

function NovaScore::PlacePanel(%y) {
	NovaScore::Place("Panel", 0, %y);
	NovaScore::Place("Title", 14, %y + 9);
	NovaScore::Place("InfoTop", 444, %y + 9);
	NovaScore::Place("InfoName", 444, %y + 24);
	for ( %i = 2; %i < 7; %i++ ) {
		NovaScore::Place("InfoA" @ %i, 444, %y + 16 + %i * 19);
		NovaScore::Place("InfoB" @ %i, 560, %y + 13 + %i * 19);
	}
	for ( %i = 0; %i < 24; %i++ ) {
		%x = 14 + floor(%i / 8) * 206;
		if ( %i > 15 )
			%x = 444;
		%t = %y + 28 + (%i % 8) * 16;
		NovaScore::Place("Key" @ %i, %x, %t);
		NovaScore::Place("Num" @ %i, %x, %t - 1);
		NovaScore::Place("Item" @ %i, %x + 24, %t - 1);
		NovaScore::Place("Pick" @ %i, %x, %t);
	}
	NovaScore::Fill();
}

function NovaScore::Fill() {
	if ( !isObject("ScoreGui") || !isObject($NovaScore::Id["Panel"]) )
		return;
	%title = "";
	if ( $NovaScore::Items > 0 )
		%title = $NovaScore::Title;
	NovaScore::Say("Title", String::toupper(%title));
	// one wide column up to eight, then narrower ones side by side
	%room = 376;
	if ( $NovaScore::Items > 8 )
		%room = 176;
	for ( %i = 0; %i < 16; %i++ ) {
		%c = $NovaScore::Id["Item" @ %i];
		%c.extent = %room @ " 17";
		%c = $NovaScore::Id["Pick" @ %i];
		%c.extent = (%room + 24) @ " 16";
	}
	for ( %i = 0; %i < 24; %i++ ) {
		%c = $NovaScore::Id["Pick" @ %i];
		if ( %i < $NovaScore::Items ) {
			NovaScore::Draw("Key" @ %i, "key");
			NovaScore::Say("Num" @ %i, String::getSubStr($NovaScore::Item[%i], 0, 1));
			NovaScore::Say("Item" @ %i, String::getSubStr($NovaScore::Item[%i], 1, 99));
			%c.visible = "True";
		} else {
			NovaScore::Draw("Key" @ %i, "");
			NovaScore::Say("Num" @ %i, "");
			NovaScore::Say("Item" @ %i, "");
			%c.visible = "False";
		}
	}
	// a very long menu takes the room of the player info
	%wide = $NovaScore::Items > 16 || !$NovaScore::Heard;
	%img = "menu";
	if ( %wide )
		%img = "menu2";
	if ( !$NovaScore::Heard )
		%img = "";
	NovaScore::Draw("Panel", %img);
	%name = $NovaScore::Info[1];
	%top = "PLAYER INFO";
	if ( String::findSubStr(%name, "Player Info for ") == 0 )
		%name = String::getSubStr(%name, 16, 99);
	else if ( String::findSubStr(%name, "Player Info:") == 0 )
		%name = "";
	if ( String::Compare(String::getSubStr(%name, String::len(%name) - 1, 1), ":") == 0 )
		%name = String::getSubStr(%name, 0, String::len(%name) - 1);
	if ( %wide ) {
		%top = "";
		%name = "";
	}
	NovaScore::Say("InfoTop", %top);
	NovaScore::Say("InfoName", %name);
	for ( %i = 2; %i < 7; %i++ ) {
		%a = $NovaScore::Info[%i];
		%b = "";
		if ( %name == "" ) {
			%a = "";
			if ( %i == 2 && !%wide )
				%a = "CLICK A PLAYER TO SEE MORE";
		}
		// "Name: Bob" becomes a grey label and a white answer
		%at = String::findSubStr(%a, ": ");
		if ( %at > 0 && %at < 15 ) {
			%b = String::getSubStr(%a, %at + 2, 99);
			%a = String::getSubStr(%a, 0, %at);
		}
		NovaScore::Say("InfoA" @ %i, String::toupper(%a));
		NovaScore::Say("InfoB" @ %i, %b);
	}
}

function NovaScore::Choose(%i) {
	if ( isObject("CurServerMenu") && %i < $NovaScore::Items )
		clientMenuSelect($NovaScore::Code[%i]);
}

function NovaScore::Click(%s, %i) {
	%cl = $NovaScore::List[%s, %i];
	$NovaScore::Pick = %cl;
	remoteEval(2048, "SelectClient", %cl);
	NovaScore::Side(0, Team::Friendly());
	NovaScore::Side(1, Team::Enemy());
}

NovaScore::Init();
