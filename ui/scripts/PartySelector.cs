using Godot;


public partial class PartySelector : TextureButton
{
    [Export] private TextureRect Portrait;

    public void SetButtonPortrait(Texture2D texture)
    {
        Portrait.Texture = texture;
    }
}
