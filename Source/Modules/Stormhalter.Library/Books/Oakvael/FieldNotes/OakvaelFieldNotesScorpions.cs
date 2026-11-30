using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelFieldNotesScorpions : PublishedScroll
{
	public OakvaelFieldNotesScorpions() : base("stormhalter.oakvael-field-notes-scorpions",
		new Page(
			new ParagraphPageElement("Scorpions share Spider City, just below the forest floor, with the spiders, and they resent the name. A scorpion crushes you in its claws and stings with its tail, which poisons you and leaves you dazed. Get over here, the claws seem to say."),
			new CompositePageElement(new BodyPageElement(91)),
			new ParagraphPageElement("Its carapace turns aside many blows, so bring patience and mugwort. A tailor can make nothing at all from a scorpion."),
			new ParagraphPageElement("Two far bigger scorpions keep the lich twins company in the Temple of the Undead. Only weapons that glow blue bite those, and of all the spells only death, the ice spear and, oddly, the magic missile.")
		))
	{
		Title = "Field Notes: Scorpions";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on scorpions, and their claws and tails.";
		ItemId = 459;
		Group = "Oakvael";
		Order = 9;
	}
}
