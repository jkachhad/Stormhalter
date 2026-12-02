using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengFieldNotesManticoras : PublishedScroll
{
	public LengFieldNotesManticoras() : base("stormhalter.leng-field-notes-manticoras",
		new Page(
			new ParagraphPageElement("The manticora has teeth at one end, a stinger at the other and claws in between, and it flies. One prowls the dunes west of Leng town, and more guard the drake's halls at the very top of the cliffs."),
			new CompositePageElement(new BodyPageElement(2)),
			new ParagraphPageElement("It bites, it claws, and its tail stings with poison, so carry mugwort. Poison can't hurt it back. In the desert, the mighty desert, the manticora does not sleep tonight."),
			new ParagraphPageElement("Leng's tanner can make its fur into a long coat. Wear it in the desert at your own risk.")
		))
	{
		Title = "Field Notes: Manticoras";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on manticoras, who bite, claw and sting.";
		ItemId = 474;
		Group = "Leng";
		Order = 14;
	}
}
