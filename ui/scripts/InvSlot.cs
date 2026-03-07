using Godot;
using System;

public partial class InvSlot : PanelContainer
{
	[Export] public InvSlotButton Button;    
    [Export] public TextureRect ItemDisplay;

    [Export] public Texture2D SlotBackgroud;
    [Export] public Texture2D SlotHovered;

    public int Index { get; set; }
	public IItemSlotHost SlotHost { get; set; }
	public override void _Ready()
	{	
		Button.Index = Index;
    	Button.SlotHost = SlotHost;
		Button.TextureNormal = SlotBackgroud;
		Button.TextureHover  = SlotHovered;
		ApplyButtonTextures();
	}

	public void ApplyButtonTextures()
    {
        if (Button == null) return;
        if (SlotBackgroud != null) Button.TextureNormal = SlotBackgroud;
        if (SlotHovered != null) Button.TextureHover = SlotHovered;
    }

	
    public void UpdateSlot(ItemData item)
    {
        if (ItemDisplay == null) return;

        if (item == null)
        {
            ItemDisplay.Visible = false;
            ItemDisplay.Texture = null;
        }
        else
        {
            ItemDisplay.Visible = true;
            ItemDisplay.Texture = item.InvDisplay;
        }
    }
	
    public override void _PhysicsProcess(double delta)
    {

    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}
}
