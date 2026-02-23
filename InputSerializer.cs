using System.Text.Json;
using System.Collections.Generic;
using Godot;

public partial class InputSerializer : Node {
    public static InputSerializer Instance { get; private set; }

    public override void _EnterTree() => Instance = this;
    public override void _ExitTree() => Instance = null;

    public string GetInputs() {
        Dictionary<string, string> sd = new();
        foreach (StringName action in InputMap.GetActions())
            sd[action] = GD.VarToStr(InputMap.ActionGetEvents(action));
        return JsonSerializer.Serialize(sd, new JsonSerializerOptions() { WriteIndented = true });
    }

    public void SetInputs(string data) {
        var sd = JsonSerializer.Deserialize<Dictionary<string, string>>(data);
        foreach (var (name, str) in sd) {
            InputMap.ActionEraseEvents(name);
            foreach (InputEvent e in GD.StrToVar(str).AsGodotArray<InputEvent>())
                InputMap.ActionAddEvent(name, e);
        }
    }
}