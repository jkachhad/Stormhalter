# Rewards

A reward is what the game gives a character for something they've done: gold, items, a title, or several of them at once. The server keeps a ledger of who has received which reward. A one-time reward is never given twice, a repeatable one is counted, and staff can see what was given and take it back.

There are no points and no currency. Your code decides when a reward is earned (a creature dies, someone is asked, a collection is finished, an event is won) and asks the server to give it. This page shows how to define a reward, give it and check it, in this repository or in a segment, with an example for each of those.

In short:

- **Define** the reward once, when the server starts, in a `[ServerConfigure]` method. Give it an id, say who keeps it (the character or the whole account) and how many times it can be given, and list what it gives.
- **Give** it with `Rewards.TryAward(player, id, source)` when the player earns it. If it couldn't be given, tell the player why, most often a full backpack.
- **Check** it with `Rewards.HasReceived(player, id)` or `Rewards.GetCount(player, id)`.
- **Never change an id** once the reward has been given.

## Defining a reward

A reward is defined in code: in this repository under `Source/Kesmai.Server`, or in a segment's repository with the rest of its code. Register it from a `[ServerConfigure]` method, which the server runs once as it starts ([EventSink](EventSink.md) explains when). The reward classes are in the `Kesmai.Server.Engines.Rewards` namespace.

```csharp
using Kesmai.Server.Engines.Rewards;
using Kesmai.Server.Items;

public static class ChieftainReward
{
	public const string Id = "og.kobold-chieftain";

	[ServerConfigure]
	public static void Configure()
	{
		Rewards.Register(new RewardDefinition(Id, RewardScope.Player, RewardLimit.Unique,
			new TitleAward(101300001), /* "Kobold Bane" */
			new GoldAward(500)));
	}
}
```

Keep the id in a constant, as here, so the code that gives and checks the reward can't misspell it.

| Part | Options | What it means |
| --- | --- | --- |
| id | `og.kobold-chieftain` | Names the reward in the ledger, in staff commands and in your code. Lowercase letters, digits, dots, dashes, underscores and colons, starting with a letter or digit, up to 128 characters. Start it with `stormhalter.` in this repository, or with your segment's prefix (`og.`, `ng.`, …) in a segment, so two segments never pick the same id. |
| scope | `RewardScope.Player` | Each character earns it for themselves. |
| | `RewardScope.Account` | One for the whole account: once any character has it, all of them have it. The character who earns it is the one who receives the gold and items. |
| limit | `RewardLimit.Unique` | It can be given once. |
| | `RewardLimit.Max(5)` | It can be given up to that many times. |
| | `RewardLimit.Unlimited` | It can be given any number of times, and each one is still counted. |
| awards | any number of them, [below](#what-a-reward-can-give) | What it gives, all together. A reward with none is only recorded, as a [marker](#a-marker-other-code-checks). |

> **Never rename or reuse an id, and choose the scope before the reward is first given.** The ledger saves what players have received under the id and the scope. Under a new id, or a changed scope, the old awards are still kept but no longer count, so players could receive the reward again. A reward given every year takes a new id each year: `og.winter-festival-2026`, then `og.winter-festival-2027`.

Registering two rewards with the same id stops the server at startup. Register only from `[ServerConfigure]`: other startup hooks can run more than once in the same server, and the second run would register the id again. If you remove a reward from the code, the awards players already have stay in the ledger, and staff can still list them and take them back.

## What a reward can give

### Gold

```csharp
new GoldAward(5_000)
```

Adds the gold to the character's bank balance, and tells them "You receive 5,000 gold." The reward can't be given if it would take the balance over the bank's limit of 4,294,967,295 gold.

### Items

```csharp
new ItemAward(typeof(CrystalGauntlets))
new ItemAward(typeof(FalconStaminaPotion), 3)
new ItemAward(typeof(CrystalGauntlets), bind: true)
```

Creates the item with its constructor that takes no arguments, and puts it in the character's backpack.

- **The amount** is the size of the stack for an item that stacks (coins), and otherwise how many separate items to give. The player is told "You receive: gauntlets." or "You receive: bottle (3)."; the message uses the item's name.
- **`bind: true`** binds the items to the character. Only items that can be bound accept it, such as crystal gauntlets. For any other item, the reward can't be given and the server logs an error.

### Items you build yourself

When the item needs arguments, or setting up, give a function that builds it for the character:

```csharp
ItemAward.Create(recipient => new BloodRuby(basePrice: 500), label: 6000042) /* gem */

ItemAward.Create(recipient => new Scroll("stormhalter.visit-the-underkingdom"), label: 6000078) /* scroll */

ItemAward.Create(recipient =>
{
	var gauntlets = new CrystalGauntlets();
	gauntlets.Bind(recipient);
	return gauntlets;
})
```

- **`count`** gives that many items, each built by its own call to the function and each in its own backpack slot: `ItemAward.Create(recipient => new BloodRuby(basePrice: 500), count: 3, label: 6000042)`. For an item that stacks, set its `Amount` in the function instead.
- **`label`** names the items in lists of rewards, where there's no character to build one for. Give the item's name, its `LabelNumber`, as in the examples: 6000042 is "gem" and 6000078 is "scroll". It's only needed for an item with no constructor that takes no arguments; leave it out otherwise.
- **The function only builds the item.** It runs before the server knows that the whole reward can be given, so it mustn't send messages, put the item anywhere or change the character. If the reward can't be given, the items it built are deleted, bound or not.

### Where items go

Every item needs a free slot in the character's backpack. If there aren't enough, nothing is given at all, and `TryAward` returns `NoRoom`. Items never go to the locker or the ground instead.

A backpack only holds miscellaneous items, rings, helmets, amulets, bracelets, gauntlets, boots, consumables such as potions, coins and thrown weapons. Other weapons, armor and robes can't be given: a reward that includes one is never given, and the server logs an error.

> **Don't bind an item whose binding does more than bind it,** for example one that marks a quest as done when it's bound. Items are bound while the reward is prepared, so that would happen even when the reward can't be given.

### Titles

```csharp
new TitleAward(101300001) /* "Kobold Bane" */
```

The number is the title's text, an entry in `Content/Localization/Enu.xml` in this repository. Titles for rewards in this repository go after the reward messages, from 6701001. A segment's titles go in that segment's block of numbers (Kesmai's is 101000000 to 101999999). The player is told 'You have earned the title "Kobold Bane".'

Titles are only recorded for now: players can't choose one or show it yet. New text in `Enu.xml` shows in the game as its number until the next client content release, so add a title's text well before the reward can be earned.

## Giving a reward

```csharp
var result = Rewards.TryAward(player, ChieftainReward.Id, source: "creature:kobold-chieftain");
```

- **`source`** says what earned the reward, such as `creature:kobold-chieftain`, `collection:stormhalter.figurines` or `event:arena`. It's saved with the award, shown to staff and written to the server log.
- **All or nothing.** The server checks every part of the reward before it gives any of it. If one part can't be given, the player receives nothing and nothing is recorded.
- **The result** says what happened. When the reward is given, the player is told what they received. Otherwise the server says nothing to the player, so your code decides what to say.

| Result | Meaning | What your code should do |
| --- | --- | --- |
| `Awarded` | Given and recorded. | Nothing; the player has been told. |
| `LimitReached` | The character, or the account for an account reward, has already received it as many times as its limit allows. | Usually nothing, or say they already have it. |
| `NoRoom` | Not enough free backpack slots for the items. | Tell the player to make room, and let them try again. |
| `Failed` | A mistake in the reward (an item a backpack can't hold, an item that can't be bound, a build function that failed), the bank balance would go over its limit, or the server hasn't finished loading. The server log says which. | Fix the reward. |
| `UnknownReward` | No reward is registered with that id. | Check the id. |
| `NoOwner` | The character has no account, so it isn't a real player's. | Nothing. |

## Checking what a player has received

```csharp
if (Rewards.HasReceived(player, ChieftainReward.Id))
	SayTo(player, "So you're the one who killed the chieftain.");

var wins = Rewards.GetCount(player, ArenaPrize.Id);
```

Both look at the character, or at their account for an account reward. Awards that staff have taken back don't count.

## Examples

### A creature that rewards whoever kills it

The first time a character kills the kobold chieftain, they earn a title and some gold. In the creature's class:

```csharp
public override void OnKilledBy(MobileEntity entity, bool direct = false)
{
	if (entity is PlayerEntity player)
		Rewards.TryAward(player, ChieftainReward.Id, source: "creature:kobold-chieftain");

	base.OnKilledBy(entity, direct);
}
```

The reward is the one [defined above](#defining-a-reward). Only the character who makes the kill earns it; a pet's kill doesn't count here. It gives nothing that needs backpack room, because a kill happens only once and the player couldn't make room and try again. Rewards for moments like that are safest with gold and titles. Give items where the player can ask again, as in the next example. The result needn't be checked here: a character who already has the reward gets `LimitReached` and nothing happens.

### A gift someone gives once per account

Kesmai's banker gives every account a welcome gift, once. The reward:

```csharp
public static class WelcomeGift
{
	public const string Id = "og.kesmai-welcome-gift";

	[ServerConfigure]
	public static void Configure()
	{
		Rewards.Register(new RewardDefinition(Id, RewardScope.Account, RewardLimit.Unique,
			new GoldAward(1_000),
			new ItemAward(typeof(FalconStaminaPotion), 3)));
	}
}
```

The banker offers it in their menu until the account has it, and asks the player to make room when their backpack is full:

```csharp
public override void GetInteractions(PlayerEntity source, List<InteractionEntry> entries)
{
	if (!Rewards.HasReceived(source, WelcomeGift.Id))
		entries.Add(new DelegateInteraction("Ask for the welcome gift", GiveWelcomeGift, range: 2));

	base.GetInteractions(source, entries);
}

private void GiveWelcomeGift(PlayerEntity player, WorldEntity target)
{
	var result = Rewards.TryAward(player, WelcomeGift.Id, source: "og.kesmai-banker");

	if (result is RewardResult.Awarded)
		SayTo(player, "Welcome to Kesmai. Spend it wisely.");
	else if (result is RewardResult.NoRoom)
		SayTo(player, "Your pack is full. Make some room and ask me again.");
}
```

Because the reward is `Account`, the entry disappears for every character on the account once one of them has received the gift.

### Finishing a collection

An account that finds every carved figurine (the collection from [Collections](Collections.md)) earns a title. The method that registers the reward also listens for entries added to any collection:

```csharp
public static class FigurineCollectorReward
{
	public const string Id = "stormhalter.figurine-collector";

	[ServerConfigure]
	public static void Configure()
	{
		Rewards.Register(new RewardDefinition(Id, RewardScope.Account, RewardLimit.Unique,
			new TitleAward(6701001))); /* "Figurine Collector" */

		EventSink.CollectionEntryAdded += OnCollectionEntryAdded;
	}

	private static void OnCollectionEntryAdded(CollectionEntryEventArgs args)
	{
		if (args.Collection.Id is not CarvedFigurines.CollectionId || !args.Collection.IsComplete(args.Record))
			return;

		Rewards.TryAward(args.Player, Id, source: $"collection:{CarvedFigurines.CollectionId}");
	}
}
```

The collection and the reward are both `Account`, so the title is earned once, by whichever character adds the last figurine.

### A prize that can be won several times

The arena gives its winner 1,000 gold and a ruby, up to five times per character, and says how many prizes are left:

```csharp
public static class ArenaPrize
{
	public const string Id = "og.arena-prize";
	public const int Prizes = 5;

	[ServerConfigure]
	public static void Configure()
	{
		Rewards.Register(new RewardDefinition(Id, RewardScope.Player, RewardLimit.Max(Prizes),
			new GoldAward(1_000),
			ItemAward.Create(recipient => new BloodRuby(basePrice: 500), label: 6000042))); /* gem */
	}

	public static void GivePrize(PlayerEntity winner)
	{
		var result = Rewards.TryAward(winner, Id, source: "event:arena");

		if (result is RewardResult.Awarded)
			winner.SendMessage($"You've won {Rewards.GetCount(winner, Id)} of the arena's {Prizes} prizes.");
		else if (result is RewardResult.LimitReached)
			winner.SendMessage("You've already won every prize the arena has to give.");
		else if (result is RewardResult.NoRoom)
			winner.SendMessage("Your backpack is full. Make room for your prize, then ask the arena master for it.");
	}
}
```

The ruby needs a backpack slot, so a winner with a full backpack is told to make room. The arena master would then offer the prize in their menu, as the banker does above, to a winner who hasn't received it.

### A yearly event

No code gives the winter festival gift: staff hand it out during the festival with a command. The code only defines it:

```csharp
Rewards.Register(new RewardDefinition("og.winter-festival-2026", RewardScope.Account, RewardLimit.Unique,
	new ItemAward(typeof(ChristmasStarGem))));
```

A staff member types `award og.winter-festival-2026` and targets the character. Next year's festival adds a new reward, `og.winter-festival-2027`, and keeps this one, so the ledger still knows who received the 2026 gift.

### A marker other code checks

A reward with no awards gives nothing and sends no message. It only records that something happened, and other code can check it. Here, hearing the oracle's prophecy lets a character past the temple guard:

```csharp
Rewards.Register(new RewardDefinition("og.heard-the-oracle", RewardScope.Player, RewardLimit.Unique));
```

When the oracle speaks to the character:

```csharp
Rewards.TryAward(player, "og.heard-the-oracle", source: "og.oracle");
```

And at the guard:

```csharp
if (!Rewards.HasReceived(player, "og.heard-the-oracle"))
{
	SayTo(player, "None may pass who have not heard the oracle.");
	return;
}
```

Staff can see the marker with the `rewards` command, and take it back with `revoke` so the character has to hear the oracle again.

## Staff commands

Each command asks for a target: the character.

| Command | Who can use it | What it does |
| --- | --- | --- |
| `rewards` | Game masters | Lists the character's rewards and their account's: how many times each was given, how many were taken back, and the latest award, when, to whom and from what. A reward that's no longer in the code is marked "not registered". |
| `award <id>` | Administrators | Gives the reward to the character, as if they'd earned it, with the source `command`. |
| `revoke <id>` | Administrators | Takes back the latest award of the reward, and says what was taken back. |

Taking a reward back works from what the ledger recorded when it was given, so it works even after the reward was changed or removed from the code:

- **Gold** comes out of the character's bank, then out of their account's other characters, and never takes a balance below zero.
- **Items** are taken back wherever they are now, as long as they still exist. A stack loses at most the amount that was given.
- **Titles** are gone at once.
- Whoever loses gold or items is told, for example "500 gold is taken back from your bank." The staff member is told anything that couldn't be taken back, such as items the player has used up.
- The award stays in the ledger, marked as taken back. It no longer counts toward the limit, so a one-time reward can be given again.

## Before you open a pull request

- The id starts with `stormhalter.` or your segment's prefix, and isn't one that's been used before.
- The reward is registered once, from a `[ServerConfigure]` method.
- Its items fit in a backpack: no weapons (other than thrown ones), armor or robes.
- Rewards given at a moment that won't come again (a kill, a collection entry) give gold and titles, or the player can ask for them again.
- Build functions only build and set up their items.
- Every title has its text in `Enu.xml`.

## Messages players see

| Number | Text |
| --- | --- |
| 6700001 | You receive {0} gold. |
| 6700002 | You receive: {0}. |
| 6700003 | You receive: {0} ({1}). |
| 6700004 | You have earned the title "{0}". |
| 6700005 | {0} gold is taken back from your bank. |
| 6700006 | {0} is taken back. |
| 6700007 | {0} ({1}) is taken back. |
