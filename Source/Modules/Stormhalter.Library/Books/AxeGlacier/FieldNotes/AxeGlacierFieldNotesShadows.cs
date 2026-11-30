using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierFieldNotesShadows : PublishedScroll
{
	public AxeGlacierFieldNotesShadows() : base("stormhalter.axe-glacier-field-notes-shadows",
		new Page(
			new ParagraphPageElement("Hello darkness, my old friend: that is how you greet a shadow, because darkness is all you will see of it. Shadows haunt the Ogre Caves, and they only show themselves when they are right beside you."),
			new CompositePageElement(new BodyPageElement(57)),
			new ParagraphPageElement("A shadow throws a cloud of magical darkness over you, then stabs at you with a spear from inside it. It sees in the dark perfectly well. Like everything undead it leaves no body, so whatever it carried falls to the floor."),
			new ParagraphPageElement("If the lights go out in the Ogre Caves, a shadow is next to you, so swing. A thaumaturge's spell to turn the undead hurts them.")
		))
	{
		Title = "Field Notes: Shadows";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on the shadows of the Ogre Caves, who bring the dark with them.";
		ItemId = 476;
		Group = "Axe Glacier";
		Order = 19;
	}
}
