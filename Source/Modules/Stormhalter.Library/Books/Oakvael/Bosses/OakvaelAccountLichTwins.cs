using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelAccountLichTwins : PublishedBook
{
	public OakvaelAccountLichTwins() : base("stormhalter.oakvael-lich-twins",
		new Page(
			new CompositePageElement(new BodyPageElement(601), new BodyPageElement(600)),
			new ParagraphPageElement("When the earth shudders all over Oakvael and fire flares deep in the Temple of the Undead, the lich twins are home again. Saht'ra and Vlob'ra keep a corner of the temple with two giant scorpions for company, and they don't wait to be introduced. They leap across the room and kick you."),
			new ParagraphPageElement("Saht'ra calls down ice storms and Vlob'ra throws fireballs, and they take turns, very politely. Fire and ice do nothing to either of them, nor does a poison cloud. Come play with us, their grins said.")
		),
		new Page(
			new ParagraphPageElement("Their blows knock you flat, and their touch ages you. I went in with brown hair. Worse, when one twin falls, the other turns red with rage and hits far harder, so wear them both down and finish them close together."),
			new ParagraphPageElement("Like all liches they leave no body behind, so their treasure falls to the floor, and Saht'ra always has a pair of boots that let you fall softly. Spread out, keep your healers busy, and don't let either twin fall long before the other.")
		))
	{
		Title = "The Lich Twins";
		Author = "Hedric Morrow";
		Description = "A famed adventurer's account of Saht'ra and Vlob'ra, the two liches deep in the Temple of the Undead.";
		ItemId = 402;
		Quality = ItemQuality.Rare;
		Group = "Oakvael";
		Order = 8;
	}
}
