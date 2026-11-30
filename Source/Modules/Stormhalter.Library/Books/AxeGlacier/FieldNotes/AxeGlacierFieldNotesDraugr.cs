using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierFieldNotesDraugr : PublishedScroll
{
	public AxeGlacierFieldNotesDraugr() : base("stormhalter.axe-glacier-field-notes-draugr",
		new Page(
			new ParagraphPageElement("Draugr warriors guard the crypt below the Dungeon of Doom: the dead who didn't stay that way, in plate armor with longswords and shields. They are quick, and cold doesn't touch them. Down there, every night is thriller night."),
			new CompositePageElement(new BodyPageElement(243)),
			new ParagraphPageElement("When one falls, its death sends shivers down your spine, and every draugr that sees it roars and hits harder. Enough of that and they turn red. The vile necromancer nearby grows stronger the same way."),
			new ParagraphPageElement("Fight them one at a time, out of sight of the rest. A thaumaturge's spell to turn the undead hurts them, though unlike most undead they leave a body.")
		))
	{
		Title = "Field Notes: Draugr";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on draugr, who get angrier every time one of them falls.";
		ItemId = 477;
		Group = "Axe Glacier";
		Order = 19;
	}
}
