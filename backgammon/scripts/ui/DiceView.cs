using Godot;

namespace Backgammon.Ui;

// Draws the dice. A used die is shown faded.
public partial class DiceView : Node2D
{
    private const float DieSize = 48f;
    private const float Gap = 10f;

    private static readonly Color DieColor = new("f2ece0");
    private static readonly Color UsedColor = new("f2ece0", 0.3f);
    private static readonly Color PipColor = new("2b2522");

    // Which cells of a 3x3 grid hold a pip, for each die value.
    private static readonly int[][] Pips =
    {
        new[] { 4 },
        new[] { 0, 8 },
        new[] { 0, 4, 8 },
        new[] { 0, 2, 6, 8 },
        new[] { 0, 2, 4, 6, 8 },
        new[] { 0, 2, 3, 5, 6, 8 }
    };

    private int[] values = new int[0];
    private bool[] used = new bool[0];

    public void ShowDice(int[] values, bool[] used)
    {
        this.values = values;
        this.used = used;
        QueueRedraw();
    }

    public void PlayRollAnimation()
    {
        Modulate = Colors.Transparent;
        CreateTween().TweenProperty(this, "modulate", Colors.White, 0.25);
    }

    public override void _Draw()
    {
        for (int i = 0; i < values.Length; i++)
        {
            var corner = new Vector2(i * (DieSize + Gap), 0f);
            DrawRect(new Rect2(corner, DieSize, DieSize), used[i] ? UsedColor : DieColor);
            DrawPips(corner, values[i]);
        }
    }

    private void DrawPips(Vector2 corner, int value)
    {
        foreach (int cell in Pips[value - 1])
        {
            float x = (cell % 3 + 1) * DieSize / 4f;
            float y = (cell / 3 + 1) * DieSize / 4f;
            DrawCircle(corner + new Vector2(x, y), 4f, PipColor);
        }
    }
}
