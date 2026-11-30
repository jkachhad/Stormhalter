using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelFieldNotesBears : PublishedScroll
{
	public OakvaelFieldNotesBears() : base("stormhalter.oakvael-field-notes-bears",
		new Page(
			new ParagraphPageElement("Bears wander the forest floor around Oakvael, from the smaller ones who think they are big to the one who really is. They swim, breathe water and see in the dark, so there is nowhere comfortable to hide from one."),
			new CompositePageElement(new BodyPageElement(55)),
			new ParagraphPageElement("A bear slashes with its claws, mauls you, and now and then crushes you in a hug you will not enjoy. Those are the bear necessities, and a bear needs nothing more."),
			new ParagraphPageElement("In the grove far below, bears count as terrified wildlife, and they charge. A tailor can turn a bear from the forest into a coat made from the hide of a single huge bear. It is quite ordinary, but there is a lot of it.")
		))
	{
		Title = "Field Notes: Bears";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on bears, and their hugs.";
		ItemId = 473;
		Group = "Oakvael";
		Order = 9;
	}
}
