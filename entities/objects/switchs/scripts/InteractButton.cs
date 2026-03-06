using Godot;
using System.Threading.Tasks;

public partial class InteractButton : StaticBody2D
{
	[Export] public bool OneShot = false;
	[Export] public Light2D Lights;
	[Export] public StaticBody2D Object; 
	// [Export] public Label InteractLabel;
	[Export] public AnimatedSprite2D Sprite;
	[Export] public string UsageNote;
	[Export] public Interactable interactable;

	private bool _isOn = false;

	public override void _Ready()
	{
		interactable.OnInteractAsync = onInteract;
		if (Sprite == null) return;
    	Sprite.AnimationFinished += OnAnimFinished;
		interactable.InteractName = UsageNote;
	}

	private Task onInteract(Node charater = null)
	{	
		UpdateVisual();
		_isOn = !_isOn;
		if (Lights != null)
		{
			Lights.Enabled = _isOn;
		}
		if ((Object != null) && (Object is InteractableDoor door))
		{
			door.Interact();
		}

		return Task.CompletedTask;
	}

	private void UpdateVisual()
	{
		if (Sprite == null) return;

		var anim = _isOn ? "on" : "off";
		Sprite.Play(anim);

		var callable = Callable.From(OnAnimFinished);

		if (Sprite.IsConnected(AnimatedSprite2D.SignalName.AnimationFinished, callable))
			Sprite.Disconnect(AnimatedSprite2D.SignalName.AnimationFinished, callable);

		Sprite.Connect(AnimatedSprite2D.SignalName.AnimationFinished, callable);
	}

	private void OnAnimFinished()
	{
	if (Sprite == null || Sprite.SpriteFrames == null) return;

	var anim = Sprite.Animation; 
	int last = Sprite.SpriteFrames.GetFrameCount(anim) - 1;

	Sprite.Stop();
	Sprite.Frame = last;
	}
	public override void _Process(double delta)
	{
	}
}
