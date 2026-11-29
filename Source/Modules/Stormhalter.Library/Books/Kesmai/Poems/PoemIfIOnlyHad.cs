using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class PoemIfIOnlyHad : PublishedScroll
{
	public PoemIfIOnlyHad() : base("stormhalter.if-i-only-had",
		new Page(
			new ParagraphPageElement("I stand beside my anvil\nFrom sunrise until dark,\nAnd everyone who passes\nMust hear the same remark:"),
			new CompositePageElement(new ItemPageElement(195)),
			new ParagraphPageElement("\"If I only had some iron,\nIf I only had yttril,\nI'd forge a black broadsword\nTo give your foes a chill.\""),
			new ParagraphPageElement("I've whiled away the hours,\nI've dug beneath the town,\nBut all I found were kobolds,\nAnd they all knocked me down."),
			new ParagraphPageElement("So if you're passing, hero,\nWith yttril in your pack\nAnd iron ore beside it,\nI'll forge your sword in black.")
		))
	{
		Title = "If I Only Had";
		Author = "Kesmai's smith";
		Description = "Kesmai's smith on the iron and yttril a black broadsword needs, in verse.";
		ItemId = 467;
		Quality = ItemQuality.Uncommon;
		Group = "Kesmai";
		Order = 5;
	}
}
