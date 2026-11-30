using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierFieldNotesOgres : PublishedScroll
{
	public AxeGlacierFieldNotesOgres() : base("stormhalter.axe-glacier-field-notes-ogres",
		new Page(
			new ParagraphPageElement("Ogres, I was told, are like onions: they have layers. I checked, carefully. Every layer was angry. Legend says they were fighters once, until the Brotherhood of Yasnac caught them hiding in the caves and changed them."),
			new CompositePageElement(new BodyPageElement(11)),
			new ParagraphPageElement("They live in the Ogre Caves, as you'd hope, and on the lower and upper glacier, in Chaos Town and in the Dungeon of Doom. Every one swings a halberd, sees in the dark and walks straight through webs. The ones higher up the mountain shrug off a little of every spell."),
			new ParagraphPageElement("Now and then an ogre carries steel gauntlets. A tailor can make its hide into leather armor.")
		))
	{
		Title = "Field Notes: Ogres";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on ogres, who have layers, or so I was told.";
		ItemId = 455;
		Group = "Axe Glacier";
		Order = 19;
	}
}
