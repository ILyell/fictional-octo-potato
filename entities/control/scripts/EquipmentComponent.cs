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
        LogService.Log(LogLevel.Info, $"EquipmentComponent _Ready start: {Name}", "EquipmentComponent");

        _character = GetParent<Character>();
        if (_character == null)
        {
            LogService.Log(LogLevel.Error, "EquipmentComponent parent Character not found", "EquipmentComponent");
        }
        else
        {
            LogService.Log(LogLevel.Debug, $"Resolved parent Character: {_character.Name}", "EquipmentComponent");
        }

        if (_equipment == null)
        {
            _equipment = new Equipment();
            LogService.Log(LogLevel.Debug, "Initialized new Equipment instance", "EquipmentComponent");
        }
        else
        {
            LogService.Log(LogLevel.Debug, "Using existing Equipment instance", "EquipmentComponent");
        }

        LogService.Log(LogLevel.Info, $"EquipmentComponent _Ready complete: {Name}", "EquipmentComponent");
    }

    public void SetEquipment(Equipment equipment)
    {
        _equipment = equipment ?? new Equipment();

        LogService.Log(
            equipment != null ? LogLevel.Info : LogLevel.Warning,
            equipment != null
                ? "SetEquipment applied provided Equipment instance"
                : "SetEquipment received null, created new Equipment instance",
            "EquipmentComponent");

        NotifyEquipmentChanged();
    }

    public InventoryItem GetEquipped(EquipmentSlot slot)
    {
        var item = _equipment.GetAtSlot(slot);

        LogService.Log(
            LogLevel.Debug,
            item != null
                ? $"GetEquiped slot={slot}, item={item.Item?.Name}"
                : $"GetEquiped slot={slot}, item=null",
            "EquipmentComponent");

        return item;
    }

    public bool CanEquip(InventoryItem item)
    {
        var result = item != null && item.IsEquipable;

        LogService.Log(
            result ? LogLevel.Debug : LogLevel.Warning,
            result
                ? $"CanEquip succeeded for item={item.Item?.Name}"
                : $"CanEquip failed for item={item?.Item?.Name}",
            "EquipmentComponent");

        return result;
    }

    public InventoryItem Equip(InventoryItem item)
    {
        if (!CanEquip(item))
        {
            LogService.Log(LogLevel.Warning, $"Equip rejected for item={item?.Item?.Name}", "EquipmentComponent");
            return null;
        }

        var slot = item.GetEquipmentSlot;
        var previous = _equipment.GetAtSlot(slot);

        _equipment.SetAtSlot(slot, item);

        LogService.Log(
            LogLevel.Info,
            previous != null
                ? $"Equipped item={item.Item?.Name} into slot={slot}, replaced={previous.Item?.Name}"
                : $"Equipped item={item.Item?.Name} into slot={slot}",
            "EquipmentComponent");

        NotifyEquipmentChanged();
        return previous;
    }

    public InventoryItem Unequip(EquipmentSlot slot)
    {
        var previous = _equipment.GetAtSlot(slot);

        if (previous == null)
        {
            LogService.Log(LogLevel.Warning, $"Unequip called on empty slot={slot}", "EquipmentComponent");
        }
        else
        {
            LogService.Log(LogLevel.Info, $"Unequipping item={previous.Item?.Name} from slot={slot}", "EquipmentComponent");
        }

        _equipment.SetAtSlot(slot, null);
        NotifyEquipmentChanged();
        return previous;
    }

    public bool MoveOrSwap(EquipmentSlot from, EquipmentSlot to)
    {
        if (from == to)
        {
            LogService.Log(LogLevel.Debug, $"MoveOrSwap ignored because from == to == {from}", "EquipmentComponent");
            return false;
        }

        var fromItem = _equipment.GetAtSlot(from);
        var toItem = _equipment.GetAtSlot(to);

        LogService.Log(
            LogLevel.Debug,
            $"MoveOrSwap from={from}, to={to}, fromItem={fromItem?.Item?.Name}, toItem={toItem?.Item?.Name}",
            "EquipmentComponent");

        if (fromItem == null && toItem == null)
        {
            LogService.Log(LogLevel.Warning, $"MoveOrSwap failed because both slots are empty. from={from}, to={to}", "EquipmentComponent");
            return false;
        }

        if (fromItem != null && fromItem.GetEquipmentSlot != to)
        {
            LogService.Log(
                LogLevel.Warning,
                $"MoveOrSwap failed: item={fromItem.Item?.Name} cannot move from {from} to {to}",
                "EquipmentComponent");
            return false;
        }

        if (toItem != null && toItem.GetEquipmentSlot != from)
        {
            LogService.Log(
                LogLevel.Warning,
                $"MoveOrSwap failed: item={toItem.Item?.Name} cannot move from {to} to {from}",
                "EquipmentComponent");
            return false;
        }

        _equipment.SetAtSlot(from, toItem);
        _equipment.SetAtSlot(to, fromItem);

        LogService.Log(
            LogLevel.Info,
            $"MoveOrSwap succeeded. from={from}, to={to}, newFrom={toItem?.Item?.Name}, newTo={fromItem?.Item?.Name}",
            "EquipmentComponent");

        NotifyEquipmentChanged();
        return true;
    }

    private void NotifyEquipmentChanged()
    {
        LogService.Log(
            LogLevel.Debug,
            _character != null
                ? $"NotifyEquipmentChanged for character={_character.Name}"
                : "NotifyEquipmentChanged with null character",
            "EquipmentComponent");

        EquipmentChanged?.Invoke(_character);
    }
}