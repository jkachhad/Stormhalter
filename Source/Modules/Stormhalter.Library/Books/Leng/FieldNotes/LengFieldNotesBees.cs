using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengFieldNotesBees : PublishedScroll
{
	public LengFieldNotesBees() : base("stormhalter.leng-field-notes-bees",
		new Page(
			new ParagraphPageElement("Leng's bees are small, and that is the only nice thing about them. They swarm on the plains south-east of town and on the cliffs where the griffins nest, and you will not see one until it is on top of you."),
			new CompositePageElement(new BodyPageElement(89)),
			new ParagraphPageElement("They fly, and their sting is poisoned. Float like a butterfly, sting like a bee, the saying goes; these skip the floating. Their armor turns aside many blows."),
			new ParagraphPageElement("They carry nothing but a little gold, and they rarely come alone. Carry mugwort, and swat quickly.")
		))
	{
		Title = "Field Notes: Bees";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on Leng's bees, who are small, and rarely alone.";
		ItemId = 451;
		Group = "Leng";
		Order = 14;
	}
}
