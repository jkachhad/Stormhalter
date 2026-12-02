using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class AxeGlacierAccountDrake : PublishedBook
{
	public AxeGlacierAccountDrake() : base("stormhalter.axe-glacier-lightning-on-the-ice",
		new Page(
			new CompositePageElement(new BodyPageElement(93)),
			new ParagraphPageElement("The drake's lair is the first of three at the top of Axe Glacier, one above the other, so she greets you before the others can. I am a wizard, so I opened with a fireball. Then an ice storm. Then a word I shouldn't have used. She didn't notice. Of all my spells only ice spear hurt her, and our thaumaturge found that death did too."),
			new ParagraphPageElement("Her silvery scales turned my friend's good sword aside as if it were a feather. Only weapons with a blue glow got through.")
		),
		new Page(
			new ParagraphPageElement("She flies, and she charges. Her claws, her tail and her wings each knock you down and leave you dazed. Now and then she throws lightning, which can daze you too, and she stands in her own lightning without a scratch. Spells to blind, frighten or stun her are wasted."),
			new ParagraphPageElement("When she slipped around behind our healer, our fighter muttered, \"Clever girl.\" Watch for the presence in her lair as well: you won't see it until it is right beside you, reaching inside you. A tailor can make the drake's scales into a vest.")
		))
	{
		Title = "Lightning on the Ice";
		Author = "Corin Ashvale";
		Description = "A famed wizard's account of the drake, the first of the three great beasts at the top of Axe Glacier.";
		ItemId = 405;
		Quality = ItemQuality.Rare;
		Group = "Axe Glacier";
		Order = 18;
	}
}
