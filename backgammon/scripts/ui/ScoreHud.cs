using Godot;

namespace Backgammon.Ui;

// The text beside the board: what is happening and how many checkers are off.
public partial class ScoreHud : VBoxContainer
{
    private Label statusLabel = null!;
    private Label infoLabel = null!;
    private Label whiteLabel = null!;
    private Label blackLabel = null!;

    public override void _Ready()
    {
        statusLabel = GetNode<Label>("StatusLabel");
        infoLabel = GetNode<Label>("InfoLabel");
        whiteLabel = GetNode<Label>("WhiteLabel");
        blackLabel = GetNode<Label>("BlackLabel");
    }

    public void ShowStatus(string text) => statusLabel.Text = text;

    public void ShowInfo(string text) => infoLabel.Text = text;

    public void ShowCheckersOff(int white, int black)
    {
        whiteLabel.Text = $"White borne off: {white} / 15";
        blackLabel.Text = $"Black borne off: {black} / 15";
    }
}
