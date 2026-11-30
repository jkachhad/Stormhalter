using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierPoemStatuesWatch : PublishedScroll
{
	public AxeGlacierPoemStatuesWatch() : base("stormhalter.axe-glacier-statues-watch",
		new Page(
			new ParagraphPageElement("I stand in town and never move,\nI never eat or sleep;\nI simply watch the folk who pass,\nAnd watch the peace I keep."),
			new CompositePageElement(new BodyPageElement(99)),
			new ParagraphPageElement("The town has got no sheriff here,\nIt doesn't need one, see:\nThe honest folk who wander by\nAre safe enough with me."),
			new ParagraphPageElement("But if you've chosen chaos, friend,\nI'll know it in a breath,\nAnd though I cannot take a step,\nI'll cast a spell of death."),
			new ParagraphPageElement("So walk with care around the square\nAnd keep your manners true,\nFor every single step you take,\nI will be watching you.")
		))
	{
		Title = "The Statue's Watch";
		Author = "a statue in Axe Glacier town";
		Description = "One of the statues that keep the peace in Axe Glacier town explains how it works.";
		ItemId = 464;
		Quality = ItemQuality.Uncommon;
		Group = "Axe Glacier";
		Order = 20;
	}
}
