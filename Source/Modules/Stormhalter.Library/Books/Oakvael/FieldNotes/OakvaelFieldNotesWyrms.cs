using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelFieldNotesWyrms : PublishedScroll
{
	public OakvaelFieldNotesWyrms() : base("stormhalter.oakvael-field-notes-wyrms",
		new Page(
			new ParagraphPageElement("Wyrms crawl the Wyrm Pit, between the Eastern Ledge and the Serpent's Sea. Swords, maces, spears, arrows, poison and most magic do nothing to them. Only silver bites. Kill it with fire, you say? Fire is magic, and a wyrm doesn't care."),
			new CompositePageElement(new BodyPageElement(6)),
			new ParagraphPageElement("A wyrm bites hard and lashes you with its tail, and it runs when a fight turns against it. Of all the spells, only death and the ice spear get through."),
			new ParagraphPageElement("The gargoyles of the Serpent's Sea sometimes carry silver daggers, so take one along. A tailor can turn a wyrm into leather armor, which seems a waste of a good wyrm.")
		))
	{
		Title = "Field Notes: Wyrms";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on wyrms, and the one metal they fear.";
		ItemId = 458;
		Group = "Oakvael";
		Order = 9;
	}
}
