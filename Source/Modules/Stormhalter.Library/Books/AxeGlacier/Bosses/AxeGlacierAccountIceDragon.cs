using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierAccountIceDragon : PublishedBook
{
	public AxeGlacierAccountIceDragon() : base("stormhalter.axe-glacier-only-axe-that-bites",
		new Page(
			new CompositePageElement(new BodyPageElement(120)),
			new ParagraphPageElement("Above the drake's lair lives the ice dragon, and almost nothing hurts her. My enchanted sword, our wizard's fireball and our thaumaturge's death spell all ran off her like rain off a roof. She looked at us as if to say, can't touch this. She was right."),
			new ParagraphPageElement("Two things bite her: the silver greataxe the smith in town forges, and a wizard's ice spear. We went home and came back with an axe for everyone who could swing one, and a wizard who had practiced.")
		),
		new Page(
			new ParagraphPageElement("She flies, and she leaps on you from across her lair. Her claws, her wings and her tail, which likes to smash you against the ice, knock you down and leave you dazed. Now and then her massive jaws close on somebody, and everyone hears about it. Her breath of ice is worse."),
			new ParagraphPageElement("Poison, webs and spells to blind, frighten or stun her are wasted. Keep the axes swinging and the healers close. When she fell she left a dragon skull, and a tailor made her milky white scales into a vest I will never take off.")
		))
	{
		Title = "The Only Axe That Bites";
		Author = "Hilde Ironwood";
		Description = "A famed fighter's account of the ice dragon above the drake's lair, and the one axe that hurts her.";
		ItemId = 437;
		Quality = ItemQuality.Rare;
		Group = "Axe Glacier";
		Order = 18;
	}
}
