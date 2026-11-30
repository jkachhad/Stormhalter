using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierHistoryBrotherhood : PublishedBook
{
	public AxeGlacierHistoryBrotherhood() : base("stormhalter.axe-glacier-mountain-brotherhood",
		new Page(
			new ParagraphPageElement("Before the townsfolk came back, the mountain belonged to the Brotherhood of Yasnac, the same brothers who dug the dungeon beneath Kesmai. High up in the woods they built a temple and a little town of their own, far from anyone who might ask questions."),
			new ParagraphPageElement("A band of fighters hid in the caves below to strike at them. It went well until the brotherhood found the hiding place and, with powerful magic, turned every fighter into an orc, a hobgoblin or an ogre. Their descendants still live in the Ogre Caves, and still don't like visitors.")
		),
		new Page(
			new CompositePageElement(new BodyPageElement(11)),
			new ParagraphPageElement("The thieves who built Lockpick Town ignored the brotherhood, and the brotherhood ignored the thieves, which is the kindest thing anyone ever said about either of them."),
			new ParagraphPageElement("Then thaumaturges came from Mu and wiped the brotherhood out. The last brothers fled through the portal in their temple and broke it behind them. A few of their people hid deep in the woods, and their heirs still hold the old town, now called Chaos Town. A water elemental lives there too, so I don't recommend drinking from the fountain.")
		),
		new Page(
			new ParagraphPageElement("With the brothers gone, the law came back and tried to tame every town on the mountain. Lockpick Town disagreed. Legend says the last sheriff there was tied to a tree and burned. The thieves drove the law out of town, and it never came back."),
			new ParagraphPageElement("Chaos Town's people still fight for the old order, wizards and thaumaturges among them, so go up there ready for fireballs, ice storms, stuns and death spells. My last book is about the smiths, and the dragon.")
		))
	{
		Title = "The Brotherhood on the Mountain";
		Author = "Zod the Mighty";
		Description = "The second of Zod the Mighty's histories of Axe Glacier: the dark brotherhood's town in the woods, and the caves it cursed.";
		ItemId = 416;
		Quality = ItemQuality.Uncommon;
		Group = "Axe Glacier";
		Order = 17;
	}
}
