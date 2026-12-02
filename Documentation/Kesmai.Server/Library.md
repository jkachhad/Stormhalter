# Books and Scrolls

The library holds every book and scroll a player has read. To read one, a player holds it and double-clicks it. It opens, it's added to their library, and the item is used up. They can read it again from the Library tab of the Collections window by selecting it and pressing **Read**.

This guide shows how to write a book or a scroll, what you can put on its pages, where it goes in the library, and how to get it to players. The library is one of the game's collections; [Collections](Collections.md) covers the rest.

## The Short Version

- Add a class to `Source/Modules/Stormhalter.Library/Books`, in the folder for its land and kind, or to a segment.
- Derive from `PublishedScroll` for a single page that scrolls, or from `PublishedBook` for pages side by side.
- Give it a fixed id and its pages, and set `Title`, `Author`, `Description`, `ItemId`, `Quality`, `Group` and `Order`.
- Hand it out from a segment's treasure with `new Scroll("<id>")` or `new Book("<id>")`.
- Build `Stormhalter.Library.csproj` before you open the pull request. Servers compile the library when they start, so a book merged into `master` reaches players at the next restart.

## Scroll or Book

| | Scroll | Book |
| --- | --- | --- |
| Class | `PublishedScroll` | `PublishedBook` |
| Pages | One, as long as you need: the player scrolls down it | As many as you need, shown two at a time, side by side; arrows in the bottom corners turn the pages |
| Text | Black on parchment, with the title across the top | Black on the open book, nearly twice a scroll's size |
| Item | `Scroll` | `Book` |

Most of the library is scrolls: short stories of about 100 words, with pictures between the paragraphs. Zod the Mighty's histories and the adventurers' accounts of bosses are books.

## Writing a Scroll

A scroll is a class that passes its id and one `Page` to `PublishedScroll`, then sets its details. This is the Strength scroll, `Books/Mechanics/Strength.cs`:

```csharp
using Kesmai.Server;
using Kesmai.Server.Engines.Library;

namespace Kesmai.Publications;

public class GreatestTrialOfReginald : PublishedScroll
{
	public GreatestTrialOfReginald() : base("stormhalter.greatest-trial-of-reginald",
		new Page(
			new CompositePageElement(new BodyPageElement(151), new FloorPageElement(164)),
			new ParagraphPageElement("Reginald, self-proclaimed strongest knight in all the lands, came to Axe Glacier to carry an anvil home to Vulcan. He gripped it, heaved, and groaned loudly for effect. The anvil did not move."),
			new CompositePageElement(new BodyPageElement(56)),
			new ParagraphPageElement("An ice lizard snickered, \"Do you even lift?\" One swing later it had stopped snickering, and Reginald found a ring of strength on its claw."),
			new CompositePageElement(new ItemPageElement(2), new ItemPageElement(43), new ItemPageElement(53)),
			new ParagraphPageElement("He slipped it on, and the anvil came up like a loaf of bread. \"Strongest knight, as always,\" he told the lizard, who was in no state to argue."),
			new ParagraphPageElement("Strength decides how much you can carry, and the heavier your load, the more each step tires you. Rings and spells of strength raise it, and a great deal of it makes your blows hurt more.")
		))
	{
		Title = "The Greatest Trial of Reginald";
		Author = "Goldenrain";
		Description = "A tale of strength, an anvil, and a very judgmental ice lizard.";
		ItemId = 461;
		Group = "Basics";
		Order = 1;
	}
}
```

The page lists its elements from top to bottom. [Page Elements](#page-elements) describes each one.

The class needs a constructor without parameters, as above. The server finds every class like this by itself when it starts; there's nothing to register.

## Writing a Book

A book passes its id and each of its pages to `PublishedBook`. The first page is on the left and the second on the right:

```csharp
public class LighthouseOfKesmai : PublishedBook
{
	public LighthouseOfKesmai() : base("stormhalter.kesmai-lighthouse",
		new Page(
			new ParagraphPageElement("..."),
			new ParagraphPageElement("...")
		),
		new Page(
			new ParagraphPageElement("..."),
			new ParagraphPageElement("...")
		))
	{
		Title = "The Lighthouse of Kesmai";
		Author = "Zod the Mighty";
		Description = "Who lit the lamp on the point, and why it went dark.";
		ItemId = 411;
		Quality = ItemQuality.Uncommon;
		Group = "Kesmai";
		Order = 2;
	}
}
```

A book can have any number of pages. Players turn them two at a time with the arrows in the bottom corners, and the book opens again where they left off. A book's page holds two or three paragraphs; the library's books keep each page to about 80 to 110 words. The longest page in the library, the introduction's 147 words, just fits, so split anything longer across two pages.

## What Every Book and Scroll Sets

| Property | Meaning |
| --- | --- |
| id | The first argument to the base class, such as `stormhalter.greatest-trial-of-reginald`: lowercase words and numbers separated by dots or dashes. Start it with `stormhalter.` in the library module, or with your segment's prefix (`og.`, `ng.`, …) in a segment. |
| `Title` | Shown at the top of a scroll, in the library, and when a player looks at the item: "a scroll entitled 'The Greatest Trial of Reginald' written by Goldenrain." |
| `Author` | Who wrote it. It's always shown mid-sentence, as "Scroll by …" in the library and "…written by …" on the item, so an author that's a description starts with a lowercase letter ("a reformed thief"). Names keep their capitals. |
| `Description` | One sentence the library shows beside the book. |
| `ItemId` | The item's picture, in hand and in the library. The library's books each have their own cover, item ids 401 to 445, and its scrolls use 451 to 478; 411 is the plain book and 461 the plain scroll. |
| `Quality` | Colors the title. `Common` unless you set it. |
| `Group` | The heading the library lists it under. See [Where It Goes](#where-it-goes). |
| `Order` | Its place in the library. See [Where It Goes](#where-it-goes). |

Set `Title`, `Author` and `ItemId` on every book. The server warns at startup about a book without a title or picture, and the server's tests reject a book in the library module that's missing any of the three, or whose id doesn't start with `stormhalter.`.

> **Never change or reuse an id.** Players' libraries save it, and so does every copy of the book lying in the world. A copy whose id no longer exists does nothing when it's read.

## Page Elements

| Element | What it shows |
| --- | --- |
| `ParagraphPageElement("text")` | A paragraph, wrapped to the page, with a gap below it. `\n` starts a new line. |
| `CompositePageElement(a, b, …)` | A row of the pictures below, centered on the page and lined up along their bottom edges, with a small gap below it. |
| `ItemPageElement(itemId)` | An item, 45×45. |
| `BodyPageElement(bodyId)` | A creature, 60×60. |
| `FloorPageElement(terrainId)` | A floor tile, 100×100. |
| `TerrainPageElement(terrainId)` | Any other terrain, such as a tree, a wall or a fountain, 100×100. |
| `ImagePageElement("path", width, height, centered)` | A picture from the game's interface, such as `UI/Textures/Books/Image-Round-Dragon`. Pass `null` for the width and height to use the picture's own size, and `true` to center it. No book uses this yet, so check it in the game. |

Put pictures in a `CompositePageElement`, even a single one, as the library does: the row centers them and keeps them apart from the text. In a book, the pictures in a row are drawn at twice the sizes above, or smaller when the row would then be wider than the page: three terrain tiles share the page's width.

`FloorPageElement` and `TerrainPageElement` draw the same way. Use the one that says what the tile is.

### Finding Ids

Use the id of something that already shows the picture you want:

- **Items:** in WorldForge, the Item Maker (a segment's **Items**) shows item pictures with their ids under **Find art**. An item class's `ItemId` is the same number.
- **Creatures:** in WorldForge, the **Builder** of an entity's spawn script lists creature bodies with their ids under **Body and hue**. A creature's `Body` in its segment is the same number.
- **Terrain:** the id a terrain component on a map uses, such as a floor's. Terrain added in this repository is listed in `Content/Data/Terrain-External.xml`.

### Poems

Put each stanza in its own `ParagraphPageElement`, with `\n` between its lines:

```csharp
new ParagraphPageElement("I did a thing I shouldn't have,\nAnd then a few things more,\nUntil my name went red in town\nAnd friends would bar the door."),
```

Keep lines under about 40 characters, so a scroll doesn't wrap them. `Books/Kesmai/Poems` has more examples.

### Laying Out a Page by Hand

For a page the elements can't make, such as a title page, use a `CompositePage` and build the page from the controls in [Gumps](Gumps.md). The introduction, `Books/StormhalterIntroduction.cs`, opens with one:

```csharp
new CompositePage(() =>
{
	var list = new List<GumpControl>()
	{
		new Image()
		{
			Texture = @"UI/Textures/Books/Image-Round-Dragon",
			Width = 225, Height = 225,
			HorizontalAlignment = HorizontalAlignment.Center,
		},
		new TextBlock()
		{
			Text = "Stormhalter",
			HorizontalAlignment = HorizontalAlignment.Center,

			FontSize = 36, Font = "King",

			Margin = new Rectangle(0, 30, 0, 0),
		},
	};

	return list;
}),
```

It needs `using System.Collections.Generic;`, `using System.Drawing;`, `using Kesmai.Server.Engines.Gumps;` and `using Image = Kesmai.Server.Engines.Gumps.Image;`. The page is built once, when the server starts, so it's the same for every reader. In a book its text is drawn black like the rest; text that wraps is drawn at the book's paragraph size, and other text, such as a title, keeps the size you give it.

## Where It Goes

Put the file in the folder for its land and kind. `Group` is the heading the library lists the book under, and `Order` places it: lower numbers first, and books with the same order by id. The books of a kind share an order, so a new book only needs its kind's two lines:

| Group | Order | Books |
| --- | --- | --- |
| `Basics` | 0 | The introduction, `StormhalterIntroduction.cs` |
| `Basics` | 1 | The attribute scrolls, `Books/Mechanics` |
| `Kesmai` | 2 | Zod the Mighty's histories, `Books/Kesmai/History` |
| `Kesmai` | 3 | Adventurers' accounts of the bosses, `Books/Kesmai/Bosses` |
| `Kesmai` | 4 | The field notes on monsters, `Books/Kesmai/FieldNotes` |
| `Kesmai` | 5 | Poems about the town and its dungeon, `Books/Kesmai/Poems` |
| `Oakvael` | 6 | The scrolls that lead there, the files directly in `Books/Oakvael` |
| `Oakvael` | 7 | Zod the Mighty's histories, `Books/Oakvael/History` |
| `Oakvael` | 8 | Adventurers' accounts of the bosses, `Books/Oakvael/Bosses` |
| `Oakvael` | 9 | The field notes on monsters, `Books/Oakvael/FieldNotes` |
| `Oakvael` | 10 | Poems, `Books/Oakvael/Poems` |
| `Leng` | 11 | The scrolls that lead there, the files directly in `Books/Leng` |
| `Leng` | 12 | Zod the Mighty's histories, `Books/Leng/History` |
| `Leng` | 13 | Adventurers' accounts of the bosses, `Books/Leng/Bosses` |
| `Leng` | 14 | The field notes on monsters, `Books/Leng/FieldNotes` |
| `Leng` | 15 | Poems, `Books/Leng/Poems` |
| `Axe Glacier` | 16 | The scrolls that lead there, the files directly in `Books/AxeGlacier` |
| `Axe Glacier` | 17 | Zod the Mighty's histories, `Books/AxeGlacier/History` |
| `Axe Glacier` | 18 | Adventurers' accounts of the bosses, `Books/AxeGlacier/Bosses` |
| `Axe Glacier` | 19 | The field notes on monsters, `Books/AxeGlacier/FieldNotes` |
| `Axe Glacier` | 20 | Poems, `Books/AxeGlacier/Poems` |
| `Underkingdom` | 21 | The scrolls that lead there, the files directly in `Books/Underkingdom` |
| `Underkingdom` | 22 | Zod the Mighty's histories, `Books/Underkingdom/History` |
| `Underkingdom` | 23 | Adventurers' accounts of the bosses, `Books/Underkingdom/Bosses` |
| `Underkingdom` | 24 | The field notes on monsters, `Books/Underkingdom/FieldNotes` |
| `Underkingdom` | 25 | Poems, `Books/Underkingdom/Poems` |

The groups follow the order players reach the lands, starting with Kesmai, where they begin.

A book without a group is listed last, under "Other". Headings only show while the library is in its own order; sorting it by name, quality or newest lists the books without them.

A segment can add books too, in its own repository and in any namespace, with ids that start with the segment's prefix. They're listed with the rest by their `Group` and `Order`.

## Getting It to Players

Players get a book or scroll as an item made with its id, usually from a treasure table in a segment's `Treasures.xml`:

```xml
<treasure name="underkingdomFlyer">
  <entry weight="1">
    <script name="OnCreate" enabled="true"><![CDATA[	return new Scroll("stormhalter.visit-the-underkingdom");]]></script>
  </entry>
</treasure>
```

Use `Scroll` for a `PublishedScroll` and `Book` for a `PublishedBook`. The item takes its picture and quality from the publication, and describes itself as "a scroll entitled …" or "a book entitled …" by which one it is. Staff can create one with `add Scroll stormhalter.visit-the-underkingdom` or `add Book <id>`.

The first time a player reads it, they're told "A scroll titled 'Visit the Underkingdom!' has been added to your library." Reading uses the item up, even when the player already has it in their library. The library only lists what the player has read, and shows no total, so players don't know what's still out there.

## Writing

- **Tell a story.** The library's pieces are short and light: a comic story of about 100 words. A scroll that teaches something ends with a plain line on what it means in play, as the Strength scroll does.
- **No numbers for game mechanics.** Say what something does, not by how much: no thresholds, formulas, or messages with values in them. Numbers that are only part of the story ("forty years") are fine.
- **No coordinates or level numbers.** A scroll that leads somewhere describes the place ("the dragon's halls", "the third level"), never a location or a level label such as "-4".
- **Plain punctuation.** Use straight quotes, apostrophes and hyphens: the font has no long dash.
- **Histories are pure lore.** Zod the Mighty's histories are written straight, as the history of the land.
- **One light reference, at most.** A comic piece (field notes, poems, accounts of bosses, scrolls that lead somewhere) can carry one short allusion or catchphrase, in a sentence that still reads well without it. Not every piece needs one, and don't repeat one the library already uses.
- **Keep the joke on the author and the subject**, not on other people of the town.

## Checking Your Work

- Build `Source/Modules/Stormhalter.Library/Stormhalter.Library.csproj` before you open the pull request. The folder is compiled with C# 14, as segments are, and an error in it stops servers from starting.
- On a test server, create the book with `add Scroll <id>` or `add Book <id>`, hold it and double-click it.
- The library module isn't built into the game server. Servers download it from `master` and compile it when they start, each night, so a merged book reaches players at the next restart, without a server release.
