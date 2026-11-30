using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelAccountCorrupter : PublishedBook
{
	public OakvaelAccountCorrupter() : base("stormhalter.oakvael-corrupter-of-the-grove",
		new Page(
			new CompositePageElement(new BodyPageElement(234)),
			new ParagraphPageElement("At the rotten heart of the last grove lives the Corrupter of the Grove, the greatest of the necrotrophs. Its smaller cousins creep through the deep grove, and the tainted dryads there can grow a new one out of you. You feel something writhing under your skin first. That is your warning, and your cue to stand somewhere else."),
			new ParagraphPageElement("The Corrupter never strays far from home. It swims, breathes water and sees in the dark, so there is nowhere to hide from it in its own hall.")
		),
		new Page(
			new ParagraphPageElement("It swings a black staff and calls down fire storms. Worse, after it targets you, it giggles gleefully, fire reflecting from its eyes, and a moment later the ground where you stood explodes and a whirlwind follows. When it giggles, move. Burn, baby, burn, it seemed to think, and I did, a little."),
			new ParagraphPageElement("It hits like a falling oak, though it never lands a critical blow, which is the only mercy it shows. It left a heap of gold. Bring a large party, keep your healers back, and keep moving whenever it giggles.")
		))
	{
		Title = "The Corrupter of the Grove";
		Author = "Lorcan Fernhollow";
		Description = "A famed adventurer's account of the Corrupter of the Grove, the greatest of the necrotrophs.";
		ItemId = 442;
		Quality = ItemQuality.Rare;
		Group = "Oakvael";
		Order = 8;
	}
}
