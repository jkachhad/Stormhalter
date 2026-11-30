using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelPoemSentryDuty : PublishedScroll
{
	public OakvaelPoemSentryDuty() : base("stormhalter.oakvael-sentry-duty",
		new Page(
			new ParagraphPageElement("They posted me beside the woods\nTo keep the lawful out.\nI have a crossbow and a post,\nAnd very little doubt."),
			new CompositePageElement(new BodyPageElement(17)),
			new ParagraphPageElement("The lawful came in bands and crowds,\nWith swords and spells and bows,\nAnd how they got to town at all\nIs something no one knows."),
			new ParagraphPageElement("The other orcs just shook their heads.\n\"You had one job,\" they said.\nI said I'd hit a lot of them.\nThey said, \"But are they dead?\""),
			new ParagraphPageElement("So now I run when fights go wrong\nAnd scamper through the trees,\nAnd if you're lawful, passing by,\nDon't follow me. Oh, please.")
		))
	{
		Title = "Sentry Duty";
		Author = "an orc sentry";
		Description = "An orc sentry in the woods around Oakvael on why the lawful keep getting past.";
		ItemId = 462;
		Quality = ItemQuality.Uncommon;
		Group = "Oakvael";
		Order = 10;
	}
}
