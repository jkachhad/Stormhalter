using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomFieldNotesCursedTrolls : PublishedScroll
{
	public UnderkingdomFieldNotesCursedTrolls() : base("stormhalter.underkingdom-field-notes-cursed-trolls",
		new Page(
			new ParagraphPageElement("The trolls of the Underkingdom learned magic from the Yasnaki, and they learned the unkind sort. Curse trolls lurk in the caves below the kobold town. Death trolls roam the halls around the Troll King's palace, and a few sit in the cells of his jail."),
			new CompositePageElement(new BodyPageElement(64)),
			new ParagraphPageElement("Both carry longswords and wear no armor. A curse troll curses you from across the room; a death troll casts death, which is worse. \"Curses, foiled again,\" I said, every time one caught me."),
			new ParagraphPageElement("Close in before they can cast again, and keep healing ready. The tanner can make their hides into leather armor.")
		))
	{
		Title = "Field Notes: Cursed Trolls";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on the trolls of the Underkingdom who curse, and the ones who cast death.";
		ItemId = 453;
		Group = "Underkingdom";
		Order = 24;
	}
}
