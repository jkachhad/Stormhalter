using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengPoemWraith : PublishedScroll
{
	public LengPoemWraith() : base("stormhalter.leng-wraiths-of-the-old-city",
		new Page(
			new ParagraphPageElement("We were the brotherhood of Leng,\nWe ruled the land by fear,\nUntil we called a dragon up.\nHe ate us. Now we're here."),
			new CompositePageElement(new BodyPageElement(50)),
			new ParagraphPageElement("We drift along the old town's streets\nAnd haunt them day and night.\nWe'll cast the death spell now and then,\nBut mostly take your sight."),
			new ParagraphPageElement("We leave no bodies when we fall,\nJust staves and gems and such,\nAnd thaumaturges' turning spells\nStill hurt us very much."),
			new ParagraphPageElement("So come and visit, if you like.\nDon't fear the reaper, friend.\nWe're not the reaper, just his help.\nWe'll meet you at the end.")
		))
	{
		Title = "The Wraiths of the Old City";
		Author = "a wraith of the old city";
		Description = "A wraith of the old city above Leng town invites visitors to stay, in verse.";
		ItemId = 465;
		Quality = ItemQuality.Uncommon;
		Group = "Leng";
		Order = 15;
	}
}
