using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelFieldNotesSpiders : PublishedScroll
{
	public OakvaelFieldNotesSpiders() : base("stormhalter.oakvael-field-notes-spiders",
		new Page(
			new ParagraphPageElement("Every spider I found below Oakvael sat in its own web and never left it. It doesn't need to. Neither of you can see the other until you step into its web, and then it bites."),
			new CompositePageElement(new BodyPageElement(23)),
			new ParagraphPageElement("The bite is poisoned. Itsy bitsy they are not. You will find them in Spider City, just below the forest floor, and in the wet caverns of the hobgoblins below that."),
			new ParagraphPageElement("Look before you step into a web, and carry mugwort. A tailor can turn a spider into a jacket of strange leather, which I try not to think about.")
		))
	{
		Title = "Field Notes: Spiders";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on spiders, who never leave their webs.";
		ItemId = 460;
		Group = "Oakvael";
		Order = 9;
	}
}
