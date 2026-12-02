using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomPoemGoogog : PublishedScroll
{
	public UnderkingdomPoemGoogog() : base("stormhalter.underkingdom-great-deal",
		new Page(
			new ParagraphPageElement("Hey, friend! I have a deal for you,\nThe best you'll ever see:\nThe key to the Troll King's treasure,\nFor just a modest fee."),
			new CompositePageElement(new BodyPageElement(134), new ItemPageElement(103)),
			new ParagraphPageElement("The door it fits? Well, let me see,\nIt's in the Troll King's jail.\nA princess waits behind it, but\nThat's quite another tale."),
			new ParagraphPageElement("The price is high, I won't pretend,\nBut think what you'll receive:\nA kobold king's undying thanks,\nAnd a potion, I believe."),
			new ParagraphPageElement("So come and find me in the trees,\nAnd bring a heavy purse.\nJust show me the money, hero.\nI've heard of offers worse.")
		))
	{
		Title = "A Great Deal";
		Author = "Googog";
		Description = "A jungle merchant's sales pitch for his keys, and what they really open, in verse.";
		ItemId = 466;
		Quality = ItemQuality.Uncommon;
		Group = "Underkingdom";
		Order = 25;
	}
}
