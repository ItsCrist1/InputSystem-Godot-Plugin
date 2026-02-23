#if TOOLS
using Godot;
using System;

[Tool]
public partial class InputSystemPluginInitializer : EditorPlugin {
	const string SINGLETON_NAME = "InputSerializer";

	public override void _EnterTree() {
		AddAutoloadSingleton(SINGLETON_NAME, $"{SINGLETON_NAME}.cs");
	}

	public override void _ExitTree() {
		RemoveAutoloadSingleton(SINGLETON_NAME);
	}
}
#endif
