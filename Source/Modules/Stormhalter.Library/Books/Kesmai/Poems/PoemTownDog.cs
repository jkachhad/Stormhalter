using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class PoemTownDog : PublishedScroll
{
	public PoemTownDog() : base("stormhalter.town-dog",
		new Page(
			new ParagraphPageElement("There's a dog who lives in Kesmai town.\nHe wags his tail at me,\nHe barks a little, softly,\nAnd yawns, and lets me be."),
			new CompositePageElement(new BodyPageElement(21)),
			new ParagraphPageElement("But once he lay down at my feet\nAnd played a corpse for me,\nThen died, and rose a little ghost,\nAs pale as pale can be."),
			new ParagraphPageElement("The ghost looked very puzzled,\nAnd I was puzzled too.\nThen he barked, and he was solid,\nNot dead yet, good as new."),
			new ParagraphPageElement("Now when he looks me over,\nI know his thoughts are deep:\nHe wonders why I should exist,\nThen yawns. I've lost some sleep.")
		))
	{
		Title = "The Town Dog";
		Author = "a newcomer to Kesmai";
		Description = "A newcomer's poem about the town dog, who is not as dead as he looks.";
		ItemId = 467;
		Quality = ItemQuality.Uncommon;
		Group = "Kesmai";
		Order = 5;
	}
}
