using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelHistoryBrotherhoodBelow : PublishedBook
{
	public OakvaelHistoryBrotherhoodBelow() : base("stormhalter.oakvael-left-below",
		new Page(
			new ParagraphPageElement("The Brotherhood of Yasnac did its real work under Oakvael, not on it. Just below the forest floor its initiates trained in tunnels that spiders, vipers, rats and scorpions now call Spider City. A few kobolds, orcs and trolls still wander there, looking for the class."),
			new CompositePageElement(new BodyPageElement(23), new BodyPageElement(91)),
			new ParagraphPageElement("Below that, in wet caverns full of foul pools, the brothers kept their soldiers: hobgoblins, orcs and trolls, a few of them taught a little magic. To keep the soldiers in line, they sent spectres up from the deep halls to watch them. The spectres liked the job and never left.")
		),
		new Page(
			new ParagraphPageElement("Deeper still lies an underground lake, and in it lives a serpent that ate everything else in the lake. When the brothers dug their homes around its shore, the serpent and a sea nymph who shared the water drove them out. The floor around the serpent's lair still shuffles visitors about without asking."),
			new CompositePageElement(new BodyPageElement(103), new BodyPageElement(216)),
			new ParagraphPageElement("So the brothers built their temple further down, where trolls keep it now. We need to go deeper, they said, and they did, which was the Brotherhood's answer to most things.")
		),
		new Page(
			new ParagraphPageElement("Deepest of all, they raised an altar for summoning and filled the halls around it with liches, wraiths, wights, spectres, ghouls, banshees and stalkers. Those halls are the Temple of the Undead now."),
			new ParagraphPageElement("Their last and greatest summoning called up two liches at once. The summoners did not survive the introductions. The pair chose a quiet corner of the temple, and they keep it still. That was the end of the Brotherhood in Oakvael, but not of its work."),
			new ParagraphPageElement("Each hall below Oakvael is harder than the one above it. Go down slowly, and go down with friends.")
		))
	{
		Title = "What the Brotherhood Left Below";
		Author = "Zod the Mighty";
		Description = "The second of Zod the Mighty's histories of Oakvael: the halls the Brotherhood dug beneath the forest, and who lives in them now.";
		ItemId = 418;
		Quality = ItemQuality.Uncommon;
		Group = "Oakvael";
		Order = 7;
	}
}
