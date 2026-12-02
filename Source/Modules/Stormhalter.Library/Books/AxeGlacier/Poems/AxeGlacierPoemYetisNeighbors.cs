using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierPoemYetisNeighbors : PublishedScroll
{
	public AxeGlacierPoemYetisNeighbors() : base("stormhalter.axe-glacier-yetis-neighbors",
		new Page(
			new ParagraphPageElement("Up past the dragon and the drake,\nWhere winter never ends,\nWe goblins and a yeti make\nA home. We're not quite friends."),
			new CompositePageElement(new BodyPageElement(31)),
			new ParagraphPageElement("He punches, and he stomps the floor,\nHe calls the ice storms down.\nHe hasn't eaten us before,\nBut always wears a frown."),
			new ParagraphPageElement("Then knights come up to take his knife\nWith weapons glowing blue,\nAnd somehow, in the heat of strife,\nThey hit the goblins too."),
			new ParagraphPageElement("So every day I count my toes\nAnd thank the stars I thrive;\nEach night I hum the tune that goes\n\"Ah, ha, stayin' alive.\"")
		))
	{
		Title = "The Yeti's Neighbors";
		Author = "a goblin in the yeti's lair";
		Description = "A goblin who shares the yeti's lair explains how it has lasted this long.";
		ItemId = 464;
		Quality = ItemQuality.Uncommon;
		Group = "Axe Glacier";
		Order = 20;
	}
}
