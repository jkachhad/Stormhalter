using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomAccountDrake : PublishedBook
{
	public UnderkingdomAccountDrake() : base("stormhalter.underkingdom-thunder-on-the-plains",
		new Page(
			new CompositePageElement(new BodyPageElement(93)),
			new ParagraphPageElement("Outside the kobold town lie the plains where the wyverns hunt, and among them wanders a drake. You'll know he is back when the earth shudders. You'll know he has found you when lightning comes down on your head."),
			new ParagraphPageElement("He flies, he charges across the plains faster than you can run, and he throws lightning bolts the way a thaumaturge does. I had never wanted to ride the lightning, and I still don't.")
		),
		new Page(
			new ParagraphPageElement("His claws, tail and wings all knock you down and leave you dazed. Ordinary weapons do nothing to him, nor do poison, most spells, or spells to blind, frighten or stun. Weapons that glow blue hurt him, and so do a wizard's ice spear and a thaumaturge's death. His own lightning doesn't trouble him at all."),
			new ParagraphPageElement("He carried a potion that left me hardier for the rest of my life, and the tanner made his scales into armor. The wyverns were not pleased."),
			new ParagraphPageElement("Fight him with blue-glowing weapons and ice spears, and keep friends close to pull you up.")
		))
	{
		Title = "Thunder on the Plains";
		Author = "Oona Brightwater";
		Description = "A famed adventurer's account of the drake who wanders the plains outside the kobold town.";
		ItemId = 436;
		Quality = ItemQuality.Rare;
		Group = "Underkingdom";
		Order = 23;
	}
}
