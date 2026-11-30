using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomHistoryGuests : PublishedBook
{
	public UnderkingdomHistoryGuests() : base("stormhalter.underkingdom-troll-kings-guests",
		new Page(
			new ParagraphPageElement("When the last brothers of Yasnac fled Kesmai, they came out in the Underkingdom with nothing but their spells and their grudge. A wiser king would have sent them back. The Troll King saw a band of wizards going cheap, and invited them in."),
			new ParagraphPageElement("For a small token he gave them halls of their own beyond his palace. Nobody remembers what the token was. The Troll King still calls it a bargain.")
		),
		new Page(
			new CompositePageElement(new BodyPageElement(133), new BodyPageElement(191)),
			new ParagraphPageElement("For a while everyone was happy. The brothers taught his orcs and hobgoblins to throw lightning, and to this day the caves below the kobold town crackle with it. They taught his trolls to curse, too, which the trolls had always wanted to do properly."),
			new ParagraphPageElement("But the brothers grew strong again, and guests who can throw lightning are rarely grateful for long. Soon they were raiding the Troll King's own halls.")
		),
		new Page(
			new ParagraphPageElement("So he sealed their halls off, all but a narrow dungeon he could hold, and set sentries to watch it. He meant to keep the brothers penned in, and perhaps borrow their magic when he needed it. Nobody borrows from the Yasnaki and gets it back."),
			new ParagraphPageElement("He has since learned that \"be our guest\" is a dangerous thing to say to a band of wizards. The Yasnaki are there still, and they have split in two, as my last book tells."),
			new ParagraphPageElement("Beyond the Troll King's palace, his sentries and the brotherhood's magic will both be glad to see you, and neither will be friendly.")
		))
	{
		Title = "The Troll King's Guests";
		Author = "Zod the Mighty";
		Description = "The second of Zod the Mighty's histories of the Underkingdom: how the Troll King took in the Yasnaki, and regretted it.";
		ItemId = 407;
		Quality = ItemQuality.Uncommon;
		Group = "Underkingdom";
		Order = 22;
	}
}
