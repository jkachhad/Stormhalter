using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengFieldNotesCentaurs : PublishedScroll
{
	public LengFieldNotesCentaurs() : base("stormhalter.leng-field-notes-centaurs",
		new Page(
			new ParagraphPageElement("Centaurs roam the plains around Leng town, the cliffs where the griffins nest, and the ledge at the top of the waterfalls. Each one is a horse with no name and a very fine crossbow."),
			new CompositePageElement(new BodyPageElement(3)),
			new ParagraphPageElement("They keep their distance and shoot, so close in quickly or bring a bow of your own."),
			new ParagraphPageElement("Leng's tanner can turn a centaur's hide into leather armor, if you can get the centaur to the tanner.")
		))
	{
		Title = "Field Notes: Centaurs";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on centaurs, the archers of Leng's plains and cliffs.";
		ItemId = 473;
		Group = "Leng";
		Order = 14;
	}
}
