using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomFieldNotesLightningOrcs : PublishedScroll
{
	public UnderkingdomFieldNotesLightningOrcs() : base("stormhalter.underkingdom-field-notes-lightning-orcs",
		new Page(
			new ParagraphPageElement("Some of the Underkingdom's orcs and hobgoblins learned to throw lightning from the Yasnaki, and they have been showing off ever since. Orcs with staves throw it in the caves below the kobold town, which I call Electric Avenue, and in the halls beyond. Hobgoblins with longswords throw it in and around the Troll King's courtyard."),
			new CompositePageElement(new BodyPageElement(17), new BodyPageElement(78)),
			new ParagraphPageElement("They throw their bolts from across the room, and the hobgoblins shrug off a little lightning themselves. A thaumaturge's lightning resistance spell is worth casting before you walk in."),
			new ParagraphPageElement("Close in fast. Now and then one carries a steel wand that throws lightning of its own, so you can return the favor.")
		))
	{
		Title = "Field Notes: Lightning Orcs";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on the orcs and hobgoblins of the Underkingdom who throw lightning.";
		ItemId = 457;
		Group = "Underkingdom";
		Order = 24;
	}
}
