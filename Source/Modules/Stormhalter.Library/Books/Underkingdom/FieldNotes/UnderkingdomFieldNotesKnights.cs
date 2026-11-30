using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomFieldNotesKnights : PublishedScroll
{
	public UnderkingdomFieldNotesKnights() : base("stormhalter.underkingdom-field-notes-knights",
		new Page(
			new ParagraphPageElement("The Yasnaki knights are the younger brotherhood's warriors. They march in packs through its halls in platemail, swinging greatswords, and their armor is shiny and chrome, or it was until I hit it."),
			new CompositePageElement(new BodyPageElement(193)),
			new ParagraphPageElement("A knight has no tricks: no spells, no poison, nothing but a greatsword and a very strong arm. Knights swim, so water won't save you, and the brotherhood's wizards and thaumaturges are never far away."),
			new ParagraphPageElement("Deal with the wizards and thaumaturges first, then the knights. Now and then a knight carries a ring or bracelet worth keeping.")
		))
	{
		Title = "Field Notes: Knights";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on the Yasnaki knights, the brotherhood's warriors.";
		ItemId = 455;
		Group = "Underkingdom";
		Order = 24;
	}
}
