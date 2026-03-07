using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class InventoryUi : Control, IItemSlotHost
{
    [Export] public GridContainer Grid;
    [Export] public Control Background;
    [Export] public PackedScene InvSlotScene;
    [Export] public int Columns = 4;
    [Export] public Vector2I SlotPx = new Vector2I(38, 38);
    [Export] public int PaddingPx = 8;
    [Export] public PartyManagmentUi _partyUi;
    [Export] public Texture2D SlotAtlas;
    [Export] public Texture2D SlotAtlasHover;

    private sealed class SlotCache
    {
        public int Capacity;
        public Inventory Inventory;
        public List<InvSlot> Slots = new();
    }

    private readonly Dictionary<Character, SlotCache> _slotsByCharacter = new();

    private Texture2D[] _slotFrame;
    private Texture2D[] _slotFrameHover;
    private Character _activeCharacter;
    private readonly HashSet<InvSlotButton> _activeButtons = new();
    public bool IsButtonActive(InvSlotButton b) => _activeButtons.Contains(b);
    public SlotHostType GetDragSourceType() => SlotHostType.Inventory;
    public bool CanAcceptDrop(int toIndex, Godot.Collections.Dictionary data)
    {
        if (_activeCharacter == null) return false;
        if (!data.ContainsKey("from") || !data.ContainsKey("source_type")) return false;

		int from = (int)data["from"];
		SlotHostType sourceType = (SlotHostType)(int)data["source_type"];

        if (sourceType == SlotHostType.Inventory)
            return from != toIndex;

        if (sourceType == SlotHostType.Equipment)
            return true;

        return false;
    }
    public void HandleDrop(int toIndex, Godot.Collections.Dictionary data)
    {
        if (_activeCharacter == null || _partyUi == null) return;

		int from = (int)data["from"];
		SlotHostType sourceType = (SlotHostType)(int)data["source_type"];

        if (sourceType == SlotHostType.Inventory)
        {
            _activeCharacter.MoveOrSwapInventory(from, toIndex);
            return;
        }

        if (sourceType == SlotHostType.Equipment)
        {
            _partyUi.HandleEquipmentToInventoryDrop(_activeCharacter, from, toIndex);
        }
    }
    public void SetActiveCharacter(Character character) {
            _activeCharacter = character;
            RefreshInventory(character);
            ShowSlots();
    }
    public bool SlotHasItem(int index)
    {
        return _activeCharacter.GetInvItemAtIndex(index) != null;
    }

    public ItemData GetItemDataAtIndex(int index)
    {
        return _activeCharacter.GetInvItemAtIndex(index);
    }
    public void DropFromPlayer(int index)
    {
        _activeCharacter.DropFromCharacterInventory(index);
    }

    public void MoveOrSwap(int from, int to)
    {
        _activeCharacter.MoveOrSwapInventory(from, to);
    }
    public override void _Ready()
    {
        BuildFrames();
    }

    public void RefreshInventory(Character character)
    {

        if (!_slotsByCharacter.TryGetValue(character, out var cache))
        {
            cache = new SlotCache();
            _slotsByCharacter[character] = cache;
        }
        var inventory = character.GetCharacterInventory();
        bool needRebuild = cache.Slots.Count != inventory.Capacity || cache.Capacity != inventory.Capacity;

        cache.Capacity = inventory.Capacity;
        cache.Inventory = inventory;

        if (needRebuild)
        {
            foreach (var old in cache.Slots)
                if (GodotObject.IsInstanceValid(old))
                    old.QueueFree();

            cache.Slots = BuildInventory(inventory);
        }

        for (int i = 0; i < inventory.Capacity; i++)
            cache.Slots[i].UpdateSlot(inventory.GetAtIndex(i));
    }

    private void ShowSlots()
    {
        _activeButtons.Clear();

        foreach (Node child in Grid.GetChildren())
            Grid.RemoveChild(child);
        var slotsToShow = _slotsByCharacter[_activeCharacter];
        foreach (var slot in slotsToShow.Slots)
        {
            if (!GodotObject.IsInstanceValid(slot)) continue;

            if (slot.GetParent() is Node p)
                p.RemoveChild(slot);

            Grid.AddChild(slot);

            if (slot.Button != null)
                _activeButtons.Add(slot.Button);
        }
    }

    private Texture2D[] BuildNineFromAtlas(Texture2D atlas)
    {
        var nine = new Texture2D[9];
        int i = 0;

        for (int y = 0; y < 3; y++)
        for (int x = 0; x < 3; x++)
        {
            var at = new AtlasTexture
            {
                Atlas = atlas,
                Region = new Rect2(x * SlotPx.X, y * SlotPx.Y, SlotPx.X, SlotPx.Y)
            };
            nine[i++] = at;
        }

        return nine;
    }

    private void BuildFrames()
    {
        _slotFrame = BuildNineFromAtlas(SlotAtlas);
        _slotFrameHover = SlotAtlasHover != null
            ? BuildNineFromAtlas(SlotAtlasHover)
            : null;
    }

    public List<InvSlot> BuildInventory(Inventory inventory)
    {
        if (Grid == null || Background == null || InvSlotScene == null)
        {
            GD.PushError("InventoryUi missing Grid/Background/InvSlotScene exports.");
            return new List<InvSlot>();
        }

        int capacity = Mathf.Max(1, inventory.Capacity);
        int cols = Mathf.Max(1, Columns);
        int rows = (int)Math.Ceiling(inventory.Capacity / (double)cols);

        Grid.Columns = cols;
        Grid.AddThemeConstantOverride("h_separation", 0);
        Grid.AddThemeConstantOverride("v_separation", 0);

        Vector2 gridSize = new Vector2(cols * SlotPx.X, rows * SlotPx.Y);
        Grid.CustomMinimumSize = gridSize;
        Background.CustomMinimumSize = gridSize + new Vector2(PaddingPx * 2, PaddingPx * 2);

        var list = new List<InvSlot>(capacity);

        for (int i = 0; i < capacity; i++)
        {
            int x = i % cols;
            int y = i / cols;

            var slot = InvSlotScene.Instantiate<InvSlot>();
            slot.Index = i;
            slot.CustomMinimumSize = (Vector2)SlotPx;
            slot.SlotHost = this;

            int frameIndex = FrameIndexForCell(x, y, cols, rows);
            slot.SlotBackgroud = _slotFrame[frameIndex];
            slot.SlotHovered = _slotFrameHover != null ? _slotFrameHover[frameIndex] : _slotFrame[frameIndex];

            slot.ApplyButtonTextures();
            slot.UpdateSlot(inventory.GetAtIndex(i));

            list.Add(slot);
        }

        return list;
    }

    private int FrameIndexForCell(int x, int y, int cols, int rows)
    {
        bool left = x == 0;
        bool right = x == cols - 1;
        bool top = y == 0;
        bool bottom = y == rows - 1;

        if (left && top) return 0;
        if (top && right) return 2;
        if (left && bottom) return 6;
        if (right && bottom) return 8;
        if (top) return 1;
        if (bottom) return 7;
        if (left) return 3;
        if (right) return 5;
        return 4;
    }
}