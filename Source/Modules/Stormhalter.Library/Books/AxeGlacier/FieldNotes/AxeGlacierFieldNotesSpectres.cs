using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierFieldNotesSpectres : PublishedScroll
{
	public AxeGlacierFieldNotesSpectres() : base("stormhalter.axe-glacier-field-notes-spectres",
		new Page(
			new ParagraphPageElement("Ancient spectres haunt the crypt below the Dungeon of Doom, swinging spiked flails and calling down ice storms, which can't hurt them. Ice, ice, baby, and they bring their own."),
			new CompositePageElement(new BodyPageElement(62)),
			new ParagraphPageElement("Thrusting weapons pass straight through them unless the blade is silver, and poison does nothing. Swords, maces and arrows work fine. They move quickly, and like everything undead they leave no body, so whatever they carried falls to the floor."),
			new ParagraphPageElement("A thaumaturge's spell to turn the undead hurts them. Spread out, so that one ice storm doesn't catch you all.")
		))
	{
		Title = "Field Notes: Spectres";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on the ancient spectres of the crypt, who bring their own weather.";
		ItemId = 452;
		Group = "Axe Glacier";
		Order = 19;
	}
}
