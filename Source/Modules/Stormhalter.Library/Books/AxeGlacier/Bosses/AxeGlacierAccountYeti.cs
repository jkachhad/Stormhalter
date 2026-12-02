using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierAccountYeti : PublishedBook
{
	public AxeGlacierAccountYeti() : base("stormhalter.axe-glacier-yetis-dagger",
		new Page(
			new CompositePageElement(new BodyPageElement(67)),
			new ParagraphPageElement("Sooner or later every knight is told to slay the yeti atop Axe Glacier and bring back his dagger. Nobody mentions that you must climb past the drake and the ice dragon first. His lair is the highest place on the mountain, and lizards, wolves, a very large bear and a few goblins share it with him."),
			new ParagraphPageElement("I asked the goblins why the yeti hadn't eaten them. They said he was working on it.")
		),
		new Page(
			new ParagraphPageElement("He punches, he stomps, and he leaps at you from a distance, and every blow can knock you down and leave you dazed. One of his blows is announced as \"The giant slams you across the room.\" He is not a giant. I did not argue. He calls down ice storms, too."),
			new ParagraphPageElement("Only weapons with a blue glow hurt him, and of spells only ice spear and death. Spells to blind, frighten or stun him are wasted. They say the truth is out there. It is up here, it has fur, and it always carries the dagger. A tailor can make his fur into a white coat.")
		))
	{
		Title = "The Yeti's Dagger";
		Author = "Dame Isolde Varn";
		Description = "A famed knight's account of the yeti at the very top of Axe Glacier, and the dagger every knight is sent for.";
		ItemId = 412;
		Quality = ItemQuality.Rare;
		Group = "Axe Glacier";
		Order = 18;
	}
}
