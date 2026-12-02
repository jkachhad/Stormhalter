using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengFieldNotesWraiths : PublishedScroll
{
	public LengFieldNotesWraiths() : base("stormhalter.leng-field-notes-wraiths",
		new Page(
			new ParagraphPageElement("Wraiths haunt the old city above Leng town, the old stables and the dungeons beneath the cliffs. Some say they are the souls of the brothers Kosh ate."),
			new CompositePageElement(new BodyPageElement(50)),
			new ParagraphPageElement("A wraith carries a black staff and mostly casts blindness on you. When it wears off you can see clearly now, and what you see is a wraith. Now and then it casts the death spell instead, and that is the one to fear."),
			new ParagraphPageElement("They leave no body, so what they carried falls to the floor: gems, balms, an oak wand now and then, and deep in the dungeons, rarely, a bottle that makes you younger. A thaumaturge's spell to turn the undead hurts them.")
		))
	{
		Title = "Field Notes: Wraiths";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on wraiths, who take your sight first.";
		ItemId = 452;
		Group = "Leng";
		Order = 14;
	}
}
