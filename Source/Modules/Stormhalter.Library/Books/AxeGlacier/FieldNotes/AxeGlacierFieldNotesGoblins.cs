using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierFieldNotesGoblins : PublishedScroll
{
	public AxeGlacierFieldNotesGoblins() : base("stormhalter.axe-glacier-field-notes-goblins",
		new Page(
			new ParagraphPageElement("Goblins live all over Axe Glacier: in the caves near town, on the lower glacier and Lightning Mesa, in the Ogre Caves, in the Dungeon of Doom, and even in the yeti's lair. To the yeti, goblins are what's for dinner, eventually."),
			new CompositePageElement(new BodyPageElement(31)),
			new ParagraphPageElement("Most swing battle axes or longswords. Some hang back and shoot with bows, and some carry black staffs and throw fireballs and magic missiles, so deal with those first."),
			new ParagraphPageElement("Keep a goblin's battle axe: parts of the giant's castle let you through only with one in hand. A tailor can turn goblin hides into leather armor.")
		))
	{
		Title = "Field Notes: Goblins";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on the goblins of Axe Glacier, and why you should keep their axes.";
		ItemId = 451;
		Group = "Axe Glacier";
		Order = 19;
	}
}
