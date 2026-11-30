using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelAccountNaiad : PublishedBook
{
	public OakvaelAccountNaiad() : base("stormhalter.oakvael-naiad-of-the-grove",
		new Page(
			new CompositePageElement(new BodyPageElement(216)),
			new ParagraphPageElement("The Naiad keeps a pool at the edge of the last grove, and she greets every visitor the same way: \"The last grove must be defended at any cost!\" I said I had only come to look. She shot me with a crossbow."),
			new ParagraphPageElement("She never leaves the water. She swims, breathes it and wears dragon-scale armor, and she seems to think life is better under the sea, or at least in the middle of a pool. She shoots from there and expects you to come to her.")
		),
		new Page(
			new ParagraphPageElement("Now and then she starts a spell, thinks better of it, and shouts, \"I would sacrifice ANYTHING to protect the grove!\" Then you are standing on the little island in the middle of her pool, next to an altar, which is not where anyone wants to hear the word sacrifice."),
			new ParagraphPageElement("Her magic turns aside most spells, but lightning bolts, ice storms, ice spears and death spells all get through, and good steel works, slowly. When she fell she whispered, \"Please, protect the grove now...\" and left no body, only a hickory wand and her treasure. Bring wizards, and a healer for whoever lands on the island.")
		))
	{
		Title = "The Naiad of the Last Grove";
		Author = "Bryn Larkspur";
		Description = "A famed adventurer's account of the Naiad, who guards the last grove from her pool.";
		ItemId = 406;
		Quality = ItemQuality.Rare;
		Group = "Oakvael";
		Order = 8;
	}
}
