using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierAccountNecromancer : PublishedBook
{
	public AxeGlacierAccountNecromancer() : base("stormhalter.axe-glacier-necromancers-work",
		new Page(
			new CompositePageElement(new BodyPageElement(221)),
			new ParagraphPageElement("Down a stair below the Dungeon of Doom lies a crypt full of draugr, and at its heart a vile necromancer bent over his work. \"You cannot interrupt my work! I will bring him back!\" he shouted as we came in. We never learned who \"him\" is. I hope we never do."),
			new ParagraphPageElement("He wears ice dragon scales and carries a blue staff. Only weapons with a blue glow hurt him, and of spells only ice spear and death. Poison, and spells to blind, frighten or stun him, are wasted.")
		),
		new Page(
			new ParagraphPageElement("When he casts death at you, he cries \"Your soul will be mine!\", you are stunned, and an ancient draugr appears beside you. When he cries \"The dead shall rise!\", a poison cloud rolls in with a whole squad of them. Every draugr that dies where he can see it makes him hit harder: \"Death empowers me!\""),
			new ParagraphPageElement("Let enough of them die and he raises an undead ice dragon instead. If it dies near him, he drinks its power, turns red, heals completely and hits far harder.")
		),
		new Page(
			new ParagraphPageElement("When he fell, he whispered, \"Death is not the end...\" I took that to mean he'll be back. He is. Drag the draugr out of his sight before you finish them."),
			new ParagraphPageElement("Leave his dragon alone, unless you want the angriest necromancer in the lands. Beat him after it dies, though, and he cries \"But I had achieved ultimate power!\" and leaves behind treasure he never drops otherwise.")
		))
	{
		Title = "The Necromancer's Work";
		Author = "Brother Osric";
		Description = "A famed thaumaturge's account of the vile necromancer in the crypt below the Dungeon of Doom.";
		ItemId = 443;
		Quality = ItemQuality.Rare;
		Group = "Axe Glacier";
		Order = 18;
	}
}
