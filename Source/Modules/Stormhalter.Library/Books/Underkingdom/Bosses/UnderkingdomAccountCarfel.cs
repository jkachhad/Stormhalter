using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomAccountCarfel : PublishedBook
{
	public UnderkingdomAccountCarfel() : base("stormhalter.underkingdom-carfels-chambers",
		new Page(
			new CompositePageElement(new BodyPageElement(206), new BodyPageElement(147)),
			new ParagraphPageElement("Carfel, master assassin of the younger Yasnaki, keeps chambers of his own at the edge of their halls. He shares them with a few of his brothers and a giant spider, whose room is so thick with webs that I spent a while admiring them from the inside. Your mission, should you choose to accept it, is to find him."),
			new ParagraphPageElement("That is the hard part. You won't see Carfel until he is close enough to touch, and by then he has already jumpkicked you.")
		),
		new Page(
			new ParagraphPageElement("He fights with a Yasnaki dagger in one hand and a main gauche in the other, his blows leave you dazed, and now and then he finds a gap in your armor you didn't know was there. Ordinary weapons pass through him, and so do webs. Silver and blue-glowing weapons hurt him, and so does magic, which he never bothered to guard against."),
			new ParagraphPageElement("He left a bear skull, a youth potion, a ring of strength and a fistful of gems. If his dagger is ever left behind, keep it: it is silver, and it comes back when you throw it."),
			new ParagraphPageElement("Bring silver, blue-glowing weapons or spells, and watch the squares beside you.")
		))
	{
		Title = "Carfel's Chambers";
		Author = "Nyssa Quill";
		Description = "A famed adventurer's account of Carfel, master assassin of the younger Yasnaki.";
		ItemId = 445;
		Quality = ItemQuality.Rare;
		Group = "Underkingdom";
		Order = 23;
	}
}
