using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelAccountSerpent : PublishedBook
{
	public OakvaelAccountSerpent() : base("stormhalter.oakvael-serpent-of-the-sea",
		new Page(
			new CompositePageElement(new BodyPageElement(103)),
			new ParagraphPageElement("Everyone warned me that the serpent of the Serpent's Sea was too big to fight. Nobody warned me that the floor would help it. Around its lair the stones shuffle visitors from place to place without warning, and I spent my first visit being moved about the room while the serpent watched, like a cat watching a very slow mouse."),
			new ParagraphPageElement("It swims, breathes water and sees in the dark, so don't hope to lose it in the lake. Just keep swimming, it seemed to say, and it did.")
		),
		new Page(
			new ParagraphPageElement("Its fangs bite hard, and some bites poison you and leave you reeling for a long while. Its tail knocks the sense out of you too. Swords, maces, arrows, poison and most spells slid off its slimy scales; only weapons that glow blue bit properly."),
			new ParagraphPageElement("When it starts losing, it swims away, so finish the job quickly. It left a heap of gold behind, and sometimes it carries a potion that makes you hardier for good. Bring weapons that glow blue, mugwort for the poison, and friends to cover you while you reel.")
		))
	{
		Title = "The Serpent of the Sea";
		Author = "Corra Reedwater";
		Description = "A famed adventurer's account of the serpent in the Serpent's Sea, and the floor that helps it.";
		ItemId = 409;
		Quality = ItemQuality.Rare;
		Group = "Oakvael";
		Order = 8;
	}
}
