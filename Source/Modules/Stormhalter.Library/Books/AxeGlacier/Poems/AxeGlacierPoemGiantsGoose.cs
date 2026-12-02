using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierPoemGiantsGoose : PublishedScroll
{
	public AxeGlacierPoemGiantsGoose() : base("stormhalter.axe-glacier-giants-goose",
		new Page(
			new ParagraphPageElement("I live inside a giant's hall\nBeside his mighty chair;\nI peck and kick and flap at all\nWho dare to visit there."),
			new CompositePageElement(new BodyPageElement(248)),
			new ParagraphPageElement("I peck you with my mighty beak,\nI kick you in the shin,\nI flap my wings across your cheek,\nAnd then you do me in."),
			new ParagraphPageElement("You come for him, you come for me,\nYou come for what we hold:\nHis ring, his hammer, then, with glee,\nMy little egg of gold."),
			new ParagraphPageElement("Then off you march, my egg in hand,\nSo smug, so pleased, so sunny,\nAnd singing as you cross the land,\n\"It's money, money, money.\"")
		))
	{
		Title = "The Giant's Goose";
		Author = "the giant's goose";
		Description = "The giant's goose explains what heroes really come for.";
		ItemId = 464;
		Quality = ItemQuality.Uncommon;
		Group = "Axe Glacier";
		Order = 20;
	}
}
