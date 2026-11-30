using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelHistoryPitAndGrove : PublishedBook
{
	public OakvaelHistoryPitAndGrove() : base("stormhalter.oakvael-the-pit-and-the-grove",
		new Page(
			new ParagraphPageElement("Long after the Brotherhood fell, an old knight dug a pit beneath the Temple of the Undead to test the courage of knights. The chaotic creatures she hired to fill it soon forgot who was paying them, and they invited a dragon that conjures whirlwinds to move in."),
			new CompositePageElement(new BodyPageElement(164)),
			new ParagraphPageElement("The dragon has the old knight's halberd still. Only lawful knights may pass the gate into the pit, and the Knight of the Pit waits down there for one of them to bring her halberd home.")
		),
		new Page(
			new ParagraphPageElement("Below the Serpent's Sea lies the last grove. Its keepers believe every tree and beast in it may be the last of its kind, and they defend it against everyone, including the people trying to save it. They are not good at telling the difference."),
			new CompositePageElement(new BodyPageElement(15), new BodyPageElement(3)),
			new ParagraphPageElement("Something rots at its heart. Necrotrophs creep through the deep grove, the dryads there have turned tainted, and the Corrupter of the Grove grows fat on all of it. Every season the rot reaches a little further.")
		),
		new Page(
			new ParagraphPageElement("Somewhere in the grove lies the Wounded Grove Heart, and palliative elementals wait in the grove for someone to lead them to it. I led one there. It dissolved into a puff of healing energy and flowed into the heart, which is more thanks than I usually get."),
			new CompositePageElement(new BodyPageElement(224), new BodyPageElement(233)),
			new ParagraphPageElement("Heal the heart enough, it is said, and the grove gives something back."),
			new ParagraphPageElement("Knights have a pit to conquer, and everyone has a grove to save. Mind the wildlife there: its keepers are watching.")
		))
	{
		Title = "The Pit and the Last Grove";
		Author = "Zod the Mighty";
		Description = "The last of Zod the Mighty's histories of Oakvael: the knights' pit below the dead, and the grove that is rotting from the heart.";
		ItemId = 403;
		Quality = ItemQuality.Uncommon;
		Group = "Oakvael";
		Order = 7;
	}
}
