using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomFieldNotesNinjas : PublishedScroll
{
	public UnderkingdomFieldNotesNinjas() : base("stormhalter.underkingdom-field-notes-ninjas",
		new Page(
			new ParagraphPageElement("The Yasnaki ninjas hunt in packs through the halls of the younger brotherhood. They carry no weapons at all, which I took for good news. It wasn't."),
			new CompositePageElement(new BodyPageElement(105)),
			new ParagraphPageElement("They jumpkick, rain fists on you that leave you dazed, and now and then kick you clean off your feet. Cowabunga, I said, on my way to the floor. They wear no armor, but they are very hard to hit."),
			new ParagraphPageElement("Fight them with friends who can pull you up. Now and then one carries a ring or bracelet of the brotherhood's.")
		))
	{
		Title = "Field Notes: Ninjas";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on the Yasnaki ninjas, who need no weapons.";
		ItemId = 473;
		Group = "Underkingdom";
		Order = 24;
	}
}
