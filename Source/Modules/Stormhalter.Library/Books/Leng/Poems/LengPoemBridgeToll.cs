using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengPoemBridgeToll : PublishedScroll
{
	public LengPoemBridgeToll() : base("stormhalter.leng-toll-for-the-bridge",
		new Page(
			new ParagraphPageElement("I guard the bridge east of the town,\nI've guarded it for years.\nWho crosses pays a toll to me\nIn bruises, gold, or tears."),
			new CompositePageElement(new BodyPageElement(79)),
			new ParagraphPageElement("My spiked club sweeps you off your feet,\nMy forehead rings your bell,\nAnd if you think to burn me, wiz,\nI like the heat as well."),
			new ParagraphPageElement("Your ice just tickles, more or less,\nMy chainmail turns your blade,\nAnd when at last you lay me low,\nI'm back. The toll's unpaid."),
			new ParagraphPageElement("So heed the Queen: just walk around,\nThe way her posters say.\nBut if you're set on crossing, friend,\nThe troll toll's due today.")
		))
	{
		Title = "A Toll for the Bridge";
		Author = "the troll on the bridge";
		Description = "The troll on the bridge east of Leng town explains his toll, in verse.";
		ItemId = 465;
		Quality = ItemQuality.Uncommon;
		Group = "Leng";
		Order = 15;
	}
}
