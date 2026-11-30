using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengHistoryAutocrat : PublishedBook
{
	public LengHistoryAutocrat() : base("stormhalter.leng-vlad-the-autocrat",
		new Page(
			new ParagraphPageElement("As anarchy took hold, an autocrat named Vlad stepped forward and seized the reins of Leng. He had once been an initiate of the brotherhood, dismissed for his failures as a sorcerer, which in that company took some doing."),
			new ParagraphPageElement("But he remembered a little of the lore. He shared it with an inner circle of his own, in the hope that one day he would raise the brotherhood again, with himself at its head.")
		),
		new Page(
			new CompositePageElement(new BodyPageElement(80)),
			new ParagraphPageElement("Then one night Vlad vanished and was never seen again. Vlad has left the building, the people said, much relieved. They were wrong about the building. It is said he only moved upstairs, to the top of the dark tower in the old city above town, and rules his council from there still."),
			new ParagraphPageElement("I have stood at the foot of that tower. I did not go up.")
		),
		new Page(
			new ParagraphPageElement("Leng still remembers the brothers. Thaumaturges were never trusted here, so their temple hides beneath the sand, far from town. Thieves are not much loved either, and keep their trainer up on the cliffs. The Queen of Leng rules in name only, and waits in town for word of her daughter, Princess Ianta."),
			new ParagraphPageElement("Leng is a land you climb: up from the sand to the old city, the cliffs and the waterfalls, and higher still to the dragon and the drake. Climb carefully, bring friends, and if you find the princess, walk her home.")
		))
	{
		Title = "The Autocrat of Leng";
		Author = "Zod the Mighty";
		Description = "The last of Zod the Mighty's histories of Leng: the autocrat who seized the reins, and the land he left behind.";
		ItemId = 404;
		Quality = ItemQuality.Uncommon;
		Group = "Leng";
		Order = 12;
	}
}
