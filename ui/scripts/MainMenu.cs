using Godot;
using Godot.Collections;


public partial class MainMenu : MarginContainer
{
	[Export] public PackedScene LoadingScreenScene;
	[Export] public PackedScene MainScene;
	[Export] public Button NewGameButton;
	private LoadingScreen _loadingScreen;
	private string _scenePath;
	private bool _isLoading = false;
	private Array _progress = new Array();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		NewGameButton.Pressed += OnNewGamePressed;
	}

	public void OnNewGamePressed()
	{
		StartLoadScene(MainScene);
	}

	private void StartLoadScene(PackedScene scene)
	{
		if (_isLoading) 
			return;

		if (scene == null)
		{
			GD.PrintErr("StartLoadScene called with null scene.");
			return;
		}

		_scenePath = scene.ResourcePath;
		_progress.Clear();

		_loadingScreen = LoadingScreenScene.Instantiate<LoadingScreen>();
		AddChild(_loadingScreen);
		_loadingScreen.SetMessage("Loading Tutorial...");
		_loadingScreen.SetProgress(0f);

		var err = ResourceLoader.LoadThreadedRequest(_scenePath);
		if (err != Error.Ok)
		{
			GD.PrintErr($"LoadedThreadRequestFailed: {err}");
			_loadingScreen.ShowError("Failed to start load");
			return;
		}

		_isLoading = true;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (!_isLoading) 
			return;
		
		var status = ResourceLoader.LoadThreadedGetStatus(_scenePath, _progress);

		float p = _progress.Count > 0 ? (float)_progress[0] : 0f;
		_loadingScreen?.SetProgress(p);
		
		switch (status)
		{
			case ResourceLoader.ThreadLoadStatus.InProgress:
				break;
			
			case ResourceLoader.ThreadLoadStatus.Loaded:
				{
					_isLoading = false;

					var res = ResourceLoader.LoadThreadedGet(_scenePath);
					if (res is not PackedScene packed)
					{
						GD.PrintErr("Loaded resource is not a packed scene");
						_loadingScreen?.ShowError("Invalid scene");
						return;
					}

					GetTree().ChangeSceneToPacked(packed);
					break;
				}
			
			case ResourceLoader.ThreadLoadStatus.Failed:
			case ResourceLoader.ThreadLoadStatus.InvalidResource:
			default:
				_isLoading = false;
				GD.PrintErr($"Threaded load failed: {_scenePath}");
				_loadingScreen?.ShowError("Load failed");
				break;
		}
	}
}
