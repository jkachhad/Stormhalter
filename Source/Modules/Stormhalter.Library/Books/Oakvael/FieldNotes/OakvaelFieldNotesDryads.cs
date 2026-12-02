using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelFieldNotesDryads : PublishedScroll
{
	public OakvaelFieldNotesDryads() : base("stormhalter.oakvael-field-notes-dryads",
		new Page(
			new ParagraphPageElement("Dryads guard the way into the last grove beside its centaurs, and deeper in, where the grove is rotting, the dryads have turned tainted. Both kinds carry a gilt dagger and an iron rod, and both curse."),
			new CompositePageElement(new BodyPageElement(15)),
			new ParagraphPageElement("The curse is the trouble. You feel something writhing under your skin, and a moment later a snake bursts out beside you. From a tainted dryad, it is a necrotroph instead. Snakes on a plane, without the plane."),
			new ParagraphPageElement("The dryads at the grove's edge beg as they die, \"Please, protect the grove now...\" which is rich, coming from them. Now and then one carries a hickory wand. Kill the dryads first, before the snakes pile up.")
		))
	{
		Title = "Field Notes: Dryads";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on dryads, and what their curses grow.";
		ItemId = 476;
		Group = "Oakvael";
		Order = 9;
	}
}
