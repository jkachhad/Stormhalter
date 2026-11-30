using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomAccountTrollKing : PublishedBook
{
	public UnderkingdomAccountTrollKing() : base("stormhalter.underkingdom-troll-kings-throne",
		new Page(
			new CompositePageElement(new BodyPageElement(133), new BodyPageElement(148)),
			new ParagraphPageElement("The Troll King holds court at the far end of his palace, behind halls full of elite guards in platemail. They charge the moment they see you, so we fought our way in one doorway at a time."),
			new ParagraphPageElement("When the king returns to his throne, the whole kingdom feels the earth shudder, and flames spring up around him. He wears dragon scale armor, swings a greatsword taller than I am, and charges like his guards, only bigger. It's good to be the king, apparently.")
		),
		new Page(
			new ParagraphPageElement("Our wizard's fire and ice did nothing to him, nor did lightning, whirlwinds, concussions or poison clouds, and spells to blind, frighten or stun him are wasted. Plain steel bites him like anyone, so we traded blows and drank a great deal of balm."),
			new ParagraphPageElement("Around his neck hung a crystal hummingbird on a golden chain. Hold it at the right spot near his throne and it is gone, and so are you, alone, to a guardian who asks, \"Are... you... worthy?\" I wasn't. My friend was, and she has the sword to prove it."),
			new ParagraphPageElement("Bring steel rather than spells, and settle who gets the hummingbird before the fight.")
		))
	{
		Title = "Before the Troll King's Throne";
		Author = "Gorrim Stonebrook";
		Description = "A famed adventurer's account of the Troll King, and the crystal hummingbird he wears.";
		ItemId = 423;
		Quality = ItemQuality.Rare;
		Group = "Underkingdom";
		Order = 23;
	}
}
