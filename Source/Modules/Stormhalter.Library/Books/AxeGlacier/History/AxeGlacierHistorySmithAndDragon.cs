using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierHistorySmithAndDragon : PublishedBook
{
	public AxeGlacierHistorySmithAndDragon() : base("stormhalter.axe-glacier-smith-and-the-dragon",
		new Page(
			new ParagraphPageElement("When the town was young, an ice dragon came to live at the top of the glacier. Nobody knew where from. Now and then she swooped down for a few valuables and a few townsfolk, and the town learned to live with it, the way you learn to live with weather."),
			new ParagraphPageElement("Then one day she came down angry and stayed. Arrows, rocks and swords bounced off her. Of the few who lived through that night, one was the town's smith, who lost his whole family and swore she would pay.")
		),
		new Page(
			new CompositePageElement(new ItemPageElement(125)),
			new ParagraphPageElement("He worked his forge for many sleepless nights, mixing silver with stranger metals, until he had a greataxe that could bite her. He forged more, armed the townsfolk and led them up the glacier. She killed them one by one, until only the smith was left, swinging through a night, a day and another night, until his axe found her eye."),
			new ParagraphPageElement("He carried her hoard down the mountain and has kept to his forge in town ever since, alone, behind a door that opens only at night. The other smith, the one with a daughter, came later and works high on the upper glacier.")
		),
		new Page(
			new ParagraphPageElement("He also learned her curse: she always comes back. It is Groundhog Day for dragon slayers up here. Since then a drake, the ice dragon and a yeti have taken the caves where the river began, one above the other. Old adventurers called them the Trio, and most of those adventurers never got old."),
			new ParagraphPageElement("Bring the smith iron ore and yttril, and hold a moonstone ring at his door at night, and he will forge you a silver greataxe. Nothing else you can swing will hurt the ice dragon.")
		))
	{
		Title = "The Smith and the Dragon";
		Author = "Zod the Mighty";
		Description = "The last of Zod the Mighty's histories of Axe Glacier: the dragon on the ice, the smith who fought her, and the Trio.";
		ItemId = 425;
		Quality = ItemQuality.Uncommon;
		Group = "Axe Glacier";
		Order = 17;
	}
}
