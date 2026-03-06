using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class InventoryUi : Control
{
	[Export] public GridContainer Grid;
    [Export] public HealthBar HealthBar;
    [Export] public Control Background;              // PanelContainer or NinePatchRect
    [Export] public PackedScene InvSlotScene;
    [Export] public int Columns = 4;
    [Export] public Vector2I SlotPx = new Vector2I(38, 38);
    [Export] public int PaddingPx = 8;

    // Atlas containing your 3x3 slot tiles (114x114 if 3*38)
    [Export] public Texture2D SlotAtlas;
    [Export] public Texture2D SlotAtlasHover; 
    [Export] public TextureButton Portrait1;
    [Export] public TextureButton Portrait2;
    [Export] public TextureButton Portrait3;
    [Export] public TextureButton Portrait4;      

    private List<InvSlot> _activeSlots = new();
    private readonly System.Collections.Generic.Dictionary<ulong, SlotCache> _slotsByCharacter = new();
    private sealed class SlotCache
    {
        public int Capacity;
        public Inventory Inventory;
        public List<InvSlot> Slots = new();
    }
    private ButtonGroup _portraitGroup = new ButtonGroup(); 
    private Texture2D[] _slotFrame;                  // 9 textures
    private Texture2D[] _slotFrameHover;           
    private Array<Character> PartyNodes = new();
    // private InventoryComponent currentInventory;
    private readonly System.Collections.Generic.Dictionary<Character, Action<ulong, Inventory>> _invChangedHandlers = new();
    private readonly System.Collections.Generic.Dictionary<Character, InventoryComponent> _inventoriesByCharacter = new();
    private readonly HashSet<InvSlotButton> _activeButtons = new();
    public bool IsButtonActive(InvSlotButton b) => _activeButtons.Contains(b);
    private int _activePartyIndex = 0;
    private Character _activeCharacter;
    private InventoryComponent currentInventory;
	public Array<InvSlot> slots = new();
	private bool isOpen = false;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BuildFrames();
		Close();
        
        var partyController = GetNodeOrNull<PartyController>("/root/world/PartyController");
        if (partyController == null)
        {
            GD.PushError("PartyController not found at /root/world/PartyController");
            return;
        }
        partyController.PartyNodesChanged += OnPartyNodesChanged;

        Portrait1.ButtonGroup = _portraitGroup;
        Portrait2.ButtonGroup = _portraitGroup;
        Portrait3.ButtonGroup = _portraitGroup;
        Portrait4.ButtonGroup = _portraitGroup;
        Portrait1.Pressed += () => SetActivePartyMember(0);
        Portrait2.Pressed += () => SetActivePartyMember(1);
        Portrait3.Pressed += () => SetActivePartyMember(2);
        Portrait4.Pressed += () => SetActivePartyMember(3);
        OnPartyNodesChanged(partyController.GetActiveCharacters());
        SetActivePartyMember(1);
	}

    public void SetHeath(Character character)
    {
        var currentHealth = character.Data.Stats.CurrentHealth;
        var maxHealth = character.Data.Stats.HealthMax;
        HealthBar.SetHealth(currentHealth, maxHealth);
    }

    public void OnPartyNodesChanged(Array<Character> partyNodes)
    {
        UnbindAllInventories();
        PartyNodes = partyNodes;

        foreach (var ch in PartyNodes)
        {
            if (ch == null) continue;

            var inv = ch.GetCompOrNull<InventoryComponent>();
            if (inv == null) continue;

            _inventoriesByCharacter[ch] = inv;

            ulong id = ch.GetInstanceId();
            Action<ulong, Inventory> handler = (changedId, inventory) =>
            {
                // If your InventoryComponent uses _characterId, changedId should match id.
                // But to be safe you can ignore changedId and use `id`:
                OnInventoryChanged(id, inventory);
            };

            _invChangedHandlers[ch] = handler;
            inv.InventoryChanged += handler;
        }
    }

    private void UnbindAllInventories()
    {
        foreach (var kv in _invChangedHandlers)
        {
            var ch = kv.Key;
            var handler = kv.Value;

            if (ch != null && _inventoriesByCharacter.TryGetValue(ch, out var inv) && inv != null)
                inv.InventoryChanged -= handler;
        }

        _invChangedHandlers.Clear();
        _inventoriesByCharacter.Clear();
    }

    public void SetActivePartyMember(int index)
    {
        if (PartyNodes == null || PartyNodes.Count == 0) return;

        _activePartyIndex = Mathf.Clamp(index, 0, PartyNodes.Count - 1);
        _activeCharacter = PartyNodes[_activePartyIndex];

        currentInventory = _activeCharacter?.GetCompOrNull<InventoryComponent>();
        if (currentInventory == null) return;

        SetHeath(_activeCharacter);

        ulong id = _activeCharacter.GetInstanceId();
        var inventory = currentInventory.Inventory; // assuming you expose Inventory

        // Ensure cache exists
        if (!_slotsByCharacter.TryGetValue(id, out var cache))
        {
            cache = new SlotCache();
            _slotsByCharacter[id] = cache;
        }

        bool needRebuild = cache.Slots.Count != inventory.Capacity || cache.Capacity != inventory.Capacity;
        cache.Capacity = inventory.Capacity;
        cache.Inventory = inventory;

        if (needRebuild)
        {
            foreach (var old in cache.Slots)
                if (GodotObject.IsInstanceValid(old)) old.QueueFree();

            cache.Slots = BuildInventory(inventory);
        }

        ShowSlots(cache.Slots);

        for (int i = 0; i < inventory.Capacity; i++)
            cache.Slots[i].UpdateSlot(inventory.GetAtIndex(i));
    }
    private void OnInventoryChanged(ulong characterId, Inventory inventory)
    {
        if (!_slotsByCharacter.TryGetValue(characterId, out var cache))
        {
            cache = new SlotCache();
            _slotsByCharacter[characterId] = cache;
        }

        // Only rebuild slot nodes if capacity changed; otherwise just update icons.
        bool needRebuild = cache.Slots.Count != inventory.Capacity || cache.Capacity != inventory.Capacity;

        cache.Capacity = inventory.Capacity;
        cache.Inventory = inventory;

        if (needRebuild)
        {
            foreach (var old in cache.Slots)
                if (GodotObject.IsInstanceValid(old)) old.QueueFree();

            cache.Slots = BuildInventory(inventory);
        }

        // If active, update UI
        if (_activeCharacter != null && _activeCharacter.GetInstanceId() == characterId)
        {
            ShowSlots(cache.Slots);

            // Update each slot from the Inventory passed in (NOT currentInventory)
            for (int i = 0; i < inventory.Capacity; i++)
                cache.Slots[i].UpdateSlot(inventory.GetAtIndex(i));
        }
    }
	public void UpdateSlot(ItemData item, int index)
	{
		var slot = slots.FirstOrDefault(s => s.Index == index);
		slot.UpdateSlot(item);
	}

	public bool SlotHasItem(int index)
	{
		var item = currentInventory.GetItemAtIndex(index);
		if (item != null) return true;
		return false;
	}

    public void DropFromPlayer(int index)
    {
        currentInventory.DropFromPlayer(index);
    }

	public ItemData GetItemDataAtIndex(int index)
	{
		return currentInventory.GetItemAtIndex(index);
	}

    private void OnSlotChanged(int index)
    {
        UpdateSlot(currentInventory.GetItemAtIndex(index), index);
    }
	private void Close()
	{
		GetTree().Paused = false;
		Visible = false;
		isOpen = false;
	}

	private void Open()
	{
		GetTree().Paused = true;
		Visible = true;
		isOpen = true;
	}

	public void MoveOrSwap(int from, int to)
	{
		currentInventory.Swap(from, to);
        // var newFrom = currentInventory.GetItemAtIndex(from);
        // var newTo = currentInventory.GetItemAtIndex(to);
        // UpdateSlot(newFrom, from);
        // UpdateSlot(newTo, to);
	}

	public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("inv"))
		{
			if (isOpen)
			{
				Close();
			}
			else
			{
				Open();
			}
		}
    }

    private void ShowSlots(List<InvSlot> slotsToShow)
    {
        _activeButtons.Clear();

        foreach (Node child in Grid.GetChildren())
            Grid.RemoveChild(child);

        foreach (var slot in slotsToShow)
        {
            if (!GodotObject.IsInstanceValid(slot)) continue;

            if (slot.GetParent() is Node p)
                p.RemoveChild(slot);

            Grid.AddChild(slot);

            if (slot.Button != null) // whatever your reference is
                _activeButtons.Add(slot.Button);
        }
    }

    public void RemoveCharacter(Character character)
    {
        var id = character.GetInstanceId();
        if (_slotsByCharacter.TryGetValue(id, out var cache))
        {
            foreach (var slot in cache.Slots)
                slot.QueueFree();

            _slotsByCharacter.Remove(id);
        }
    }
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    // Slot Building Logic
    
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

        var capacity = Mathf.Max(1, inventory.Capacity);
        int cols = Mathf.Max(1, Columns);
        int rows = (int)Math.Ceiling(inventory.Capacity / (double)cols);

        // 1) configure grid
        Grid.Columns = cols;

        // IMPORTANT: make tiles touch
        Grid.AddThemeConstantOverride("h_separation", 0);
        Grid.AddThemeConstantOverride("v_separation", 0);

        // 2) size grid + background
        Vector2 gridSize = new Vector2(cols * SlotPx.X, rows * SlotPx.Y);
        Grid.CustomMinimumSize = gridSize;

        // background gets padding around grid
        Background.CustomMinimumSize = gridSize + new Vector2(PaddingPx * 2, PaddingPx * 2);

        // 3) clear old slots
        // foreach (Node child in Grid.GetChildren())
        //     child.QueueFree();

        var list = new List<InvSlot>(capacity);

        // 4) add slots
        for (int i = 0; i < capacity; i++)
        {
            int x = i % cols;
            int y = i / cols;

            var slot = InvSlotScene.Instantiate<InvSlot>();

            slot.Index = i;
            slot.CustomMinimumSize = (Vector2)SlotPx;
            slot.Ui = this;
            // 5) pick correct frame based on slot location in the rectangle
            int frameIndex = FrameIndexForCell(x, y, cols, rows);

            slot.SlotBackgroud = _slotFrame[frameIndex];
            slot.SlotHovered  = _slotFrameHover != null ? _slotFrameHover[frameIndex] : _slotFrame[frameIndex];

            // Ensure the slot applies textures (either call a method, or it applies in _Ready)
            slot.ApplyButtonTextures();
            var item = inventory.GetAtIndex(i);
            slot.UpdateSlot(item);
            list.Add(slot);
        }
        return list;
    }


    private int FrameIndexForCell(int x, int y, int cols, int rows)
    {
        bool left   = x == 0;
        bool right  = x == cols - 1;
        bool top    = y == 0;
        bool bottom = y == rows - 1;

        if (left && top) return 0;       // TL
        if (top && right) return 2;      // TR
        if (left && bottom) return 6;    // BL
        if (right && bottom) return 8;   // BR
        if (top) return 1;               // T
        if (bottom) return 7;            // B
        if (left) return 3;              // L
        if (right) return 5;             // R
        return 4;                        // C
    }
}
