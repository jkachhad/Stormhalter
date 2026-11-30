using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class UnderkingdomAccountOverlord : PublishedBook
{
	public UnderkingdomAccountOverlord() : base("stormhalter.underkingdom-overlords-lair",
		new Page(
			new CompositePageElement(new BodyPageElement(90)),
			new ParagraphPageElement("Getting to the Overlord is half the fight. Below the mummies' crypt runs a corridor of magical darkness, and its floor is laid with traps nobody can see. They go off in blasts that leave you dazed, and wraiths in the cells on either side frighten and curse you while you stagger."),
			new ParagraphPageElement("A hidden step at the end of the corridor takes you into his lair. When he rises again, the whole Underkingdom feels the earth shudder, and flames spring up around him.")
		),
		new Page(
			new ParagraphPageElement("No weapon touches him, not even the kind that glows blue. Poison, webs and spells to blind, frighten or stun him are wasted, and most other spells wash off him too. Only a wizard's ice spear and a thaumaturge's death hurt him. He favors the ice spear himself, and his undead claw leaves you dazed."),
			new ParagraphPageElement("He left no body behind. No body, no crime, I suppose. His treasure lay on the floor: a purple robe, an ebony staff studded with diamonds, and a trinket worth wearing."),
			new ParagraphPageElement("Bring wizards and thaumaturges, keep healers on whoever he is hitting, and cross that corridor with care.")
		))
	{
		Title = "In the Overlord's Lair";
		Author = "Magda Fellwick";
		Description = "A famed adventurer's account of the Overlord, at the very bottom of the Underkingdom.";
		ItemId = 438;
		Quality = ItemQuality.Rare;
		Group = "Underkingdom";
		Order = 23;
	}
}
