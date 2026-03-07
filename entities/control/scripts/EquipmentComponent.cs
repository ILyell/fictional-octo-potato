using Godot;
using System;

public partial class EquipmentComponent : GameComponent
{
	public event Action<Character> EquipmentChanged;
	private Equipment _equipment;
	private Character _character;
	private ulong _characterId;

	public Equipment Equipment => _equipment;

	public override void _Ready()
	{
		_character = GetParent<Character>();
		_characterId = _character.GetInstanceId();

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

	public ItemData GetEquiped(EquipmentSlot slot)
	{
		return _equipment.Get(slot);
	}

	public bool CanEquip(ItemData item)
	{
		return item != null && item.IsEquipable;
	}

	public ItemData Equip(ItemData item)
	{
		if (!CanEquip(item))
			return null;
		
		var slot = item.EquipSlot;
		var previous = _equipment.Get(slot);
		_equipment.Set(slot, item);
		NotifyEquipmentChanged();
		return previous;
	}

	public ItemData Unequip(EquipmentSlot slot)
	{
		var previous = _equipment.Get(slot);
		_equipment.Set(slot, null);
		NotifyEquipmentChanged();
		return previous;
	}
	public bool MoveOrSwap(EquipmentSlot from, EquipmentSlot to)
	{
		if (from == to)
			return false;

		var fromItem = _equipment.Get(from);
		var toItem = _equipment.Get(to);

		// Nothing to move
		if (fromItem == null && toItem == null)
			return false;

		// If an item exists, it must be valid for the destination slot
		if (fromItem != null && fromItem.EquipSlot != to)
			return false;

		if (toItem != null && toItem.EquipSlot != from)
			return false;

		_equipment.Set(from, toItem);
		_equipment.Set(to, fromItem);

		NotifyEquipmentChanged();
		return true;
}
	private void NotifyEquipmentChanged()
	{
		EquipmentChanged?.Invoke(_character);
	}
}
