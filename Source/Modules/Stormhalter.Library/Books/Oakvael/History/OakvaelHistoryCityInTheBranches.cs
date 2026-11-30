using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelHistoryCityInTheBranches : PublishedBook
{
	public OakvaelHistoryCityInTheBranches() : base("stormhalter.oakvael-city-in-the-branches",
		new Page(
			new ParagraphPageElement("My little sister AseLaind wrote to me from a land of oaks so tall that the clouds go around them. I followed her through the portal beneath Kesmai, past a dragon I would rather not discuss, and found Oakvael."),
			new CompositePageElement(new TerrainPageElement(99), new TerrainPageElement(266), new TerrainPageElement(98)),
			new ParagraphPageElement("Long ago the Brotherhood of Yasnac turned its foul creations loose here, and they overran the land. The people of Oakvael did not stay to argue. They climbed, built a town high in the branches of the greatest oaks, and decided that the floor was lava.")
		),
		new Page(
			new ParagraphPageElement("Living in a tree has one drawback, and it is a long way down. After enough townsfolk met the ground suddenly, they made boots for walking on air and founded the AirWalkers Society. Its members still welcome newcomers, and still fall out of the oak now and then."),
			new CompositePageElement(new BodyPageElement(25), new BodyPageElement(55), new BodyPageElement(39)),
			new ParagraphPageElement("The town drew many of the finest trainers in the lands, and most of them stayed. Below, the forest slowly went wild again. Griffins, bears and boars took it back from the Brotherhood's beasts, though orcs still prowl the woods, and the portal's guards keep the wildlife off newcomers.")
		),
		new Page(
			new CompositePageElement(new BodyPageElement(30)),
			new ParagraphPageElement("One of the Brotherhood's creatures never left the forest floor: Doom.Orc, an archer of great renown. He keeps a hidden lair with a garrison of orc archers and a Presence that stuns visitors, and worse. He hates magic so much that no wizard or thaumaturge may enter, and his door opens only at night."),
			new ParagraphPageElement("I knocked at noon, as any honest fighter would. Nothing happened. I am told this is a common mistake."),
			new ParagraphPageElement("The town in the branches is safe, and full of trainers. The forest floor belongs to the wildlife, and Doom.Orc's lair opens only at night, and never to wizards or thaumaturges.")
		))
	{
		Title = "The City in the Branches";
		Author = "Zod the Mighty";
		Description = "The first of Zod the Mighty's histories of Oakvael: how its people fled the Brotherhood's beasts into the trees.";
		ItemId = 427;
		Quality = ItemQuality.Uncommon;
		Group = "Oakvael";
		Order = 7;
	}
}
