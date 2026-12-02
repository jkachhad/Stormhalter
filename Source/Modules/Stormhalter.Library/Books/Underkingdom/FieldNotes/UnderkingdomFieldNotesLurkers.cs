using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomFieldNotesLurkers : PublishedScroll
{
	public UnderkingdomFieldNotesLurkers() : base("stormhalter.underkingdom-field-notes-lurkers",
		new Page(
			new ParagraphPageElement("Lurkers live in the water: the lake outside the kobold town, the pools of the caves below it, and the pond in the Troll King's courtyard. They can't leave it, and you won't see one until it is close enough to grab you. Nobody who meets one asks to see its octopus's garden."),
			new CompositePageElement(new BodyPageElement(161)),
			new ParagraphPageElement("A lurker whips you with its tentacles and bites, and the bite is poisoned. Poison does nothing to the lurker itself."),
			new ParagraphPageElement("Every lurker I have opened carried a potion: stamina, mana, or now and then youth. The tanner can make leather armor from its hide. Its biggest cousin, Orugugra, lives in the river of blood far below. Carry mugwort, and fight them from the shore.")
		))
	{
		Title = "Field Notes: Lurkers";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on lurkers, who live in the water and never leave it.";
		ItemId = 474;
		Group = "Underkingdom";
		Order = 24;
	}
}
