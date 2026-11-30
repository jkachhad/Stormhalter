using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierHistoryFrozenRiver : PublishedBook
{
	public AxeGlacierHistoryFrozenRiver() : base("stormhalter.axe-glacier-frozen-river",
		new Page(
			new ParagraphPageElement("I am Zod, called the Mighty. My sister wrote that Axe Glacier was cold and that I shouldn't trust the geese, so I came through the portal ringed in grey to see for myself. She was right about both. A land named after my favorite tool seemed a fine place to write another history."),
			new ParagraphPageElement("Long ago a great river ran down this mountain. Then some power, angry with the land for reasons nobody wrote down, froze it in an instant. The waterfalls stopped in mid-fall with the fish still in them, and the river became the glacier you climb today.")
		),
		new Page(
			new CompositePageElement(new BodyPageElement(82)),
			new ParagraphPageElement("A town grew at the foot of the frozen falls, and its people learned to walk on ice, mostly by falling on it. Here you climb up for treasure instead of down, by rope and stair, and the higher you go the worse it gets. At the very top lives the yeti, and he does not like visitors."),
			new ParagraphPageElement("On the lower glacier stands a castle with flying buttresses, built, the story goes, by the demon lord Asmodeus. When he was banished from the realm, Poraph, Father of Giants, moved in, and his descendants hold it still.")
		),
		new Page(
			new ParagraphPageElement("The town keeps no sheriff. Statues keep the peace instead, and they are not the forgiving kind. Thieves went higher up the mountain, built a town of their own and called it Lockpick, which tells you most of what you need to know about it."),
			new ParagraphPageElement("Before you climb, keep a hand free: nobody climbs a rope with both hands full. On the ice, the stronger your will, the less you slip. My next book tells who lived up here before the town, and why they left.")
		))
	{
		Title = "The Frozen River";
		Author = "Zod the Mighty";
		Description = "The first of Zod the Mighty's histories of Axe Glacier: the river that froze, and the castle on the ice.";
		ItemId = 408;
		Quality = ItemQuality.Uncommon;
		Group = "Axe Glacier";
		Order = 17;
	}
}
