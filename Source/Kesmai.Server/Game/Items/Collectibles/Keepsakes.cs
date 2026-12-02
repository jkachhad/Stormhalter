using System;
using System.Linq;
using Kesmai.Server.Engines.Collections;
using Kesmai.Server.Game;

namespace Kesmai.Server.Items;

/// <summary>
/// A keepsake: something one of a land's people lost, which players find on the creature that took it and keep in
/// their Keepsakes collection.
/// </summary>
/// <remarks>
/// Every keepsake class with a parameterless constructor is an entry, in any repository or segment and any namespace,
/// as the library's publications are. A keepsake sets its title, owner, icon, item name, quality and land in its
/// constructor. Players find it as a <see cref="Keepsake"/> item and add it by returning it to its owner
/// (<see cref="Humanoid.Keepsakes"/>).
/// </remarks>
public abstract class KeepsakeDefinition
{
	/// <summary>
	/// Gets the entry id, such as <c>og.kesmai-coin-pouch</c>. Start it with the repository that adds the keepsake and
	/// its land. Players' collections are saved by it, so it must never change.
	/// </summary>
	public string Id { get; }

	/// <summary>
	/// Gets the title, "Lost" and the thing, such as "Lost Coin Pouch". Messages put "The" before it.
	/// </summary>
	public string Title { get; protected set; }

	/// <summary>
	/// Gets who the keepsake belonged to, such as "Kesmai's banker". The collection shows it as the entry's owner.
	/// </summary>
	public string Owner { get; protected set; }

	public string Description { get; protected set; }

	/// <summary>
	/// Gets the item sprite, shown on the item and as the entry's icon.
	/// </summary>
	public int ItemId { get; protected set; }

	/// <summary>
	/// Gets the item's name in the game, one of the client's item names, such as 6000099 for "pouch".
	/// </summary>
	public int LabelNumber { get; protected set; }

	public ItemQuality Quality { get; protected set; } = ItemQuality.Common;

	/// <summary>
	/// Gets the land the keepsake is listed under, such as "Kesmai".
	/// </summary>
	public string Group { get; protected set; }

	/// <summary>
	/// Gets the place of the keepsake's land among the lands. Keepsakes of one land share it, and are listed by id.
	/// </summary>
	public int Order { get; protected set; }

	/// <summary>
	/// Gets what is said, one at random, when a player asks about the keepsake: where it went and what took it. Its owner
	/// offers "Gossip: Lost Coin Pouch" with them until the player brings the keepsake back, and so does anyone else
	/// given its <see cref="KeepsakeGossipInteraction"/>.
	/// </summary>
	public string[] Hints { get; protected set; }

	/// <summary>
	/// Gets what the owner says when a player returns the keepsake.
	/// </summary>
	public string Thanks { get; protected set; }

	/// <summary>
	/// Gets what the owner gives a player who returns the keepsake: it makes a new item for each return, from the owner.
	/// Leave it <c>null</c> to give thanks alone.
	/// </summary>
	/// <remarks>
	/// A segment can give one of its treasures with <c>hoard="true"</c>, whatever that treasure's chance to drop:
	/// <c>Reward = owner => Cache.globalAttributePotions.Construct(owner, null, false);</c>
	/// </remarks>
	public Func<MobileEntity, ItemEntity> Reward { get; protected set; }

	protected KeepsakeDefinition(string id)
	{
		Id = id;
	}

	/// <summary>
	/// Determines whether <paramref name="player"/>'s account has returned this keepsake, so it's in their Keepsakes
	/// collection.
	/// </summary>
	public bool IsReturnedBy(PlayerEntity player)
	{
		return CollectionRegistry.TryGetCollection(KeepsakeCollection.CollectionId, out var keepsakes)
			&& keepsakes.Contains(player, Id);
	}

	/// <summary>
	/// Finds the item for this keepsake that <paramref name="player"/> carries: in hand, worn, on the belt or in the
	/// backpack. Returns <c>null</c> if they carry none.
	/// </summary>
	public Keepsake FindCarriedBy(PlayerEntity player)
	{
		return player.GetItems().OfType<Keepsake>().FirstOrDefault(item => !item.Deleted && item.EntryId == Id);
	}
}

/// <summary>
/// Keepsakes: the things the people of each land lost, listed under their land.
/// </summary>
/// <remarks>
/// An entry for every <see cref="KeepsakeDefinition"/>. The collection is Hidden, so the keepsakes a player hasn't
/// found show as blank slots under their land.
/// </remarks>
public class KeepsakeCollection : ReflectionCollection<KeepsakeDefinition>
{
	public const string CollectionId = "stormhalter.keepsakes";

	/// <summary>
	/// The sprite and item name of a keepsake that sets none: a pouch. An item with sprite 0 disconnects the game client.
	/// </summary>
	public const int DefaultItemId = 391;
	public const int DefaultLabelNumber = 6000099;

	public KeepsakeCollection() : base(CollectionId)
	{
		Title = "Keepsakes";

		Scope = CollectionScope.Account;
		Visibility = CollectionVisibility.Hidden;
	}

	protected override CollectionEntry CreateEntry(KeepsakeDefinition keepsake)
	{
		if (String.IsNullOrEmpty(keepsake.Title) || keepsake.ItemId <= 0)
			Log.Warn($"Keepsake {keepsake.Id} ({keepsake.GetType().Name}) has no title or item id. Set Title and ItemId in its constructor.");

		var entry = new CollectionEntry(keepsake.Id)
		{
			Title = String.IsNullOrEmpty(keepsake.Title) ? keepsake.GetType().Name : keepsake.Title,
			Description = keepsake.Description ?? String.Empty,
			ItemId = (keepsake.ItemId > 0) ? keepsake.ItemId : DefaultItemId,
			Quality = keepsake.Quality ?? ItemQuality.Common,
			Group = keepsake.Group ?? String.Empty,
			Order = keepsake.Order,
		};

		if (!String.IsNullOrEmpty(keepsake.Owner))
			entry.Properties.Set("owner", keepsake.Owner);

		return entry;
	}
}
