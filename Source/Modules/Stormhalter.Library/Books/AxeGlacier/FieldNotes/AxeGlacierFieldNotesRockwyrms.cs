using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierFieldNotesRockwyrms : PublishedScroll
{
	public AxeGlacierFieldNotesRockwyrms() : base("stormhalter.axe-glacier-field-notes-rockwyrms",
		new Page(
			new ParagraphPageElement("The rockwyrm can't decide how to spell itself: it calls itself a rockwyrm, but when it rolls over you, it's a rockworm. Either way, it only shows itself when it is right beside you."),
			new CompositePageElement(new BodyPageElement(95)),
			new ParagraphPageElement("They live in the caves of the lower glacier, the Ogre Caves and the Dungeon of Doom. A rockwyrm rolls over you and bites. Swords, maces and arrows bounce off its carapace: whack-a-mole, where the mallet doesn't work."),
			new ParagraphPageElement("Thrust instead: spears, daggers and rapiers go in, and so does anything silver. Cold can't hurt it, poison and webs do nothing, and its carapace won't tan.")
		))
	{
		Title = "Field Notes: Rockwyrms";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on rockwyrms, which you will not see coming.";
		ItemId = 473;
		Group = "Axe Glacier";
		Order = 19;
	}
}
