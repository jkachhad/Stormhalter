using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierFieldNotesWolves : PublishedScroll
{
	public AxeGlacierFieldNotesWolves() : base("stormhalter.axe-glacier-field-notes-wolves",
		new Page(
			new ParagraphPageElement("Who let the dogs out? Nobody. Axe Glacier's wolves were never in. Packs roam the caves near town, both glaciers, Lightning Mesa, the Ogre Caves, the yeti's doorstep and Chaos Town."),
			new CompositePageElement(new BodyPageElement(24)),
			new ParagraphPageElement("They rake, bite and lunge. Oddly, a few low on the mountain carry iron ore. On the upper glacier runs a pack only silver can hurt, led by a king who shrugs off almost every spell and always carries an obsidian egg."),
			new ParagraphPageElement("In the crypt below the Dungeon of Doom, decaying worgs stand up when they see you, hackles raised, as if offended by your existence. A tailor can make wolf fur into a jacket.")
		))
	{
		Title = "Field Notes: Wolves";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on the wolves of Axe Glacier, from the packs near town to the king on the ice.";
		ItemId = 475;
		Group = "Axe Glacier";
		Order = 19;
	}
}
