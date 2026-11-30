using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengAccountKosh : PublishedBook
{
	public LengAccountKosh() : base("stormhalter.leng-kosh-of-the-high-cliffs",
		new Page(
			new CompositePageElement(new BodyPageElement(94)),
			new ParagraphPageElement("Above the cliffs where the griffins nest, a rope climbs to the cave of Kosh, the great dragon who ate the brotherhood. I went up with my friends and my best protection from fire, and I needed all of them."),
			new ParagraphPageElement("Kosh flies, he charges, and he breathes fire across his cave whenever he pleases. We didn't start the fire; he did, every time. Fire can't hurt him back, so leave your fireballs at home.")
		),
		new Page(
			new ParagraphPageElement("His claws, his tail and his wings each knock you down and leave you dazed, and the wings hit hardest. He sees in the dark, and spells to blind, frighten or stun him are wasted. Ice, steel and patience worked, and so did friends who pulled us up as fast as he knocked us down."),
			new ParagraphPageElement("His hoard was worth every bruise: gauntlets of dragon skin that glow blue, a red robe, a bracelet against blindness and fear, boots for falling gently, and a griffin skull he had clearly been saving for later.")
		))
	{
		Title = "Kosh of the High Cliffs";
		Author = "Hesper Flint";
		Description = "A famed adventurer's account of Kosh, the great dragon in his cave above the griffins.";
		ItemId = 421;
		Quality = ItemQuality.Rare;
		Group = "Leng";
		Order = 13;
	}
}
