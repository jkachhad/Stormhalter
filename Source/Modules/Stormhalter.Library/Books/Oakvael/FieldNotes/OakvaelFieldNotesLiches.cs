using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelFieldNotesLiches : PublishedScroll
{
	public OakvaelFieldNotesLiches() : base("stormhalter.oakvael-field-notes-liches",
		new Page(
			new ParagraphPageElement("Liches haunt the Temple of the Undead, and you won't see one until it is right beside you. Their touch ages you, so they would rather you weren't forever young."),
			new CompositePageElement(new BodyPageElement(83)),
			new ParagraphPageElement("From further off, a lich chants and calls down an ice storm, and ice does nothing to it in return. Like everything undead it leaves no body behind, so its treasure falls to the floor, and a thaumaturge's spell to turn the undead hurts it."),
			new ParagraphPageElement("What they drop is worth the trouble: now and then a robe marked with red runes or an oak wand, and very rarely a potion of youth to undo their work. Two ancient liches there have a story of their own.")
		))
	{
		Title = "Field Notes: Liches";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on liches, who would rather you got older.";
		ItemId = 477;
		Group = "Oakvael";
		Order = 9;
	}
}
