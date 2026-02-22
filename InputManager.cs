using Godot;

public partial class InputManager : Node {
    public static InputManager Instance { get; private set; }

    public override void _EnterTree() {
        Instance = new();
    }

    public override void _ExitTree() {
        Instance = null;
    }
}