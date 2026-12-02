using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomPoemMummy : PublishedScroll
{
	public UnderkingdomPoemMummy() : base("stormhalter.underkingdom-one-word-wrong",
		new Page(
			new ParagraphPageElement("We gave our bodies up for might\nAt the Overlord's command;\nI fumbled one small word, and woke\nWrapped tight from foot to hand."),
			new CompositePageElement(new BodyPageElement(146)),
			new ParagraphPageElement("Now in a crypt I guard his stairs\nWith others wrapped like me.\nWe strangle all who wander close;\nIt passes time, you see."),
			new ParagraphPageElement("A scratch from me will age you, friend,\nAnd steel just passes through,\nUnless your blade is glowing blue.\nAn ice spear hurts me too."),
			new ParagraphPageElement("And when it's quiet, round and round\nWe shuffle through the crypt.\nWe walk this way, we talk this way.\nIt wasn't in the script.")
		))
	{
		Title = "One Word Wrong";
		Author = "a mummy of the High Council";
		Description = "A member of the Yasnaki's High Council who fumbled one word of a spell, in verse.";
		ItemId = 466;
		Quality = ItemQuality.Uncommon;
		Group = "Underkingdom";
		Order = 25;
	}
}
