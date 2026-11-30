using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelFieldNotesGriffins : PublishedScroll
{
	public OakvaelFieldNotesGriffins() : base("stormhalter.oakvael-field-notes-griffins",
		new Page(
			new ParagraphPageElement("A griffin is half eagle, half lion and all trouble. The eagle has landed, and unfortunately so has the lion. Griffins circle the forest floor around Oakvael. They fly, they see in the dark, and they shrug off a little of every spell."),
			new CompositePageElement(new BodyPageElement(25)),
			new ParagraphPageElement("A griffin tears at you with its beak, buries its talons in you, which leaves you dazed, and pummels you with its wings. Many carry clear balm, and some carry an ochre egg."),
			new ParagraphPageElement("A tailor can make a griffin from the forest into a vest of feathers that helps you resist blindness. In the grove far below, griffins go by terrified wildlife, and the grove's centaurs take it badly when one dies.")
		))
	{
		Title = "Field Notes: Griffins";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on griffins, who are half eagle and half lion.";
		ItemId = 474;
		Group = "Oakvael";
		Order = 9;
	}
}
