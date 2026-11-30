using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengFieldNotesHobgoblins : PublishedScroll
{
	public LengFieldNotesHobgoblins() : base("stormhalter.leng-field-notes-hobgoblins",
		new Page(
			new ParagraphPageElement("Hobgoblins keep the old stables behind the veil west of Leng town, and roam the old city above it and the dungeons beneath the cliffs. Hi-ho, hi-ho, it's off to work they go, and the work is you."),
			new CompositePageElement(new BodyPageElement(78)),
			new ParagraphPageElement("Most carry a longsword and wear leather armor. The ones with gilt daggers are mages: they stun you, and now and then cast death, so deal with them first."),
			new ParagraphPageElement("Now and then a mage carries a pine wand. Leng's tanner can make a hobgoblin's hide into leather armor.")
		))
	{
		Title = "Field Notes: Hobgoblins";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on hobgoblins, who keep the old stables.";
		ItemId = 455;
		Group = "Leng";
		Order = 14;
	}
}
