using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelAccountDragon : PublishedBook
{
	public OakvaelAccountDragon() : base("stormhalter.oakvael-dragon-of-the-pit",
		new Page(
			new CompositePageElement(new BodyPageElement(164)),
			new ParagraphPageElement("Every knight who quests far enough ends up before the Knight of the Pit, who has one request: \"Slay the Dragon of the pit, return my Halberd.\" The knights call the dragon Wendy. Wendy did not call me anything. She just flew at me."),
			new ParagraphPageElement("Only lawful knights may pass the gate into the pit, so we went down as a company of knights, past minotaurs I would rather not describe, to the dragon's hall.")
		),
		new Page(
			new ParagraphPageElement("She flies, she charges, and every so often she conjures a whirlwind, which bothers her not at all and us a great deal. Her claws, tail and wings each knock you down and leave you dazed. Fire, ice and stuns are wasted on her, and webs won't hold her."),
			new ParagraphPageElement("When she fell, my helmet was gone with the wind, but her hoard held the halberd and a pear-shaped diamond. Bring friends to pull you up, heal through the whirlwinds, and lay the halberd at the Knight of the Pit's feet.")
		))
	{
		Title = "The Dragon of the Pit";
		Author = "Dame Elowen Hart";
		Description = "A famed knight's account of the whirlwind dragon in the knights' pit, and the halberd she keeps.";
		ItemId = 413;
		Quality = ItemQuality.Rare;
		Group = "Oakvael";
		Order = 8;
	}
}
