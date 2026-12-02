using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengFieldNotesHyenas : PublishedScroll
{
	public LengFieldNotesHyenas() : base("stormhalter.leng-field-notes-hyenas",
		new Page(
			new ParagraphPageElement("Hyenas hunt in packs on the plains east of Leng town. Nobody needs to release the hounds here: hyenas release themselves."),
			new CompositePageElement(new BodyPageElement(27)),
			new ParagraphPageElement("They rake with their claws, sink in their teeth and lunge at you, and their thick hides turn aside some blows."),
			new ParagraphPageElement("They carry nothing but a little gold. Leng's tanner can make a hyena's skin into a jacket, which is the best revenge I know.")
		))
	{
		Title = "Field Notes: Hyenas";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on hyenas, who hunt in packs east of Leng town.";
		ItemId = 476;
		Group = "Leng";
		Order = 14;
	}
}
