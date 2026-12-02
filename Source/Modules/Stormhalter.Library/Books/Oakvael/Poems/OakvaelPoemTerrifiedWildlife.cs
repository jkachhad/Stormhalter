using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelPoemTerrifiedWildlife : PublishedScroll
{
	public OakvaelPoemTerrifiedWildlife() : base("stormhalter.oakvael-terrified-wildlife",
		new Page(
			new ParagraphPageElement("They call me terrified wildlife,\nAnd frankly, that is fair:\nI'm one of the last in the grove,\nAnd something's always there."),
			new CompositePageElement(new BodyPageElement(39)),
			new ParagraphPageElement("The dryads curse, the snakes appear,\nThe necrotrophs just grin,\nThe centaurs swing their hammers round,\nAnd then you wander in."),
			new ParagraphPageElement("I tell myself: don't panic, boar,\nBut panic all the same,\nSo when you come, I charge at you.\nI'm terrified. Not tame."),
			new ParagraphPageElement("So strike me down, if strike you must,\nThe centaurs will turn red,\nAnd ask you how you ever could,\nThen hit you on the head.")
		))
	{
		Title = "Terrified Wildlife";
		Author = "a boar in the last grove";
		Description = "A boar from the last grove explains why it is terrified, and why you should be too.";
		ItemId = 462;
		Quality = ItemQuality.Uncommon;
		Group = "Oakvael";
		Order = 10;
	}
}
