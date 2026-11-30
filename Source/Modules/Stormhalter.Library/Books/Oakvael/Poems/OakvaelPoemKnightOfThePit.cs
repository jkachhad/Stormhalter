using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelPoemKnightOfThePit : PublishedScroll
{
	public OakvaelPoemKnightOfThePit() : base("stormhalter.oakvael-knight-of-the-pit",
		new Page(
			new ParagraphPageElement("I built a pit to test the brave,\nA gauntlet grim and grand,\nAnd now a dragon lives in it,\nMy halberd in her hand."),
			new CompositePageElement(new ItemPageElement(187)),
			new ParagraphPageElement("She whirls the wind around my hall,\nShe sleeps upon my things,\nAnd all night long I listen to\nThe beating of her wings."),
			new ParagraphPageElement("All by myself, I sit and wait\nFor knights both brave and true,\nWho'll slay the Dragon of the pit\nAnd bring my halberd through."),
			new ParagraphPageElement("So if you're lawful, and a knight,\nCome down and do the deed,\nThen lay my halberd at my feet,\nAnd gain the health you need.")
		))
	{
		Title = "My Halberd";
		Author = "the Knight of the Pit";
		Description = "The Knight of the Pit asks, in verse, for her halberd back from the dragon.";
		ItemId = 462;
		Quality = ItemQuality.Uncommon;
		Group = "Oakvael";
		Order = 10;
	}
}
