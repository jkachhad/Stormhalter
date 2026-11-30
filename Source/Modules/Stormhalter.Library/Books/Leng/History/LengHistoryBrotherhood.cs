using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengHistoryBrotherhood : PublishedBook
{
	public LengHistoryBrotherhood() : base("stormhalter.leng-brotherhood-in-leng",
		new Page(
			new ParagraphPageElement("I am Zod, called the Mighty, and I have followed my little sister AseLaind through the portals again. She wrote of a dangerous country of desert plains and cliffs, known to its people as Leng. She did not mention the heat, the sandstorms, or that Leng's history is even darker than Kesmai's."),
			new ParagraphPageElement("Leng was a stronghold of the Brotherhood of Yasnac too. Beneath Kesmai the brothers hid their work under a fishing village. In Leng they never troubled to hide it at all.")
		),
		new Page(
			new CompositePageElement(new FloorPageElement(18), new BodyPageElement(38)),
			new ParagraphPageElement("The Inner Circle of Leng had taken hold of the government itself, and the brothers did their business in the open. Anyone who objected received an offer they couldn't refuse, and soon afterwards developed a habit of disappearing."),
			new ParagraphPageElement("To this day, people here will tell you, quietly, that the drake and the dragon high in the cliffs both look a little overweight. They let you draw your own conclusions.")
		),
		new Page(
			new ParagraphPageElement("When the dragon of Droon broke loose in Kesmai and the brotherhood fell there, some of the few who escaped came here, where friends were waiting. They healed their wounds and tried to piece together the lore they had lost, most of which now lay under a dragon."),
			new ParagraphPageElement("They had not forgiven Mu, and they still meant to destroy the Grand Order of Thaumaturges. They still believed a dragon was the way to do it. My next book tells how that went: badly, as before, but on a grander scale.")
		))
	{
		Title = "The Brotherhood in Leng";
		Author = "Zod the Mighty";
		Description = "The first of Zod the Mighty's histories of Leng: how the brotherhood ruled a land of sand.";
		ItemId = 444;
		Quality = ItemQuality.Uncommon;
		Group = "Leng";
		Order = 12;
	}
}
