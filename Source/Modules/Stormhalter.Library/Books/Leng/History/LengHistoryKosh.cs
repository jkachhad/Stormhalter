using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengHistoryKosh : PublishedBook
{
	public LengHistoryKosh() : base("stormhalter.leng-coming-of-kosh",
		new Page(
			new ParagraphPageElement("In Leng the brothers tried again. They gathered what lore they had left, drew their circle, and called up a dragon to send against the Grand Order."),
			new ParagraphPageElement("This time the summoning worked better than anyone wanted. The dragon of Droon, it turned out, had been one of the lesser dragons. What answered in Leng was a Great Dragon named Kosh, and he had been enjoying a very long sleep.")
		),
		new Page(
			new CompositePageElement(new BodyPageElement(94)),
			new ParagraphPageElement("The brothers had planned for everything except success. Kosh ate the first of them before the chanting stopped, and the rest before they reached the door. None escaped. One of them, it is said, cried, \"It's alive!\" That was true of Kosh, and soon of nobody else in the room."),
			new ParagraphPageElement("Then he flew out over the plains and terrorized the country until he found a cave high in the cliffs that suited him. He lives there still.")
		),
		new Page(
			new ParagraphPageElement("Some say the brothers found no rest even then. The wraiths who haunt the old city above town are said to be their restless souls, still walking the streets they ruled before Kosh had them for supper."),
			new ParagraphPageElement("As for the government the brothers had controlled, it woke the next morning with no one pulling its strings, and Leng came very close to having no government at all. My last book tells who stepped in, and where he went.")
		))
	{
		Title = "The Coming of Kosh";
		Author = "Zod the Mighty";
		Description = "The second of Zod the Mighty's histories of Leng: the great dragon the brotherhood called up, and what he did to them.";
		ItemId = 426;
		Quality = ItemQuality.Uncommon;
		Group = "Leng";
		Order = 12;
	}
}
