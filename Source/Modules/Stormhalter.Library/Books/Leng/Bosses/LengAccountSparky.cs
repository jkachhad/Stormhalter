using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengAccountSparky : PublishedBook
{
	public LengAccountSparky() : base("stormhalter.leng-drake-at-the-top",
		new Page(
			new CompositePageElement(new BodyPageElement(93)),
			new ParagraphPageElement("When the earth shudders all over Leng, one of its great beasts has returned. Sometimes it is the drake who lairs at the very top of the cliffs, above even the waterfalls. People who have never met him call him Sparky. People who have met him call him sir, from a distance."),
			new ParagraphPageElement("Minotaurs, manticoras and liches guard his halls, and it is said he called them there himself. Get past them, and he greets you with lightning bolts. I was thunderstruck more often than I could count.")
		),
		new Page(
			new ParagraphPageElement("His claws and wings knock you flat and leave you dazed, and his tail is poisoned. Lightning can't hurt him, nor fire, poison, ordinary weapons, or spells to blind, frighten or stun. Weapons that glow blue bite him, and so do ice spears and the death spell."),
			new ParagraphPageElement("Wear whatever turns lightning, and bring friends to pull you up. When he fell we found gems, a griffin skull, boots for falling gently, and a small porcelain vial that left me hardier for good. Sparky is a fine name for a pile of treasure.")
		))
	{
		Title = "The Drake at the Top of Leng";
		Author = "Ewan Brask";
		Description = "A famed adventurer's account of the drake the locals call Sparky, at the very top of Leng's cliffs.";
		ItemId = 417;
		Quality = ItemQuality.Rare;
		Group = "Leng";
		Order = 13;
	}
}
