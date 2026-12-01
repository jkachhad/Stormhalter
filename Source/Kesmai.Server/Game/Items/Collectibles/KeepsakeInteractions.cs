using System;
using System.Collections.Generic;
using Humanizer;
using Kesmai.Server.Engines.Collections;
using Kesmai.Server.Engines.Interactions;
using Kesmai.Server.Game;

namespace Kesmai.Server.Items;

/// <summary>
/// "Return Lost Coin Pouch" in the menu of a keepsake's owner, while the player carries the keepsake and their account
/// hasn't returned it. The owner takes the item back, the keepsake is added to the player's Keepsakes collection, and
/// the owner says the keepsake's <see cref="KeepsakeDefinition.Thanks"/> and gives its
/// <see cref="KeepsakeDefinition.Reward"/>, if it has one.
/// </summary>
public sealed class ReturnKeepsakeInteraction : InteractionEntry
{
	private static readonly Dictionary<string, ReturnKeepsakeInteraction> _instances = new Dictionary<string, ReturnKeepsakeInteraction>();

	/// <summary>
	/// Gets the keepsake this entry returns.
	/// </summary>
	public KeepsakeDefinition Keepsake { get; }

	/// <summary>
	/// Handing a keepsake back takes nothing from a counter, so a vendor takes it away from its counter too.
	/// </summary>
	public override bool RequiresCounter => false;

	private ReturnKeepsakeInteraction(KeepsakeDefinition keepsake) : base($"Return {keepsake.Title}", range: 2)
	{
		Keepsake = keepsake;
		Color = (keepsake.Quality ?? ItemQuality.Common).Color;
	}

	/// <summary>
	/// Gets the entry for <paramref name="keepsake"/>. Every owner of the same keepsake shares one.
	/// </summary>
	public static ReturnKeepsakeInteraction For(KeepsakeDefinition keepsake)
	{
		if (!_instances.TryGetValue(keepsake.Id, out var entry))
			_instances.Add(keepsake.Id, entry = new ReturnKeepsakeInteraction(keepsake));

		return entry;
	}

	/// <summary>
	/// Adds a return entry for each of <paramref name="keepsakes"/> that <paramref name="player"/> carries and hasn't
	/// returned. <see cref="Humanoid"/> does this for its <see cref="Humanoid.Keepsakes"/>; an owner that isn't a
	/// humanoid can call it from its own <c>GetInteractions</c>.
	/// </summary>
	public static void AddReturns(PlayerEntity player, IEnumerable<KeepsakeDefinition> keepsakes, List<InteractionEntry> entries)
	{
		foreach (var keepsake in keepsakes)
		{
			if (!keepsake.IsReturnedBy(player) && keepsake.FindCarriedBy(player) is not null)
				entries.Add(For(keepsake));
		}
	}

	/// <inheritdoc />
	public override void OnClick(PlayerEntity source, WorldEntity target)
	{
		if (source is null || target is not MobileEntity owner)
			return;

		var item = Keepsake.FindCarriedBy(source);

		if (item is null)
		{
			source.SendServerMessage($"You no longer have the {Keepsake.Title}.");
			return;
		}

		/* Adding it uses the item up, so the owner has it back. */
		if (item.AddTo(source) is not CollectionAddResult.Added)
			return;

		if (!String.IsNullOrEmpty(Keepsake.Thanks))
			owner.SayTo(source, Keepsake.Thanks);

		var reward = (Keepsake.Reward is not null) ? Keepsake.Reward(owner) : null;

		if (reward is null || reward.Deleted)
			return;

		var giver = String.IsNullOrEmpty(Keepsake.Owner) ? owner.Name : Keepsake.Owner;
		var hands = source.Hands;
		var slot = (hands is not null) ? hands.CheckHold(reward) : null;

		/* Into a free hand, such as the one that held the keepsake, or at the player's feet. DropToContainer sets it
		 * there itself when the player can't carry it. */
		if (slot.HasValue && reward.DropToContainer(hands, slot.Value))
		{
			source.SendServerMessage($"{giver} gives you {reward.Name.WithArticle()}.");
		}
		else
		{
			if (reward.Segment is null)
				reward.Move(source.Location, true, source.Segment);

			source.SendServerMessage($"{giver} sets {reward.Name.WithArticle()} at your feet.");
		}
	}
}

/// <summary>
/// "Gossip: Lost Coin Pouch": one of a keepsake's <see cref="KeepsakeDefinition.Hints"/> at random. A player sees it
/// until they bring the keepsake back: not while they carry it, and never once their account has returned it.
/// </summary>
/// <remarks>
/// A keepsake's owner offers it on its own (<see cref="Humanoid.Keepsakes"/>). Another humanoid who knows the story can
/// offer it too, through its <see cref="Humanoid.Gossips"/>:
/// <c>kobold.Gossips = [KeepsakeGossipInteraction.For(new LostSignetRing())];</c>
/// </remarks>
public sealed class KeepsakeGossipInteraction : GossipInteraction
{
	private static readonly Dictionary<string, KeepsakeGossipInteraction> _instances = new Dictionary<string, KeepsakeGossipInteraction>();

	/// <summary>
	/// Gets the keepsake this gossip is about.
	/// </summary>
	public KeepsakeDefinition Keepsake { get; }

	private KeepsakeGossipInteraction(KeepsakeDefinition keepsake)
		: base(keepsake.Title, (humanoid, player) => humanoid.SayTo(player, keepsake.Hints.Random()))
	{
		Keepsake = keepsake;
		Color = (keepsake.Quality ?? ItemQuality.Common).Color;
	}

	/// <summary>
	/// Gets the gossip for <paramref name="keepsake"/>. Every humanoid with the same keepsake's gossip shares one.
	/// </summary>
	public static KeepsakeGossipInteraction For(KeepsakeDefinition keepsake)
	{
		if (!_instances.TryGetValue(keepsake.Id, out var entry))
			_instances.Add(keepsake.Id, entry = new KeepsakeGossipInteraction(keepsake));

		return entry;
	}

	/// <inheritdoc />
	public override bool IsShownTo(PlayerEntity player)
	{
		return Keepsake.Hints is { Length: > 0 } && !Keepsake.IsReturnedBy(player) && Keepsake.FindCarriedBy(player) is null;
	}
}
