using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierFieldNotesLizards : PublishedScroll
{
	public AxeGlacierFieldNotesLizards() : base("stormhalter.axe-glacier-field-notes-lizards",
		new Page(
			new ParagraphPageElement("Kesmai's salamander is a lizard that plays with fire. Its cousin here went the other way: it calls down ice storms and lounges in them, since cold can't hurt it. Lizards. Why did it have to be lizards?"),
			new CompositePageElement(new BodyPageElement(56)),
			new ParagraphPageElement("They roam the ice of both glaciers, the frozen river in the Ogre Caves and the yeti's doorstep. They are quick, claw you, lash you with their tails and cast ice storms often."),
			new ParagraphPageElement("Fight them off the ice if you can: you slip, they don't. A tailor can make their scales into a vest that takes a little off every kind of blow, and off the cold.")
		))
	{
		Title = "Field Notes: Lizards";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on the glacier's lizards, who call down ice storms and enjoy them.";
		ItemId = 474;
		Group = "Axe Glacier";
		Order = 19;
	}
}
