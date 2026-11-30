using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierAccountGiant : PublishedBook
{
	public AxeGlacierAccountGiant() : base("stormhalter.axe-glacier-giant-and-the-goose",
		new Page(
			new CompositePageElement(new BodyPageElement(82), new BodyPageElement(248)),
			new ParagraphPageElement("The giant's castle stands on the glacier, and it is fussy about guests: parts of it let you through only while you hold a battle axe. My silver greataxe didn't count, so I took a plain one from a goblin who had stopped needing it."),
			new ParagraphPageElement("Upstairs the giant holds court with a goose. He didn't say fee-fi-fo-fum. He didn't say anything. He just stood up, and the goose came at us first. It pecks with a mighty beak, kicks your shins and flaps its wings in your face.")
		),
		new Page(
			new ParagraphPageElement("The giant smashes you with his fists, stomps on you and slams you across the room, and that last one always knocks you down. Any of them can leave you dazed, and he leaps at you from a distance, too. Only weapons with a blue glow hurt him, and of spells only ice spear and death."),
			new ParagraphPageElement("When he fell, he had a moonstone ring and a throwing hammer with a soft blue glow. Keep the ring: hold it at the smiths' doors at night and they open. Kill the goose too. It leaves a golden egg.")
		))
	{
		Title = "The Giant and the Goose";
		Author = "Tobin Fairweather";
		Description = "A famed adventurer's account of the giant in his castle on the glacier, and the goose who keeps him company.";
		ItemId = 419;
		Quality = ItemQuality.Rare;
		Group = "Axe Glacier";
		Order = 18;
	}
}
