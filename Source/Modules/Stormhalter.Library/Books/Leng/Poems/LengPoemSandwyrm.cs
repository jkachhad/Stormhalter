using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengPoemSandwyrm : PublishedScroll
{
	public LengPoemSandwyrm() : base("stormhalter.leng-beneath-the-sand",
		new Page(
			new ParagraphPageElement("I lie beneath the desert sand\nAround the edge of town,\nTill someone walks right next to me.\nAnd then I roll them down."),
			new CompositePageElement(new FloorPageElement(18), new BodyPageElement(86)),
			new ParagraphPageElement("I roll on over heroes bold,\nAnd then I bite them too.\nThe poison in my toothy maw\nWill make them turn quite blue."),
			new ParagraphPageElement("The wizards fling their fire at me,\nTheir ice storms and their spears.\nI yawn and roll on over them.\nThe sand soaks up their tears."),
			new ParagraphPageElement("And should you win, you just might find\nA ruby, glowing red.\nSo hum: another bites the dust.\nThen mind the sand ahead.")
		))
	{
		Title = "Beneath the Sand";
		Author = "a sandwyrm of the plains";
		Description = "A sandwyrm of the plains around Leng town on its work, in verse.";
		ItemId = 465;
		Quality = ItemQuality.Uncommon;
		Group = "Leng";
		Order = 15;
	}
}
