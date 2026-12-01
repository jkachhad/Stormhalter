# Collections

A collection is a set of things players can collect. Players see their collections in the Collections window, opened from the Titan bar. It has a tab for each collection along the bottom. A tab lists what's in that collection, with the player's progress, and shows the selected entry beside the list: a large picture, its title, description and details.

Two collections ship with the game. The library holds every book and scroll a player has read, and they can open it again from there. Keepsakes holds the things the people of each land lost, which players find on the creatures that took them. This page shows how to add a book or a keepsake, how to add a collection of your own, in this repository or in a segment, and the items that fill it.

## Where a collection can live

A collection is a class. Put it in this repository under `Source/Kesmai.Server`, or in a segment's own repository with the rest of that segment's code. The server finds it by itself when it starts; there's nothing to register.

## Choosing how a collection behaves

Every collection makes three choices:

| Setting | Options | What it means for players |
| --- | --- | --- |
| `Scope` | `Account` | Everything collected is shared by all characters on the account. |
| | `Player` | Each character has their own collection. |
| `Visibility` | `Public` | Players see every entry, including the ones they haven't found. |
| | `Hidden` | Missing entries show as blank "???" slots, so players know how many are left but not what they are. |
| | `Secret` | Missing entries aren't shown at all, and there's no total. A secret collection only appears once the player finds its first entry. |
| `View` | a view name | How the client draws the collection. Leave it out to get the standard view: a searchable list, with the selected entry's details beside it. The library has its own view, `Library`. A view the client doesn't know also gets the standard view, so a segment's collection always uses it. |

Each entry can be collected once. Players can't remove entries.

> **Choose the scope before players start collecting.** Progress is saved under the account or the character, so once a collection has saved progress, the server refuses to start if its `Scope` changes, rather than lose everyone's entries. Change it back, or give the collection a new id to start it over empty.

## Adding a book or scroll to the library

A book or scroll is a class that derives from `PublishedBook` or `PublishedScroll`, in the library module (`Source/Modules/Stormhalter.Library` in this repository) or in a segment. Give it a fixed id that starts with the repository or segment that adds it, and its pages:

```csharp
public class KeshmaHistory : PublishedBook
{
	public KeshmaHistory() : base("ng.keshma-history", new Page(new ParagraphPageElement("Long ago, Keshma...")))
	{
		Title = "A History of Keshma";
		ItemId = 411;
		Author = "Unknown";
		Description = "A short history of the town.";
		Quality = ItemQuality.Uncommon;
		Group = "Keshma";
		Order = 6;
	}
}
```

`Title` and `ItemId` (the sprite of the book in hand) are what players see first; set them, or the server warns at startup. The books in the library module set them the same way, for example `Source/Modules/Stormhalter.Library/Books/Mechanics/Strength.cs`, with ids that start with `stormhalter.`.

`Group` is the heading the library lists the book under, and `Order` places it: lower numbers first, and books with the same order by id. The library module gives the books of a kind the same order, so a new book only needs its kind's two lines:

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

The library module isn't built into the game server. Like a segment, servers download it from `master` and compile it when they start, each night, so a book merged into `master` reaches players at the next restart, without a server release. It's compiled with C# 14, as segments are, and an error in it stops the server from starting, so build `Stormhalter.Library.csproj` before you merge.

Players add a book to their library by reading it: they hold the book and double-click it, and the book is used up. Staff can create one with `add Book ng.keshma-history`. The same `Book` item shows scrolls.

## Adding a keepsake

A keepsake is something one of a land's people lost, such as the banker's coin pouch. Players find it on the creature that took it and return it to its owner, which adds it to their Keepsakes. The window lists keepsakes under their land, and shows a blank slot for each one a player hasn't returned yet.

A keepsake is a class that derives from `KeepsakeDefinition`, in this repository or in a segment. Give it a fixed id that starts with the repository that adds it and its land:

```csharp
public class LostCoinPouch : KeepsakeDefinition
{
	public LostCoinPouch() : base("og.kesmai-coin-pouch")
	{
		Title = "Lost Coin Pouch";
		Owner = "Kesmai's banker";
		Description = "The banker keeps the town's gold in the vault and a little of their own in this pouch, or did, until a kobold took a fancy to it.";
		ItemId = 391;
		LabelNumber = 6000099; /* pouch */
		Quality = ItemQuality.Uncommon;
		Group = "Kesmai";
		Order = 1;

		Hints =
		[
			"The town's gold is safe in the vault. My own was in a pouch on my belt, until a kobold took a fancy to it.",
			"A kobold has my coin pouch. If you go down among the kobolds, look for one that seems richer than the rest."
		];
		Thanks = "My pouch! Thank you. From now on it stays in the vault, where no kobold can reach it.";
	}
}
```

| Property | Meaning |
| --- | --- |
| `Title` | "Lost" and the thing, such as "Lost Coin Pouch". Say whose it was in `Owner`, not in the title. Players are told "The Lost Coin Pouch has been added to your Keepsakes collection." |
| `Owner` | Who lost it. The window shows it under the keepsake. |
| `Description` | Its story, shown in the window and when a player looks at the item. |
| `ItemId` | The sprite, on the item and in the window. Set it and `Title`, or the server warns at startup. |
| `LabelNumber` | The item's name in the game, one of the item names in `Content/Localization/Enu.xml` (6000001 onwards), such as 6000099 for "pouch". The game client already has them, so a keepsake needs no new text. |
| `Quality` | Colors the title. `Common` unless you set it. |
| `Group` | The land the keepsake is listed under. |
| `Order` | The land's place in the list. Keepsakes of one land share it, and are listed by id. Kesmai's use 1. Lands are listed in the order players reach them, so give a new land the next number. |
| `Hints` | What is said when a player asks about it, one at random: where it went and what took it. The owner says them, and so does anyone else who gossips about it (below). |
| `Thanks` | What the owner says when a player returns it. |
| `Reward` | What the owner gives a player who returns it, if anything (below). |

Players get a keepsake as a `Keepsake` item made with its id, for example from a treasure table in a segment's `Treasures.xml`:

```xml
<treasure name="keepsakeCoinPouch">
  <entry weight="1">
    <script name="OnCreate" enabled="true"><![CDATA[	return new Keepsake("og.kesmai-coin-pouch");]]></script>
  </entry>
</treasure>
```

The item shows the keepsake's sprite and name, so one item covers every keepsake. Staff can create one with `add Keepsake og.kesmai-coin-pouch`.

### The owner

Give the owner the keepsake in its spawn script, for example in a spawner's `OnAfterSpawn`:

```csharp
if (spawn is Humanoid banker)
	banker.Keepsakes = [new LostCoinPouch()];
```

What the owner offers depends on the player. A keepsake is returned once per account.

| The player... | The owner's menu shows |
| --- | --- |
| hasn't returned it and doesn't carry it | **Gossip: Lost Coin Pouch**, which says one of its `Hints` |
| hasn't returned it and carries it (in hand, worn, on the belt or in the backpack) | **Return Lost Coin Pouch**. The owner takes the item back, the keepsake is added to the player's Keepsakes, and the owner says its `Thanks` and gives its `Reward`. |
| has returned it | neither |

Both work from up to two steps away, at a vendor's counter or not. The gossip waits out the usual pause between gossips; the return doesn't. Using the item in hand only says whose it is: "The Lost Coin Pouch belongs to Kesmai's banker. Return it to them."

`Reward` makes a new item for each return, from the owner. The item goes into a free hand, or at the player's feet when both hands are full, and the player is told "Kesmai's banker gives you a bottle." A segment's keepsake can give one of the segment's treasures with `hoard="true"`, whatever its chance to drop. Here the owner gives one of the attribute potions from `globalAttributePotions` in `Treasures.xml`:

```csharp
Reward = owner => Cache.globalAttributePotions.Construct(owner, null, false);
```

Other people can gossip about someone else's keepsake, with the same rules, by adding it to their `Gossips`:

```csharp
kobold.Gossips = [KeepsakeGossipInteraction.For(new LostSignetRing())];
```

An owner that isn't a humanoid, such as a creature class in a segment, adds the return entry from its own `GetInteractions`:

```csharp
public override void GetInteractions(PlayerEntity source, List<InteractionEntry> entries)
{
	ReturnKeepsakeInteraction.AddReturns(source, [new LostSignetRing()], entries);

	base.GetInteractions(source, entries);
}
```

> **Never change or reuse a keepsake's id.** Players' collections are saved by it.

## Adding a collection from XML

Most collections are a list of entries in an XML file.

**1. Write the data file.** In this repository, put it in `Content/Data/Collections/`, for example `Content/Data/Collections/Figurines.xml`. In a segment, put it anywhere in the segment's repository, for example `Keshma/Collections/Figurines.xml`: the server packs every `.xml` file of a segment into it when it compiles the segment.

```xml
<collection>
	<entry id="stormhalter.tiger-figurine" itemId="50" title="Tiger Figurine" quality="Common"
		   description="A tiger carved from soapstone.">
		<property key="material">Soapstone</property>
	</entry>
	<entry id="stormhalter.griffin-figurine" itemId="180" title="Griffin Figurine" quality="Rare"
		   description="Its wings are inlaid with silver.">
		<property key="material">Ivory</property>
	</entry>
</collection>
```

| Attribute | Required | Meaning |
| --- | --- | --- |
| `id` | yes | A name unique within the collection: lowercase words and numbers separated by dots or dashes. Start it with the repository or segment that adds the entry, such as `stormhalter.tiger-figurine` or `ng.frost-wyrm-skull`. Because of the prefix, entries added from different places can't clash, so you never need to check anyone else's ids. |
| `itemId` | no | The item sprite used as the entry's icon. |
| `title`, `description` | no | Shown in the collection window. |
| `quality` | no | `Poor`, `Common` (the default), `Uncommon`, `Rare`, `Epic`, `Legendary`, `Artifact` or `Mythical`. Colors the title. |
| `group` | no | A heading to list the entry under, such as `Beasts`. The window puts each group's entries together under its heading, the groups in the order of their first entries, and the entries without a group last, under "Other". A missing entry of a hidden collection is listed under its group too. |
| `order` | no | Display order, a number. Entries are shown in the order of the file otherwise. |

`<property>` elements add details the window shows under the entry, such as what a figurine is made of. Keys are lowercase words separated by dots (`material`, `figurine.size`). The optional `type` attribute is `string` (the default), `int`, `float`, `bool`, `datetime` or `timespan`.

> **Never change or reuse an entry `id`.** Players' collections are saved by id. If you remove an entry, players who found it keep it, and it comes back if you add the entry again later.

Collection files stay on the server, so players can't read ahead in a hidden or secret collection.

**2. Add the collection class**, for example `Game/Collections/CarvedFigurines.cs`:

```csharp
public class CarvedFigurines : XmlCollection
{
	public const string CollectionId = "stormhalter.figurines";

	public CarvedFigurines() : base(CollectionId, @"Data/Collections/Figurines.xml")
	{
		Title = "Carved Figurines";

		Scope = CollectionScope.Account;
		Visibility = CollectionVisibility.Hidden;
	}
}
```

The path is where the server finds the file: `Data/Collections/<file>` for a file in this repository's `Content/Data/Collections/`, or the file's path in the segment's repository, such as `Keshma/Collections/Figurines.xml`. If the file can't be found, the server stops at startup and names the collection. The collection id is lowercase words separated by dots, and like entry ids, it must never change once players start collecting.

## Adding the items that fill it

Derive from `CollectibleItem`. The item takes its icon, quality and description from its collection entry, names the entry in its tooltip, and adds the entry when a player uses it in hand.

```csharp
public class CarvedFigurine : CollectibleItem
{
	public override int LabelNumber => 6000036; /* figurine */
	public override int Weight => 2;
	public override int Category => ItemCategory.Miscellaneous.Id;

	public override string CollectionId => CarvedFigurines.CollectionId;

	public CarvedFigurine(string entryId) : base(50, entryId)
	{
	}

	public CarvedFigurine(Serial serial) : base(serial)
	{
	}
}
```

When a player uses the item:

- If they don't have the entry yet, it's added, they're told "The Griffin Figurine has been added to your Carved Figurines collection.", and the item is used up.
- If they already have it, they're told so and keep the item.

Change what happens by overriding:

| Override | Use it to |
| --- | --- |
| `ConsumeOnAdd` | Return `false` to keep the item after its entry is added, for a trophy the player keeps carrying. |
| `OnAdded(player, collection, entry)` | Do something extra when the entry is added. The item is already used up by then, unless `ConsumeOnAdd` is `false`, but you can still read its properties. |
| `CreateState(player)` | Give the entry a starting state (see below). |

If `CreateState` throws, the server logs the error, the player is told "Nothing happens.", and nothing is added. If `OnAdded` throws, the server logs the error and the entry stays added.

Staff can create one with `add CarvedFigurine stormhalter.griffin-figurine`, where `stormhalter.griffin-figurine` is the entry id. The item shows the entry's icon, so one item class covers every figurine.

## Collections built in code

A collection doesn't have to use XML. Derive from `Collection` and return the entries from `Build`:

```csharp
public class Trophies : Collection
{
	public Trophies() : base("stormhalter.trophies")
	{
		Title = "Trophies";
		Visibility = CollectionVisibility.Secret;
	}

	protected override IEnumerable<CollectionEntry> Build()
	{
		yield return new CollectionEntry("stormhalter.first-blood") { Title = "First Blood", ItemId = 34, Quality = ItemQuality.Rare, Order = 1 };
		yield return new CollectionEntry("stormhalter.dragon-slayer") { Title = "Dragon Slayer", ItemId = 47, Quality = ItemQuality.Epic, Order = 2 };
	}
}
```

Entries built in code are shown by their `Order` (0 unless you set it), then by id. Set `Group` on an entry to list it under a heading, as the `group` attribute does.

`ReflectionCollection<T>` makes one entry for every class of a type the server knows about, in any repository or segment. The library is one, with an entry for every `Publication`, and Keepsakes is another, with one for every `KeepsakeDefinition`. Each class needs a constructor without parameters, and `CreateEntry` must give each one a fixed id.

## Adding entries from other code

Any code can add an entry, for example a quest reward:

```csharp
if (CollectionRegistry.TryGetCollection("stormhalter.trophies", out var trophies))
{
	var result = trophies.TryAdd(player, "stormhalter.dragon-slayer", source: "quest:dragon-slayer");

	if (result == CollectionAddResult.Added)
		player.SendServerMessage("You earned the Dragon Slayer trophy.");
}
```

`TryAdd` returns `Added`, `AlreadyOwned`, `UnknownEntry` (the collection has no such entry) or `Invalid` (no player or account). Collections never send messages or delete items themselves; the code that adds the entry decides.

### Saying what caused it

Every entry added or removed is recorded in the server's audit trail, which staff search in Sage when a player asks how they got an entry or where one went. Each record names the account, the character, the collection and the entry, and a **source**: what caused the change.

- Pass `source:` to `TryAdd` or `Remove` to say what caused it, in a few words, such as `quest:dragon-slayer`. Up to 64 characters are kept.
- Without one, the record names the module whose code made the call, such as your segment's.
- Items that add themselves (`CollectibleItem`) record the item's serial and type, for example `item 1073742001 TigerFigurine`, so staff can find the item. Use `CollectionAudit.GetItemSource(item)` to do the same from your own item.
- Books and scrolls record `library`.

## Reacting when an entry is added

`EventSink.CollectionEntryAdded`, `CollectionEntryRemoved` and `CollectionEntryStateChanged` are raised after every change to any collection, for example to grant something when a player completes one. Subscribe once, from a `[ServerConfigure]` method. In a segment it runs once the segment is loaded (see [EventSink in a segment](EventSink.md#in-a-segment)):

```csharp
public static class FigurineRewards
{
	[ServerConfigure]
	public static void Configure()
	{
		EventSink.CollectionEntryAdded += OnEntryAdded;
	}

	private static void OnEntryAdded(CollectionEntryEventArgs args)
	{
		if (args.Collection.Id == CarvedFigurines.CollectionId && args.Collection.IsComplete(args.Record))
			args.Player.SendServerMessage("You've found every carved figurine!");
	}
}
```

Check the collection first: the events fire for every collection, the library included. A handler runs in the middle of adding the entry, so keep it short. If it throws, the server logs the error and carries on: the entry stays added and the other handlers still run, but whatever your handler was doing is lost.

Don't subscribe from a segment's `OnInitialize` or an item's `OnSpawn`: they run more than once, and each run adds the handler again, so it would run twice or more for every entry.

## Details that change per player

Some entries show details that differ between players, such as how long ago a figurine was found.

- **Calculated details:** override `GetOwnerProperties(player, entry, owned)` and return properties built from `owned.Acquired` (when the player got the entry). Nothing extra is saved. If it throws, the server logs the error once and shows the entries without these details.
- **Saved details:** give the entry a state when it's added (`CreateState`, or the last argument of `TryAdd`), and change it later with `collection.UpdateState(player, entryId, state)`. Write and read it with `CollectionState.Write` and `CollectionState.Read`, and start it with a version number so you can change its format later. The library saves each book's current page this way.

## Opening an entry

Players open an entry they own by double-clicking it in the collection's list (in the library, by selecting a book and pressing **Read**). That asks the server to open it. Override `OnAccess(player, entry, owned)` in the collection to respond, for example by showing a gump or sending a message; the library opens the book again. Without an override, nothing happens. Players can only open entries they own.

```csharp
public override void OnAccess(PlayerEntity player, CollectionEntry entry, OwnedEntry owned)
{
	player.SendServerMessage($"You turn the {entry.Title} over in your hands.");
}
```

If `OnAccess` throws, the server logs the error and tells the player the entry can't be opened right now.
