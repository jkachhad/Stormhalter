using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelPoemFreeFalling : PublishedScroll
{
	public OakvaelPoemFreeFalling() : base("stormhalter.oakvael-free-falling",
		new Page(
			new ParagraphPageElement("I live up in the oaken town,\nWhere walkways sway and creak,\nAnd every time I miss my step\nI land beside a beak."),
			new CompositePageElement(new BodyPageElement(25)),
			new ParagraphPageElement("We founded the AirWalkers then,\nTo stroll upon the air,\nBut Oakvael's only pair of those\nIs on a lich down there."),
			new ParagraphPageElement("So off I step, and down I go,\nPast branches, birds and bees.\nI'm free, I'm free, free falling now,\nAnd bouncing off the trees."),
			new ParagraphPageElement("I land among the wolves and boars,\nWho gather round to eat,\nSo climb the rope back up to town,\nAnd always watch your feet.")
		))
	{
		Title = "Free Falling";
		Author = "a member of the AirWalkers Society";
		Description = "An AirWalker's poem about living high in Oakvael's oak, and leaving it in a hurry.";
		ItemId = 462;
		Quality = ItemQuality.Uncommon;
		Group = "Oakvael";
		Order = 10;
	}
}
