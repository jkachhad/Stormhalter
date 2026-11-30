using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomHistoryIsland : PublishedBook
{
	public UnderkingdomHistoryIsland() : base("stormhalter.underkingdom-island-in-the-dark",
		new Page(
			new ParagraphPageElement("I am Zod, called the Mighty. I followed my sister's maps through the ice of Axe Glacier and out into the Underkingdom, and there I found a town of kobolds who were, for once, glad to see me."),
			new ParagraphPageElement("These kobolds are lawful folk. Their town stands on the surface and in the rock beneath it, an island of lamplight in a very dark sea, and they have held it against everything below for longer than anyone can remember.")
		),
		new Page(
			new CompositePageElement(new BodyPageElement(119), new BodyPageElement(117)),
			new ParagraphPageElement("Their trouble is the Troll King, who rules the trolls, orcs and hobgoblins of the deep halls and has decided that this kingdom isn't big enough for the both of them. Once his army climbed as far as the caverns just below the town before the kobolds threw it back. His sentries still watch those caverns, waiting for another try."),
			new ParagraphPageElement("He trains new troops in two jungles he keeps underground. I have fought in both, and the goblins there have the best fists in the Underkingdom. One of them still owes me a tooth.")
		),
		new Page(
			new ParagraphPageElement("Then the Troll King stole the kobold king's daughter and locked her in his jail. His price for her is the kobold crown. The king, who calls himself KooKoo the Mighty, no relation, said no and sent for heroes instead. We get on very well."),
			new ParagraphPageElement("So the kobolds hold their town, as they always have, and wait for help to come."),
			new ParagraphPageElement("The kobold town is your home in the Underkingdom. Its folk are lawful, so mind your manners there: they hit back hard.")
		))
	{
		Title = "An Island in the Dark";
		Author = "Zod the Mighty";
		Description = "The first of Zod the Mighty's histories of the Underkingdom: the kobold town, and the king who wants it.";
		ItemId = 430;
		Quality = ItemQuality.Uncommon;
		Group = "Underkingdom";
		Order = 22;
	}
}
