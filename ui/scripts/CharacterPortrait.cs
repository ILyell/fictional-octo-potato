using Godot;
using System;

public partial class CharacterPortrait : SubViewportContainer
{
	[Export] public AnimatedSprite2D Sprite;

    public void SetCharacter(Character character)
    {
        Sprite.SpriteFrames = character.GetSpriteFrames();
		FitSprite();
		Sprite.Position = Size / 2;
		Sprite.Centered = true;
        Sprite.Play("idle");
    }
	private void FitSprite()
	{
		var tex = Sprite.SpriteFrames.GetFrameTexture("idle", 0);
		if (tex == null)
			return;

		Vector2 targetSize = Size;
		Vector2 spriteSize = tex.GetSize();

		Sprite.Scale = new Vector2(
			targetSize.X / spriteSize.X,
			targetSize.Y / spriteSize.Y
		);
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
