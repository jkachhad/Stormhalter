using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomHistoryBrotherhoods : PublishedBook
{
	public UnderkingdomHistoryBrotherhoods() : base("stormhalter.underkingdom-two-brotherhoods",
		new Page(
			new ParagraphPageElement("In time the brothers grew strong again, and the oldest of them began to talk of Mu, and revenge, and dragons. Carfel, their master assassin, had been an apprentice on the day the dragon came. He said, loudly and often, that they had tried that once."),
			new ParagraphPageElement("Their leader, the Overlord, would not listen. So Carfel took the younger brothers, knights, ninjas, wizards and thaumaturges, and moved into an old barracks of the Troll King's. He keeps a giant spider in his own chambers and trusts nobody else.")
		),
		new Page(
			new CompositePageElement(new BodyPageElement(206), new BodyPageElement(90)),
			new ParagraphPageElement("The Overlord led the older order the other way. A body, he told them, only gets in the way of power, so let the bodies hit the floor. They did. Their sorcerers rose as banshees, liches and ghouls, their warriors as skeletons, and their Swordmaster still walks beside the river of blood they left behind.")
		),
		new Page(
			new ParagraphPageElement("Some of the High Council fumbled the words and woke as mummies, wrapped tight and witless. The Overlord set them to guard the crypt above his lair. The rest of the council he locked in cells along a dark corridor, in case they plotted against him, and he laid traps in the floor between."),
			new ParagraphPageElement("He still means to have his revenge on Mu. First he has to get out, and then he has to get past you."),
			new ParagraphPageElement("The two brotherhoods are the deadliest folk in the Underkingdom. Leave them for last, and bring friends.")
		))
	{
		Title = "The Two Brotherhoods";
		Author = "Zod the Mighty";
		Description = "The last of Zod the Mighty's histories of the Underkingdom: how the Yasnaki split, and what the older order became.";
		ItemId = 401;
		Quality = ItemQuality.Uncommon;
		Group = "Underkingdom";
		Order = 22;
	}
}
