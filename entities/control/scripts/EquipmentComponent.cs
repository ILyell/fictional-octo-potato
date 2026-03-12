using Godot;
using System;

public partial class EquipmentComponent : GameComponent
{
	public event Action<Character> EquipmentChanged;
	private Equipment _equipment;
	private Character _character;
	public Equipment Equipment => _equipment;

	public override void _Ready()
	{
		_character = GetParent<Character>();

		if (_equipment == null)
		{
			_equipment = new Equipment();
		}
	}

	public void SetEquipment(Equipment equipment)
	{
		_equipment = equipment ?? new Equipment();
		NotifyEquipmentChanged();
	}

	public InventoryItem GetEquiped(EquipmentSlot slot)
	{
		return _equipment.GetAtSlot(slot);
	}

	public bool CanEquip(InventoryItem item)
	{
		return item != null && item.IsEquipable;
	}

	public InventoryItem Equip(InventoryItem item)
	{
		if (!CanEquip(item))
			return null;
		
		var slot = item.GetEquipmentSlot;
		var previous = _equipment.GetAtSlot(slot);
		_equipment.SetAtSlot(slot, item);
		NotifyEquipmentChanged();
		return previous;
	}

	public InventoryItem Unequip(EquipmentSlot slot)
	{
		var previous = _equipment.GetAtSlot(slot);
		_equipment.SetAtSlot(slot, null);
		NotifyEquipmentChanged();
		return previous;
	}
	public bool MoveOrSwap(EquipmentSlot from, EquipmentSlot to)
	{
		if (from == to)
			return false;

		var fromItem = _equipment.GetAtSlot(from);
		var toItem = _equipment.GetAtSlot(to);

		// Nothing to move
		if (fromItem == null && toItem == null)
			return false;

		// If an item exists, it must be valid for the destination slot
		if (fromItem != null && fromItem.GetEquipmentSlot != to)
			return false;

		if (toItem != null && toItem.GetEquipmentSlot != from)
			return false;

		_equipment.SetAtSlot(from, toItem);
		_equipment.SetAtSlot(to, fromItem);

		NotifyEquipmentChanged();
		return true;
}
	private void NotifyEquipmentChanged()
	{
		EquipmentChanged?.Invoke(_character);
	}
}
