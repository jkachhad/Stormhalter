using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengAccountShidosha : PublishedBook
{
	public LengAccountShidosha() : base("stormhalter.leng-unseen-master",
		new Page(
			new CompositePageElement(new BodyPageElement(245)),
			new ParagraphPageElement("Shidosha was once a mighty ninja. Now he trains new ones in a hidden dojo below the old stables west of Leng town. His students only show themselves when they are close enough to hit you. Shidosha does not show himself at all."),
			new ParagraphPageElement("I knew where he was only by his fists: a flurry of them, a fist to the chest, then a kick that put me on the floor. Every blow can knock you down, leave you dazed, or both.")
		),
		new Page(
			new ParagraphPageElement("He blocks with his palms, his forearms and inhuman reflexes, and he jumpkicks. He sees in the dark, swims and breathes water, so the pools of his dojo are no refuge. Be water, my friend, the old masters say; Shidosha took it literally. Bring friends to pull you up, and never stand alone."),
			new ParagraphPageElement("When he fell he left a kimono of green silk, a fan with black steel blades, and a tiny gold buddha meant only for the one who struck the last blow. The old master in the garden above town will want to see it.")
		))
	{
		Title = "The Unseen Master";
		Author = "Bastian Holt";
		Description = "A famed adventurer's account of Shidosha, the ninja master in his dojo below the old stables.";
		ItemId = 414;
		Quality = ItemQuality.Rare;
		Group = "Leng";
		Order = 13;
	}
}
