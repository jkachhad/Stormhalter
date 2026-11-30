using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class OakvaelFieldNotesBanshees : PublishedScroll
{
	public OakvaelFieldNotesBanshees() : base("stormhalter.oakvael-field-notes-banshees",
		new Page(
			new ParagraphPageElement("Banshees drift through the Temple of the Undead with spears in their hands and two different tempers. Some wrap the room in darkness, and in the dark, no one can hear you scream. Others curse you over and over, without a word of warning."),
			new CompositePageElement(new BodyPageElement(12)),
			new ParagraphPageElement("Both kinds see in the dark perfectly well, and both are happy to finish the job with the spear."),
			new ParagraphPageElement("Like everything undead they leave no body behind, so whatever they carried falls to the floor, and a thaumaturge's spell to turn the undead hurts them. Keep healing ready for the curses, and stay close to your friends in the dark.")
		))
	{
		Title = "Field Notes: Banshees";
		Author = "Wren Hollowell";
		Description = "A naturalist's notes on banshees, in their two tempers.";
		ItemId = 478;
		Group = "Oakvael";
		Order = 9;
	}
}
