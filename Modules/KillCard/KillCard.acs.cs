// KillCard.acs.cs - a small card when you get a kill: who, with what, your streak, and you dancing.
// Only your own kills show it. Drag it like any other HUD.
// To see it without a kill, type in the console:  KillCard::Show("PlayerName", "Disc");

$KillCard::Dir = "Modules/KillCard/";
$KillCard::Stay = 3;            // seconds on screen
$KillCard::Slide = 0.18;        // seconds to slide in or out
$KillCard::Color = "FF8C5C";    // weapon name (needs FontLoader or xFont)

$KillCard::Weapon["Disc"] = "Disc Launcher";
$KillCard::Weapon["Laser"] = "Laser Rifle";
$KillCard::Weapon["Plasma"] = "Plasma Gun";
$KillCard::Weapon["ELF"] = "ELF Gun";

function KillCard::Init() {
	if ( $KillCard::Loaded )
		return;
	$KillCard::Loaded = true;
	$KillCard::Streak = 0;

	// FontLoader builds these from the .ttf; without it the game's own fonts are used
	if ( isFunction("Font::load") ) {
		%ttf = "config\\Modules\\KillCard\\ChakraPetch-SemiBold.ttf";
		$KillCard::Font[0] = Font::load(%ttf, 13);
		$KillCard::Font[1] = Font::load(%ttf, 23);
		$KillCard::Font[2] = Font::load(%ttf, 16);
	}

	Hud::New("KillCard::Container", 40, 84, 330, 286, KillCard::Wake, KillCard::Sleep);
	KillCard::Add("Panel", FearGuiFormattedText, 30, 188, 300, 98);
	KillCard::Add("Model", FearGui::SkinView, 0, 0, 186, 282);     // smaller than this looks blocky
	KillCard::Add("Top", FearGuiFormattedText, 158, 198, 170, 18);
	KillCard::Add("Name", FearGuiFormattedText, 158, 214, 170, 30);
	KillCard::Add("Gun", FearGuiFormattedText, 158, 252, 130, 22);
	KillCard::Add("Count", FearGuiFormattedText, 286, 250, 40, 22);
	Control::SetValue("KillCard::Panel", "<B0,0:" @ $KillCard::Dir @ "kc_panel.png>");
	Control::SetValue("KillCard::Top", KillCard::Tag(0, "A0AAB6", "<f1>") @ "You killed");
}

function KillCard::Add(%name, %class, %x, %y, %w, %h) {
	$KillCard::Id[%name] = newObject("KillCard::" @ %name, %class, %x, %y, %w, %h);
	$KillCard::X[%name] = %x;
	$KillCard::Y[%name] = %y;
	Hud::Add("KillCard::Container", "KillCard::" @ %name);
}

function KillCard::Tag(%i, %color, %stock) {
	if ( $KillCard::Font[%i] == "" )
		return %stock;
	return "<f:" @ $KillCard::Font[%i] @ ":" @ %color @ ">";
}

function KillCard::Visible(%on) {
	%c = $Hud::Huds["KillCard::Container"];
	%c.visible = "False";
	if ( %on )
		%c.visible = "True";
}

function KillCard::Wake() {
	// left side, until you drag it somewhere
	if ( $pref::hudPositions["KillCard::Container"] == "" ) {
		%c = $Hud::Huds["KillCard::Container"];
		%c.position = "40 84";
	}
	KillCard::Visible(false);
}
function KillCard::Sleep() { Schedule::Cancel("KillCard"); Schedule::Cancel("KillCardHide"); Schedule::Cancel("KillCardDance"); $KillCard::On = false; }

function KillCard::Kill(%killer, %victim, %type) {
	%me = getManagerId();
	if ( %victim == %me )
		$KillCard::Streak = 0;
	else if ( %killer == %me ) {
		$KillCard::Streak++;
		KillCard::Show(String::escape(Client::getName(%victim)), %type);
	}
}

function KillCard::Reset() { $KillCard::Streak = 0; }

function KillCard::Show(%name, %type) {
	%gun = $KillCard::Weapon[%type];
	if ( %gun == "" )
		%gun = %type;
	%i = 1;                             // long names get the smaller font
	if ( String::len(%name) > 13 )
		%i = 2;
	Control::SetValue("KillCard::Name", KillCard::Tag(%i, "F4F6F8", "<f2>") @ %name);
	Control::SetValue("KillCard::Gun", KillCard::Tag(2, $KillCard::Color, "<f0>") @ %gun);
	%count = "";
	if ( $KillCard::Streak > 1 )
		%count = KillCard::Tag(2, "F4F6F8", "<f2>") @ "x" @ $KillCard::Streak;
	Control::SetValue("KillCard::Count", %count);

	if ( !$KillCard::On ) {
		$KillCard::On = true;
		KillCard::Move(-330);
		KillCard::Visible(true);
		KillCard::Start(-330, 0);
	}
	else if ( $KillCard::To != 0 )      // it was on its way out, bring it back
		KillCard::Start($KillCard::At, 0);
	else if ( $KillCard::At == 0 )
		KillCard::Dance();
	Schedule::Add("KillCard::Start(0, -330);", $KillCard::Stay, "KillCardHide");
}

// setting the skin while discoBoogie is on starts a dance move. The game ignores a skin it already
// shows, so the other model goes in first; both happen before anything is drawn.
function KillCard::Dance() {
	%me = getManagerId();
	%skin = Client::getSkinBase(%me);
	%gender = Client::getGender(%me);
	%other = "MALE";
	if ( String::ICompare(%gender, "MALE") == 0 )
		%other = "FEMALE";
	%was = $FGSkin::discoBoogie;
	$FGSkin::discoBoogie = true;
	FGSkin::set("KillCard::Model", %skin, %other);
	FGSkin::set("KillCard::Model", %skin, %gender);
	$FGSkin::discoBoogie = %was;
}

function KillCard::Start(%from, %to) {
	$KillCard::From = %from;
	$KillCard::To = %to;
	$KillCard::T = getSimTime();
	Control::SetVisible("KillCard::Model", false);
	KillCard::Tick();
}

function KillCard::Tick() {
	%left = 1 - (getSimTime() - $KillCard::T) / $KillCard::Slide;
	if ( %left < 0 )
		%left = 0;
	KillCard::Move(floor($KillCard::To + ($KillCard::From - $KillCard::To) * %left * %left));
	if ( %left > 0 )
		Schedule::Add("KillCard::Tick();", 0.01, "KillCard");
	else if ( $KillCard::To != 0 ) {
		$KillCard::On = false;
		KillCard::Visible(false);
	}
	else {
		// the model stays put and pops up once the card has stopped: set while it moves, it doesn't draw
		Control::SetVisible("KillCard::Model", true);
		Schedule::Add("KillCard::Dance();", 0.02, "KillCardDance");
	}
}

function KillCard::Move(%x) {
	$KillCard::At = %x;
	KillCard::Put("Panel", %x);
	KillCard::Put("Top", %x);
	KillCard::Put("Name", %x);
	KillCard::Put("Gun", %x);
	KillCard::Put("Count", %x);
}

function KillCard::Put(%name, %x) {
	%c = $KillCard::Id[%name];
	%c.position = ($KillCard::X[%name] + %x) @ " " @ $KillCard::Y[%name];
}

if ( !$KillCard::Loaded ) {
	Event::Attach(eventClientKilled, KillCard::Kill);
	Event::Attach(eventClientTeamKilled, KillCard::Kill);
	Event::Attach(eventClientSuicided, KillCard::Kill);
	Event::Attach(eventConnectionAccepted, KillCard::Reset);
	Event::Attach(eventChangeMission, KillCard::Reset);
}
KillCard::Init();
