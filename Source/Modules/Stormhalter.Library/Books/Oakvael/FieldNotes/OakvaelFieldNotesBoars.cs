using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelFieldNotesBoars : PublishedScroll
{
	public OakvaelFieldNotesBoars() : base("stormhalter.oakvael-field-notes-boars",
		new Page(
			new ParagraphPageElement("Boars roam the forest floor around Oakvael in packs, and a pack of boars has only one idea, which is you. They gore you with their tusks and trample you with their hooves, and they take a hit well."),
			new CompositePageElement(new BodyPageElement(39)),
			new ParagraphPageElement("In the grove far below, boars count as terrified wildlife, and they charge. Kill one there and the centaurs who defend the grove turn red with rage and hit harder. They take wildlife personally."),
			new ParagraphPageElement("A tailor will turn a boar from the forest into a jacket of strange leather. It is nothing special, but that'll do, pig.")
		))
	{
		Title = "Field Notes: Boars";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on boars, who travel in packs.";
		ItemId = 457;
		Group = "Oakvael";
		Order = 9;
	}
}
