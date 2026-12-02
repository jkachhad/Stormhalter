using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class PoemKoboldsWelcome : PublishedScroll
{
	public PoemKoboldsWelcome() : base("stormhalter.kobolds-welcome",
		new Page(
			new ParagraphPageElement("Come down, come down, you heroes bold!\nWe kobolds meet you first.\nOur armor's far too big for us,\nBut we are not the worst."),
			new CompositePageElement(new BodyPageElement(20)),
			new ParagraphPageElement("The orcs will shout and shoot at you,\nThe troll will shake the floor,\nAnd skeletons laugh at rapiers.\nWe've seen it all before."),
			new ParagraphPageElement("Go deeper, and the ghouls creep close,\nThe salamanders burn,\nAnd a dragon keeps the swords of those\nWho never did return."),
			new ParagraphPageElement("And deepest, past a spider's gold,\nA demon guards a gate.\nIt's a stairway, but not to heaven,\nSo bring your friends. We'll wait.")
		))
	{
		Title = "A Kobold's Welcome";
		Author = "a kobold who reads";
		Description = "A kobold from the old library, who reads the books instead of chewing them, welcomes heroes below.";
		ItemId = 467;
		Quality = ItemQuality.Uncommon;
		Group = "Kesmai";
		Order = 5;
	}
}
