using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomPoemGuard : PublishedScroll
{
	public UnderkingdomPoemGuard() : base("stormhalter.underkingdom-guard-duty",
		new Page(
			new ParagraphPageElement("I guard the Troll King's palace halls\nWith halberd and with plate,\nAnd charge at every hero who\nComes knocking at the gate."),
			new CompositePageElement(new BodyPageElement(148)),
			new ParagraphPageElement("Some days the earth begins to shake\nAnd flames leap up nearby;\nThat's just the king come home again.\nWe stand up straight. We try."),
			new ParagraphPageElement("A guardian waits past the throne\nFor those who bring the bird.\nIt asks them, \"Are... you... worthy?\"\nWe're not worthy. We've heard."),
			new ParagraphPageElement("So if you storm the palace, friend,\nPlease spare a thought for us:\nWe stand in plate both day and night,\nAnd never make a fuss.")
		))
	{
		Title = "Guard Duty";
		Author = "an elite guard of the Troll King";
		Description = "One of the Troll King's elite guards on the long watch at his palace, in verse.";
		ItemId = 466;
		Quality = ItemQuality.Uncommon;
		Group = "Underkingdom";
		Order = 25;
	}
}
