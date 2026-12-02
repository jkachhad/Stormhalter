using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengFieldNotesSandwyrms : PublishedScroll
{
	public LengFieldNotesSandwyrms() : base("stormhalter.leng-field-notes-sandwyrms",
		new Page(
			new ParagraphPageElement("The plains around Leng town are full of sandwyrms, and you will not see one until it is right beside you. Then it comes rolling in the deep, straight over the top of you."),
			new CompositePageElement(new FloorPageElement(18), new BodyPageElement(86)),
			new ParagraphPageElement("When it isn't rolling over you, it bites, and the bite is poisoned. Fire and ice do nothing to it, so wizards should bring a sword."),
			new ParagraphPageElement("Some carry a star ruby with a strange glow at its core. Fighters, martial artists and thieves who hold one in hand can step through the veil west of town. Leng's tanner can make a sandwyrm's hide into leather armor.")
		))
	{
		Title = "Field Notes: Sandwyrms";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on sandwyrms, who wait beneath the sand.";
		ItemId = 475;
		Group = "Leng";
		Order = 14;
	}
}
