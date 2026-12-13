using Godot;

namespace Backgammon.Ui;

// One checker. It slides to wherever BoardView sends it.
public partial class CheckerView : Node2D
{
    public const float Radius = 26f;

    private static readonly Color WhiteFill = new("f2ece0");
    private static readonly Color WhiteRim = new("b9ad98");
    private static readonly Color BlackFill = new("2b2522");
    private static readonly Color BlackRim = new("5c5048");

    private bool isWhite;
    private Tween? tween;

    // Where the checker is, or is sliding to.
    public Vector2 Target { get; private set; }

    public void Setup(bool white, Vector2 position)
    {
        isWhite = white;
        Position = position;
        Target = position;
        QueueRedraw();
    }

    public void MoveTo(Vector2 target)
    {
        Target = target;
        ZIndex = 1;

        tween?.Kill();
        tween = CreateTween();
        tween.TweenProperty(this, "position", target, 0.25).SetTrans(Tween.TransitionType.Sine);
        tween.Finished += () => ZIndex = 0;
    }

    public override void _Draw()
    {
        Color fill = isWhite ? WhiteFill : BlackFill;
        Color rim = isWhite ? WhiteRim : BlackRim;

        DrawCircle(Vector2.Zero, Radius, fill);
        DrawArc(Vector2.Zero, Radius - 1f, 0f, Mathf.Tau, 48, rim, 2f, true);
        DrawArc(Vector2.Zero, Radius * 0.6f, 0f, Mathf.Tau, 48, rim, 1.5f, true);
    }
}
