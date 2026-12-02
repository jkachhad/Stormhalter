using System;
using System.Collections.Generic;
using Kesmai.Server.Game;
using Kesmai.Server.Network;

namespace Kesmai.Server.Items;

/// <summary>
/// A keepsake's item. Players return it to the keepsake's owner, who takes it back and adds the keepsake to their
/// Keepsakes collection (<see cref="ReturnKeepsakeInteraction"/>). Using it in hand only says whose it is.
/// </summary>
/// <remarks>
/// It shows its keepsake's sprite and item name, so one item covers every keepsake. Staff can create one with
/// <c>add Keepsake og.kesmai-coin-pouch</c>, where <c>og.kesmai-coin-pouch</c> is the keepsake's id.
/// </remarks>
public class Keepsake : CollectibleItem
{
	/// <inheritdoc />
	public override string CollectionId => KeepsakeCollection.CollectionId;

	/// <summary>
	/// Gets the keepsake this item adds, or <c>null</c>.
	/// </summary>
	public KeepsakeDefinition Definition
	{
		get
		{
			if (Collection is KeepsakeCollection keepsakes && keepsakes.TryGetInstance(EntryId, out var keepsake))
				return keepsake;

			return null;
		}
	}

	/// <inheritdoc />
	public override int LabelNumber
	{
		get
		{
			var keepsake = Definition;

			if (keepsake is not null && keepsake.LabelNumber > 0)
				return keepsake.LabelNumber;

			return KeepsakeCollection.DefaultLabelNumber;
		}
	}

	/// <inheritdoc />
	/// <remarks>Its name and story show to anyone, as a library book's do, so there's nothing to identify.</remarks>
	public override bool RequiresIdentification => false;

	/// <inheritdoc />
	public override int Weight => 2;

	/// <inheritdoc />
	public override int Category => ItemCategory.Miscellaneous.Id;

	public Keepsake(string entryId) : base(KeepsakeCollection.DefaultItemId, entryId)
	{
	}

	public Keepsake(Serial serial) : base(serial)
	{
	}

	/// <inheritdoc />
	/// <remarks>Adds whose it is after its story.</remarks>
	public override void GetDescription(List<LocalizationEntry> entries)
	{
		base.GetDescription(entries);

		var keepsake = Definition;

		if (keepsake is not null && !String.IsNullOrEmpty(keepsake.Owner))
			entries.Add(new LocalizationEntry($"It belongs to {GetOwner(keepsake)}."));
	}

	/// <inheritdoc />
	/// <remarks>
	/// A keepsake is added by returning it to its owner, so using it only says whose it is, instead of adding it as other
	/// collectible items do.
	/// </remarks>
	public override bool HandleInteraction(MobileEntity entity, ActionType action)
	{
		if (action != ActionType.Use || entity is not PlayerEntity player)
			return base.HandleInteraction(entity, action);

		var keepsake = Definition;

		if (keepsake is null)
			player.SendServerMessage("Nothing happens.");
		else if (keepsake.IsReturnedBy(player))
			player.SendServerMessage($"You have already returned the {keepsake.Title}.");
		else if (String.IsNullOrEmpty(keepsake.Owner))
			player.SendServerMessage($"Return the {keepsake.Title} to its owner.");
		else
			player.SendServerMessage($"The {keepsake.Title} belongs to {GetOwner(keepsake)}. Return it to them.");

		return true;
	}

	/// <summary>
	/// Gets the owner for the middle of a sentence: "The kobold king" becomes "the kobold king".
	/// </summary>
	private static string GetOwner(KeepsakeDefinition keepsake)
	{
		var owner = keepsake.Owner;

		return owner.StartsWith("The ", StringComparison.Ordinal) ? $"the {owner[4..]}" : owner;
	}
}
