using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class LengAccountVlad : PublishedBook
{
	public LengAccountVlad() : base("stormhalter.leng-vampire-in-the-penthouse",
		new Page(
			new CompositePageElement(new BodyPageElement(80)),
			new ParagraphPageElement("The histories say Vlad vanished. We found him at the top of the dark tower in the old city above Leng town, in a penthouse with a fine view and worse company: griffins, a salamander and a lich. He is a vampire now, and he does not sparkle."),
			new ParagraphPageElement("You will not see him until he is on top of you. Our knight felt teeth in his neck and reeled about, dazed. Our thief felt claws, and came away older than she went in.")
		),
		new Page(
			new ParagraphPageElement("Our swords, maces and arrows did nothing at all, and neither did fire, poison, or any spell to blind, frighten or stun him. Only silver weapons bit him, and our wizard's ice spears. He answered with the death spell, cast without a word of warning, again and again."),
			new ParagraphPageElement("Bring silver, keep your healers busy, and spread out. When he fell he left no body, only his treasure on the floor: a dragon skull, rings of strength and a great deal of gold. We did not stay to admire the view.")
		))
	{
		Title = "The Vampire in the Penthouse";
		Author = "Maren Vale";
		Description = "A famed adventurer's account of the vampire at the top of the dark tower, whom the histories call Vlad.";
		ItemId = 439;
		Quality = ItemQuality.Rare;
		Group = "Leng";
		Order = 13;
	}
}
