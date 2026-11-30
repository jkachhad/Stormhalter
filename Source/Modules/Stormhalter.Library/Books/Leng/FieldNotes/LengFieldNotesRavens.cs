using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengFieldNotesRavens : PublishedScroll
{
	public LengFieldNotesRavens() : base("stormhalter.leng-field-notes-ravens",
		new Page(
			new ParagraphPageElement("Ravens nest in the old city above Leng town and on the cliffs where the griffins live. Quoth the raven: nothing at all. They never say a word, and you will not see one until it is on top of you."),
			new CompositePageElement(new BodyPageElement(71)),
			new ParagraphPageElement("They buffet you with their wings, peck in a flurry and go for your eyes, and their quick wings turn aside some blows. The ravens of the cliffs see in the dark."),
			new ParagraphPageElement("Ravens like shiny things. Now and then one carries gems, a balm or a glass orb, which makes them worth the swatting.")
		))
	{
		Title = "Field Notes: Ravens";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on ravens, who go for the eyes.";
		ItemId = 453;
		Group = "Leng";
		Order = 14;
	}
}
