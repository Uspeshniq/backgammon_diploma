using System.Collections.Generic;
using System.Linq;
using Backgammon.Bridge;
using Godot;

namespace Backgammon.Ui;

// Draws the board, places the checkers and turns clicks into moves.
// It never decides what is legal: it asks GameSession.
//
// White's home is bottom right. The points run along the bottom from 0 on the right
// to 11 on the left, then along the top from 12 on the left to 23 on the right.
public partial class BoardView : Node2D
{
    private const float Margin = 14f;
    private const float PointWidth = 60f;
    private const float BarWidth = 50f;
    private const float TrayWidth = 52f;
    private const float PlayHeight = 592f;
    private const float PointHeight = 250f;

    private const float HalfWidth = PointWidth * 6f;
    private const float BarLeft = Margin + HalfWidth;
    private const float TrayLeft = Margin + 2f * HalfWidth + BarWidth + 10f;
    private const float Top = Margin;
    private const float Bottom = Margin + PlayHeight;
    private const float Middle = Margin + PlayHeight / 2f;

    private const float CheckerSize = CheckerView.Radius * 2f;
    private const float StackRoom = 234f;
    private const float TraySpacing = 18f;

    private static readonly Color FrameColor = new("4a2f1c");
    private static readonly Color FeltColor = new("2f5d47");
    private static readonly Color LightPoint = new("d3b483");
    private static readonly Color DarkPoint = new("8a5a35");
    private static readonly Color TargetColor = new("7fe08a", 0.75f);
    private static readonly Color SelectedColor = new("ffd76a", 0.75f);

    private readonly List<CheckerView>[] checkers = { new(), new() };
    private GameSession session = null!;
    private int? selected;
    private int[] targets = new int[0];

    public void Setup(GameSession session)
    {
        this.session = session;

        PackedScene scene = GD.Load<PackedScene>("res://scenes/checker_view.tscn");
        for (int color = 0; color < 2; color++)
        {
            for (int i = 0; i < 15; i++)
            {
                var checker = scene.Instantiate<CheckerView>();
                AddChild(checker);
                checker.Setup(color == GameSession.White, Vector2.Zero);
                checkers[color].Add(checker);
            }
        }
    }

    // Moves every checker to where the game says it is.
    public void Refresh()
    {
        ClearSelection();
        PlaceCheckers(GameSession.White);
        PlaceCheckers(GameSession.Black);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
        {
            return;
        }

        int? spot = SpotAt(ToLocal(click.Position));

        if (spot != null && selected != null && targets.Contains(spot.Value))
        {
            int from = selected.Value;
            ClearSelection();
            session.MoveChecker(from, spot.Value);
        }
        else
        {
            Select(spot);
        }
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(0f, 0f, TrayLeft + TrayWidth + 14f, PlayHeight + 2f * Margin), FrameColor);
        DrawRect(new Rect2(Margin, Top, HalfWidth, PlayHeight), FeltColor);
        DrawRect(new Rect2(BarLeft + BarWidth, Top, HalfWidth, PlayHeight), FeltColor);
        DrawRect(new Rect2(TrayLeft, Top, TrayWidth, PlayHeight), FeltColor);

        for (int point = 0; point < 24; point++)
        {
            DrawColoredPolygon(Triangle(point), point % 2 == 0 ? DarkPoint : LightPoint);
        }

        if (selected != null)
        {
            Highlight(selected.Value, SelectedColor);
            foreach (int target in targets)
            {
                Highlight(target, TargetColor);
            }
        }
    }

    private void Highlight(int spot, Color color)
    {
        if (spot == GameSession.BarPoint)
        {
            DrawRect(new Rect2(BarLeft, Top, BarWidth, PlayHeight), color);
        }
        else if (spot == GameSession.OffPoint)
        {
            DrawRect(new Rect2(TrayLeft, Top, TrayWidth, PlayHeight), color);
        }
        else
        {
            DrawColoredPolygon(Triangle(spot), color);
        }
    }

    private void Select(int? spot)
    {
        int[] legal = spot == null ? new int[0] : session.GetLegalTargets(spot.Value);

        selected = legal.Length > 0 ? spot : null;
        targets = legal;
        QueueRedraw();
    }

    private void ClearSelection() => Select(null);

    private void PlaceCheckers(int color)
    {
        List<Vector2> wanted = WantedPositions(color);
        var free = new List<CheckerView>(checkers[color]);

        // Checkers already on a wanted spot stay still, so only the moved ones slide.
        for (int i = wanted.Count - 1; i >= 0; i--)
        {
            CheckerView? settled = free.Find(checker => checker.Target.IsEqualApprox(wanted[i]));
            if (settled != null)
            {
                free.Remove(settled);
                wanted.RemoveAt(i);
            }
        }

        for (int i = 0; i < wanted.Count; i++)
        {
            free[i].MoveTo(wanted[i]);
        }
    }

    private List<Vector2> WantedPositions(int color)
    {
        var wanted = new List<Vector2>();

        for (int point = 0; point < 24; point++)
        {
            int count = session.Count(point, color);
            for (int i = 0; i < count; i++)
            {
                wanted.Add(PointPosition(point, i, count));
            }
        }

        int bar = session.BarCount(color);
        for (int i = 0; i < bar; i++)
        {
            wanted.Add(BarPosition(color, i, bar));
        }

        int off = session.OffCount(color);
        for (int i = 0; i < off; i++)
        {
            wanted.Add(TrayPosition(color, i));
        }

        return wanted;
    }

    private static float Spacing(int count)
    {
        return count <= 5 ? CheckerSize : StackRoom / (count - 1);
    }

    private static Vector2 PointPosition(int point, int index, int count)
    {
        float distance = CheckerView.Radius + index * Spacing(count);
        return new Vector2(PointCenter(point), point < 12 ? Bottom - distance : Top + distance);
    }

    private static Vector2 BarPosition(int color, int index, int count)
    {
        float distance = CheckerView.Radius + 4f + index * Spacing(count);
        float x = BarLeft + BarWidth / 2f;
        return new Vector2(x, color == GameSession.White ? Middle + distance : Middle - distance);
    }

    private static Vector2 TrayPosition(int color, int index)
    {
        float distance = CheckerView.Radius + index * TraySpacing;
        float x = TrayLeft + TrayWidth / 2f;
        return new Vector2(x, color == GameSession.White ? Bottom - distance : Top + distance);
    }

    private static float PointCenter(int point)
    {
        int column = point >= 12 ? point - 12 : 11 - point;
        float left = Margin + column * PointWidth + (column >= 6 ? BarWidth : 0f);
        return left + PointWidth / 2f;
    }

    private static Vector2[] Triangle(int point)
    {
        float center = PointCenter(point);
        float baseY = point < 12 ? Bottom : Top;
        float tipY = point < 12 ? Bottom - PointHeight : Top + PointHeight;

        return new[]
        {
            new Vector2(center - PointWidth / 2f, baseY),
            new Vector2(center + PointWidth / 2f, baseY),
            new Vector2(center, tipY)
        };
    }

    // The point, bar or tray under a position on the board, if there is one.
    private static int? SpotAt(Vector2 position)
    {
        if (position.Y < Top || position.Y > Bottom)
        {
            return null;
        }
        if (position.X >= TrayLeft && position.X <= TrayLeft + TrayWidth)
        {
            return GameSession.OffPoint;
        }
        if (position.X >= BarLeft && position.X <= BarLeft + BarWidth)
        {
            return GameSession.BarPoint;
        }

        float x = position.X - Margin;
        if (position.X > BarLeft)
        {
            x -= BarWidth;
        }

        int column = (int)(x / PointWidth);
        if (x < 0f || column > 11)
        {
            return null;
        }
        return position.Y < Middle ? 12 + column : 11 - column;
    }
}
