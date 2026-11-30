using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomAccountSwordmaster : PublishedBook
{
	public UnderkingdomAccountSwordmaster() : base("stormhalter.underkingdom-swordmasters-lesson",
		new Page(
			new CompositePageElement(new BodyPageElement(163), new TerrainPageElement(374)),
			new ParagraphPageElement("Before the older Yasnaki gave up their bodies, the Swordmaster was the finest blade in the brotherhood. He is a skeleton now, and he walks the banks of the river of blood in the halls of the undead, looking for someone to teach."),
			new ParagraphPageElement("He comes back with a shudder of the earth and a ring of flames, charges, and lunges with a black rapier so thin you can barely see it. Each time it pierces you, you feel the years go by. I went down a young knight and came back with grey in my beard.")
		),
		new Page(
			new ParagraphPageElement("Ordinary steel passes through him, and so do poison, webs and most spells. Weapons that glow blue bite him, and so do a wizard's ice spear and a thaumaturge's death. He wears drake scale armor, which doesn't make things easier."),
			new ParagraphPageElement("There can be only one, his rapier seemed to say, and for a long time it was him. In the end there were more of us. Mind the river while you fight: Orugugra lives in it, all tentacles and poisoned fangs."),
			new ParagraphPageElement("Bring blue-glowing weapons, a wizard with ice spear, and youth potions for afterwards.")
		))
	{
		Title = "The Swordmaster's Lesson";
		Author = "Sir Lucan Arlow";
		Description = "A famed knight's account of the Swordmaster, who walks beside the river of blood.";
		ItemId = 420;
		Quality = ItemQuality.Rare;
		Group = "Underkingdom";
		Order = 23;
	}
}
