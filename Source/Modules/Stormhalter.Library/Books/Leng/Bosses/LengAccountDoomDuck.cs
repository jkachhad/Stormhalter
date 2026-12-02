using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengAccountDoomDuck : PublishedBook
{
	public LengAccountDoomDuck() : base("stormhalter.leng-doom-duck",
		new Page(
			new CompositePageElement(new BodyPageElement(22)),
			new ParagraphPageElement("At the top of the waterfalls, where Princess Ianta waits for someone to take her home, a tiger prowls. I was ready for the tiger. I was not ready for the duck."),
			new ParagraphPageElement("It was not a rubber duckie, and it was certainly not the one. Adventurers call it the doom duck. I laughed the first time I heard the name. I have not laughed since.")
		),
		new Page(
			new ParagraphPageElement("Its wings buffet you off your feet every time they land. It goes for your shins, which leaves you dazed, and it pecks at your eyes. It swims, and it jumpkicks, which no duck has any business knowing how to do. Steel and spells both work on it, so use everything."),
			new ParagraphPageElement("It guards nothing but gems, gold and its pride, yet it stands between the princess and home. Bring friends to pull you up, and when it falls, walk her past the spot where it lies. Quack.")
		))
	{
		Title = "The Doom Duck";
		Author = "Odo Thistlewood";
		Description = "A famed adventurer's account of the duck at the top of the waterfalls, and why nobody laughs at it twice.";
		ItemId = 431;
		Quality = ItemQuality.Rare;
		Group = "Leng";
		Order = 13;
	}
}
