using Godot;
using System;
using System.Collections.Generic;
public partial class EquipmentUi : NinePatchRect
{

    public event Action<DragContext, ItemDestination> EventTryMoveItem;
    [Export] public InventorySlot HeadSlot;
    [Export] public InventorySlot TorsoSlot;
    [Export] public InventorySlot BeltSlot;
    [Export] public InventorySlot NeckSlot;
    [Export] public InventorySlot OffHandSlot;
    [Export] public InventorySlot MainHandSlot;
    [Export] public InventorySlot BootSlot;
    [Export] public InventorySlot RingSlot1;
    [Export] public InventorySlot RingSlot2;
    [Export] public InventorySlot RingSlot3;
	[Export] public PartyManagmentUi _partyUi;
    private readonly Dictionary<EquipmentSlot, InventorySlot> _slots = new();
    private Character _activeCharacter;

    public override void _Ready()
    {
        RegisterSlot(EquipmentSlot.Head, HeadSlot);
        RegisterSlot(EquipmentSlot.Torso, TorsoSlot);
        RegisterSlot(EquipmentSlot.Belt, BeltSlot);
        RegisterSlot(EquipmentSlot.Neck, NeckSlot);
        RegisterSlot(EquipmentSlot.OffHand, OffHandSlot);
        RegisterSlot(EquipmentSlot.MainHand, MainHandSlot);
        RegisterSlot(EquipmentSlot.Boots, BootSlot);
        RegisterSlot(EquipmentSlot.Ring1, RingSlot1);
        RegisterSlot(EquipmentSlot.Ring2, RingSlot2);
        RegisterSlot(EquipmentSlot.Ring3, RingSlot3);
        MouseFilter = Control.MouseFilterEnum.Stop;
    }
    private void TryMoveItem(DragContext dragContext, ItemDestination destination)
    {
        EventTryMoveItem?.Invoke(dragContext, destination);
    }
    private void RegisterSlot(EquipmentSlot slotType, InventorySlot slot)
    {
        if (slot == null)
        {
            GD.PushError($"Missing UI node for {slotType}");
            return;
        }

        _slots[slotType] = slot;
        slot.EventTryMoveItem += TryMoveItem;
    }

    public void SetActiveCharacter(Character character)
    {
        _activeCharacter = character;
        Refresh();
    }

    public void Refresh()
    {
        foreach (var kv in _slots)
        {
            var item = _activeCharacter.GetEquiped(kv.Key);
            _slots[kv.Key].UpdateItem(item);

        }
    }
}