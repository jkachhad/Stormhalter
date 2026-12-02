using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomFieldNotesStalkers : PublishedScroll
{
	public UnderkingdomFieldNotesStalkers() : base("stormhalter.underkingdom-field-notes-stalkers",
		new Page(
			new ParagraphPageElement("Stalkers haunt the halls of the undead, far below the Troll King's palace, and they live up to the name. You won't see one until it is nearly beside you, and when it finds you, it puts out the lights."),
			new CompositePageElement(new BodyPageElement(57)),
			new ParagraphPageElement("It sees perfectly well in its own darkness and stabs at you with a spear. It shrugs off a little of every death spell, but a thaumaturge's spell to turn the undead hurts it. Like all the undead it leaves no body, so whatever it carried falls to the floor."),
			new ParagraphPageElement("When the lights go out, turn around, bright eyes, and keep your friends close and your back to a wall.")
		))
	{
		Title = "Field Notes: Stalkers";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on stalkers, who put out the lights.";
		ItemId = 477;
		Group = "Underkingdom";
		Order = 24;
	}
}
