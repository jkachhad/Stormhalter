using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengFieldNotesMummies : PublishedScroll
{
	public LengFieldNotesMummies() : base("stormhalter.leng-field-notes-mummies",
		new Page(
			new ParagraphPageElement("In a crypt of the old mausoleum above Leng town, the mummies are not resting. You will not see one until it is close enough to touch. Kill one, and sooner or later the mummy returns."),
			new CompositePageElement(new BodyPageElement(146)),
			new ParagraphPageElement("They scratch with their claws and bite, and they curse you without bothering to chant first, so the curse lands before you hear it coming. Their armor and decaying limbs turn aside some blows."),
			new ParagraphPageElement("Like all the undead they leave no body, so whatever they carried falls to the floor. A thaumaturge's spell to turn the undead hurts them.")
		))
	{
		Title = "Field Notes: Mummies";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on the mummies in the old mausoleum's crypt.";
		ItemId = 477;
		Group = "Leng";
		Order = 14;
	}
}
