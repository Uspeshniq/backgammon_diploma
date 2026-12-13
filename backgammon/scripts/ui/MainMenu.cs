using Godot;

namespace Backgammon.Ui;

public partial class MainMenu : Control
{
    public override void _Ready()
    {
        GetNode<Button>("Center/Box/NewGameButton").Pressed +=
            () => GetTree().ChangeSceneToFile("res://scenes/game_scene.tscn");
        GetNode<Button>("Center/Box/QuitButton").Pressed +=
            () => GetTree().Quit();
    }
}
