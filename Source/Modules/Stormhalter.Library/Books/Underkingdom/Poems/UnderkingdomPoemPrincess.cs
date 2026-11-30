using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomPoemPrincess : PublishedScroll
{
	public UnderkingdomPoemPrincess() : base("stormhalter.underkingdom-princess-in-the-jail",
		new Page(
			new ParagraphPageElement("The Troll King locked me in a cell\nDown in his jail of stone;\nMy neighbors cast death spells for fun.\nAt least I'm not alone."),
			new CompositePageElement(new BodyPageElement(117)),
			new ParagraphPageElement("I want to break free, so I sing\nBehind this heavy door;\nGoogog sells keys that open it.\nWhat are you waiting for?"),
			new ParagraphPageElement("Then lead me home through all the dark,\nPast every troll and guard,\nAnd bring me to my father's side.\nI know the way is hard."),
			new ParagraphPageElement("At home, my father will announce\nThat you have rescued me,\nIn case you hadn't noticed. Kings\nAre like that, as you'll see.")
		))
	{
		Title = "The Princess in the Jail";
		Author = "the kobold princess";
		Description = "The kobold king's daughter, locked in the Troll King's jail, waits for a hero in verse.";
		ItemId = 466;
		Quality = ItemQuality.Uncommon;
		Group = "Underkingdom";
		Order = 25;
	}
}
