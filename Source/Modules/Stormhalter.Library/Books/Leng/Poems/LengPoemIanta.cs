using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengPoemIanta : PublishedScroll
{
	public LengPoemIanta() : base("stormhalter.leng-waiting-by-the-waterfalls",
		new Page(
			new ParagraphPageElement("High up above the waterfalls,\nWhere tigers like to roam,\nI sit and wait for someone brave\nTo come and walk me home."),
			new CompositePageElement(new BodyPageElement(247)),
			new ParagraphPageElement("Don't go chasing waterfalls,\nMy mother used to say.\nJust ask me, and I'll follow you,\nOr trail along the way."),
			new ParagraphPageElement("There is a duck up here as well,\nAs mean as ducks can be.\nIt goes for shins, it goes for eyes,\nAnd jumpkicks, as you'll see."),
			new ParagraphPageElement("So walk me home. Mom waits in town,\nAnd I'll leave you a treat:\nA bottle white with lotus blooms.\nThen, Mom, what's there to eat?")
		))
	{
		Title = "Waiting by the Waterfalls";
		Author = "Princess Ianta of Leng";
		Description = "Princess Ianta, waiting at the top of the waterfalls, on how to bring her home, in verse.";
		ItemId = 465;
		Quality = ItemQuality.Uncommon;
		Group = "Leng";
		Order = 15;
	}
}
