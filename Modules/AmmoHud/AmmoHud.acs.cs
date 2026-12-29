// AmmoHud.acs.cs - a bar for each ammo type. A full bar image sits in a box, and the box is
// narrowed to how much ammo you have (the same clipping trick as SpeedHud). The dim bar behind
// it shows the empty part. A bar is "full" at the most you have carried of that ammo.

$AmmoHud::Dir = "Modules/AmmoHud/";
$AmmoHud::Item[0] = "Disc";           $AmmoHud::Name[0] = "Disc";      $AmmoHud::Img[0] = "disc";
$AmmoHud::Item[1] = "Bullet";         $AmmoHud::Name[1] = "Chain";     $AmmoHud::Img[1] = "bullet";
$AmmoHud::Item[2] = "Plasma Bolt";    $AmmoHud::Name[2] = "Plasma";    $AmmoHud::Img[2] = "plasma";
$AmmoHud::Item[3] = "Grenade Ammo";   $AmmoHud::Name[3] = "Grenade";   $AmmoHud::Img[3] = "grenade";
$AmmoHud::Item[4] = "Mortar Ammo";    $AmmoHud::Name[4] = "Mortar";    $AmmoHud::Img[4] = "mortar";

function AmmoHud::Init() {
	if ( $AmmoHud::Loaded )
		return;
	$AmmoHud::Loaded = true;

	Hud::New::Shaded("AmmoHud::Container", 10, 300, 186, 88, AmmoHud::Wake, AmmoHud::Sleep);

	for ( %i = 0; %i < 5; %i++ ) {
		%y = 5 + %i * 16;
		newObject("AmmoHud::Name" @ %i, FearGuiFormattedText, 6, %y, 46, 14);
		newObject("AmmoHud::Off" @ %i,  FearGuiFormattedText, 56, %y + 2, 100, 9);
		newObject("AmmoHud::Clip" @ %i, SimGui::Control, 56, %y + 2, 100, 9);
		newObject("AmmoHud::Bar" @ %i,  FearGuiFormattedText, 0, 0, 100, 9);
		newObject("AmmoHud::Num" @ %i,  FearGuiFormattedText, 160, %y, 24, 14);
		addToSet("AmmoHud::Clip" @ %i, "AmmoHud::Bar" @ %i);
		Hud::Add("AmmoHud::Container", "AmmoHud::Name" @ %i);
		Hud::Add("AmmoHud::Container", "AmmoHud::Off" @ %i);
		Hud::Add("AmmoHud::Container", "AmmoHud::Clip" @ %i);
		Hud::Add("AmmoHud::Container", "AmmoHud::Num" @ %i);
		Control::SetValue("AmmoHud::Name" @ %i, "<f1>" @ $AmmoHud::Name[%i]);
		Control::SetValue("AmmoHud::Off" @ %i, "<B0,0:" @ $AmmoHud::Dir @ "ammo_off.png>");
		Control::SetValue("AmmoHud::Bar" @ %i, "<B0,0:" @ $AmmoHud::Dir @ "ammo_" @ $AmmoHud::Img[%i] @ ".png>");
	}
}

function AmmoHud::Wake() {
	for ( %i = 0; %i < 5; %i++ )
		$AmmoHud::Said[%i] = -1;          // draw everything again
	AmmoHud::Update();
}

function AmmoHud::Sleep() {
	Schedule::Cancel("AmmoHud");
}

function AmmoHud::Update() {
	for ( %i = 0; %i < 5; %i++ ) {
		%n = getItemCount($AmmoHud::Item[%i]);
		if ( %n == $AmmoHud::Said[%i] )
			continue;
		$AmmoHud::Said[%i] = %n;
		if ( %n > $AmmoHud::Full[%i] )
			$AmmoHud::Full[%i] = %n;
		%w = 0;
		if ( %n > 0 )
			%w = floor(100 * %n / $AmmoHud::Full[%i] + 0.5);
		%c = Control::getId("AmmoHud::Clip" @ %i);
		%b = Control::getId("AmmoHud::Bar" @ %i);
		%c.extent = %w @ " 9";
		%b.extent = "100 9";              // a text control shrinks with its box, so set it back
		Control::SetValue("AmmoHud::Num" @ %i, "<f1>" @ %n);
	}
	Schedule::Add("AmmoHud::Update();", 0.1, "AmmoHud");
}

AmmoHud::Init();
