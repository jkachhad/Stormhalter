using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomFieldNotesColoredWyverns : PublishedScroll
{
	public UnderkingdomFieldNotesColoredWyverns() : base("stormhalter.underkingdom-field-notes-colored-wyverns",
		new Page(
			new ParagraphPageElement("The plains outside the kobold town are full of wyverns, and they come in colors: white, red, blue and green. They hunt in small packs, and like their cousins in Kesmai they never fly. Gotta catch 'em all, I thought. They caught me instead."),
			new CompositePageElement(new BodyPageElement(176), new BodyPageElement(177), new BodyPageElement(178), new BodyPageElement(65)),
			new ParagraphPageElement("Each color has its own trick. Fire can't hurt a red one, ice can't hurt a blue one, and lightning can't hurt a white one. A green one has no trick at all, which makes it my favorite."),
			new ParagraphPageElement("They rake you with their claws, bite, and whip you with their tails, and their scales turn aside many blows. Pick your spell by the color. The tanner can make their scales into a vest.")
		))
	{
		Title = "Field Notes: Colored Wyverns";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on the wyverns of the Underkingdom, and what each color shrugs off.";
		ItemId = 475;
		Group = "Underkingdom";
		Order = 24;
	}
}
