using Godot;

public interface IInteractable
{
    string GetContextLabel();
    bool CanInteract(Character actor);
    void Interact(Character actor);
    Vector2 GetWorldPosition();
}