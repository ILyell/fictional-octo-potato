using Godot;
using System;
using System.Collections.Generic;
public partial class EquipmentUi : NinePatchRect, IItemSlotHost
{
    [Export] public InvSlot HeadSlot;
    [Export] public InvSlot TorsoSlot;
    [Export] public InvSlot BeltSlot;
    [Export] public InvSlot NeckSlot;
    [Export] public InvSlot OffHandSlot;
    [Export] public InvSlot MainHandSlot;
    [Export] public InvSlot BootSlot;
    [Export] public InvSlot RingSlot1;
    [Export] public InvSlot RingSlot2;
    [Export] public InvSlot RingSlot3;
	[Export] public PartyManagmentUi _partyUi;

    private readonly HashSet<InvSlotButton> _activeButtons = new();
    private readonly Dictionary<EquipmentSlot, InvSlot> _slots = new();

    private Character _activeCharacter;
	public SlotHostType GetDragSourceType() => SlotHostType.Equipment;
	public bool CanAcceptDrop(int toIndex, Godot.Collections.Dictionary data)
	{
		if (_activeCharacter == null) return false;
		if (!data.ContainsKey("from") || !data.ContainsKey("source_type")) return false;

		int from = (int)data["from"];
		SlotHostType sourceType = (SlotHostType)(int)data["source_type"];

		if (sourceType == SlotHostType.Equipment)
			return from != toIndex;

		if (sourceType == SlotHostType.Inventory)
		{
			var item = _activeCharacter.GetInvItemAtIndex(from);
			if (item == null || !item.IsEquipable) return false;

			var targetSlot = IndexToSlot(toIndex);
			return item.EquipSlot == targetSlot;
		}

		return false;
	}
	public void HandleDrop(int toIndex, Godot.Collections.Dictionary data)
	{
		if (_activeCharacter == null || _partyUi == null) return;

		int from = (int)data["from"];
		SlotHostType sourceType = (SlotHostType)(int)data["source_type"];

		if (sourceType == SlotHostType.Equipment)
		{
			_activeCharacter.MoveOrSwapEquipment(IndexToSlot(from), IndexToSlot(toIndex));
			return;
		}

		if (sourceType == SlotHostType.Inventory)
		{
			_partyUi.HandleInventoryToEquipmentDrop(_activeCharacter, from, IndexToSlot(toIndex));
		}
	}
    public override void _Ready()
    {
        RegisterSlot(EquipmentSlot.Head, HeadSlot, 0);
        RegisterSlot(EquipmentSlot.Torso, TorsoSlot, 1);
        RegisterSlot(EquipmentSlot.Belt, BeltSlot, 2);
        RegisterSlot(EquipmentSlot.Neck, NeckSlot, 3);
        RegisterSlot(EquipmentSlot.OffHand, OffHandSlot, 4);
        RegisterSlot(EquipmentSlot.MainHand, MainHandSlot, 5);
        RegisterSlot(EquipmentSlot.Boots, BootSlot, 6);
        RegisterSlot(EquipmentSlot.Ring1, RingSlot1, 7);
        RegisterSlot(EquipmentSlot.Ring2, RingSlot2, 8);
        RegisterSlot(EquipmentSlot.Ring3, RingSlot3, 9);
    }

    private void RegisterSlot(EquipmentSlot slotType, InvSlot slot, int index)
    {
        if (slot == null)
        {
            GD.PushError($"Missing UI node for {slotType}");
            return;
        }

        _slots[slotType] = slot;
        slot.Index = index;

        if (slot.Button != null)
        {
            slot.Button.Index = index;
            slot.Button.SlotHost = this;
            _activeButtons.Add(slot.Button);
        }
    }

    public void SetActiveCharacter(Character character)
    {
        _activeCharacter = character;
		foreach (var kvp in _slots)
        {
            var item = _activeCharacter.GetEquiped(kvp.Key);
            kvp.Value.UpdateSlot(item);
        }
    }

    // public void RefreshEquipment(Character character)
    // {
    //     if (_activeCharacter == null) return;
	// 	if (character == null)
	// 	{
			
	// 	}

    // }

    public bool IsButtonActive(InvSlotButton b) => _activeButtons.Contains(b);

    public bool SlotHasItem(int index)
    {
        var item = GetItemDataAtIndex(index);
        return item != null;
    }

    public ItemData GetItemDataAtIndex(int index)
    {
        if (_activeCharacter == null) return null;

        var equipment = _activeCharacter.GetCompOrNull<EquipmentComponent>();
        if (equipment == null) return null;

        return _activeCharacter.GetEquiped(IndexToSlot(index));
    }

    public void DropFromPlayer(int index)
    {
        // if (_activeCharacter == null) return;
        // _activeCharacter.DropEquippedItem(IndexToSlot(index));
    }

    public void MoveOrSwap(int from, int to)
    {
        if (_activeCharacter == null) return;
        _activeCharacter.MoveOrSwapEquipment(IndexToSlot(from), IndexToSlot(to));
    }

    public EquipmentSlot IndexToSlot(int index)
    {
        return index switch
        {
            0 => EquipmentSlot.Head,
            1 => EquipmentSlot.Torso,
            2 => EquipmentSlot.Belt,
            3 => EquipmentSlot.Neck,
            4 => EquipmentSlot.OffHand,
            5 => EquipmentSlot.MainHand,
            6 => EquipmentSlot.Boots,
            7 => EquipmentSlot.Ring1,
            8 => EquipmentSlot.Ring2,
            9 => EquipmentSlot.Ring3,
            _ => throw new ArgumentOutOfRangeException(nameof(index))
        };
    }
}