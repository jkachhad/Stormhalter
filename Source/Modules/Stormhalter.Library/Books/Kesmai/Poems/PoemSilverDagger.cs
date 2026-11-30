using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class PoemSilverDagger : PublishedScroll
{
	public PoemSilverDagger() : base("stormhalter.silver-dagger",
		new Page(
			new ParagraphPageElement("I did a thing I shouldn't have,\nAnd then a few things more,\nUntil my name went red in town\nAnd friends would bar the door."),
			new CompositePageElement(new ItemPageElement(172)),
			new ParagraphPageElement("I begged the ghost to pardon me.\nIt looked me up and down:\n\"Are you trying to be funny?\"\nThe coldest voice in town."),
			new ParagraphPageElement("A gargoyle had a silver blade.\nI took it, with some pain,\nAnd laid it on the ghost's counter\nAnd asked the ghost again."),
			new ParagraphPageElement("A strange feeling came over me,\nAnd I was clean that day.\nThe ghost, though, kept the dagger.\nHi-yo, silver, away!")
		))
	{
		Title = "A Silver Dagger";
		Author = "a reformed thief";
		Description = "A thief's poem about the ghost in Kesmai town who forgives, for a price.";
		ItemId = 467;
		Quality = ItemQuality.Uncommon;
		Group = "Kesmai";
		Order = 5;
	}
}
