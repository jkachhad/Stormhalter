using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierPoemFindersKeepers : PublishedScroll
{
	public AxeGlacierPoemFindersKeepers() : base("stormhalter.axe-glacier-finders-keepers",
		new Page(
			new ParagraphPageElement("My father works the forge all day\nHigh up upon the ice,\nAnd makes an axe that flies back home\nFor one quite special price."),
			new CompositePageElement(new ItemPageElement(123)),
			new ParagraphPageElement("He wants an egg as black as night;\nThe wolf king carries one,\nAnd heroes chase him through the snow\nUntil the job is done."),
			new ParagraphPageElement("Now I am fond of shiny things,\nOf gems and eggs and gold,\nAnd if you set one down near me,\nIt's mine to have and hold."),
			new ParagraphPageElement("So keep your treasures in your pack\nWhen you come up to call,\nFor diamonds are a girl's best friend,\nBut eggs are best of all.")
		))
	{
		Title = "Finders Keepers";
		Author = "the upper glacier smith's daughter";
		Description = "The daughter of the smith on the upper glacier, not the one in town, on her father's price and her own.";
		ItemId = 464;
		Quality = ItemQuality.Uncommon;
		Group = "Axe Glacier";
		Order = 20;
	}
}
