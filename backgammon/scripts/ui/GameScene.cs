using Backgammon.Bridge;
using Godot;

namespace Backgammon.Ui;

// Holds GameSession and the views, and keeps the views up to date.
public partial class GameScene : Node2D
{
    private GameSession session = null!;
    private BoardView board = null!;
    private DiceView dice = null!;
    private ScoreHud hud = null!;
    private Button rollButton = null!;
    private Button undoButton = null!;
    private Button endTurnButton = null!;

    private bool waitingForOpeningRoll = true;
    private string? result;

    public override void _Ready()
    {
        session = GetNode<GameSession>("GameSession");
        board = GetNode<BoardView>("BoardView");
        dice = GetNode<DiceView>("DiceView");
        hud = GetNode<ScoreHud>("ScoreHud");
        rollButton = GetNode<Button>("Buttons/RollButton");
        undoButton = GetNode<Button>("Buttons/UndoButton");
        endTurnButton = GetNode<Button>("Buttons/EndTurnButton");

        board.Setup(session);

        rollButton.Pressed += session.RollDice;
        undoButton.Pressed += OnUndoPressed;
        endTurnButton.Pressed += session.EndTurn;
        GetNode<Button>("Buttons/NewGameButton").Pressed +=
            () => GetTree().ReloadCurrentScene();
        GetNode<Button>("Buttons/MenuButton").Pressed +=
            () => GetTree().ChangeSceneToFile("res://scenes/main_menu.tscn");

        session.DiceRolled += OnDiceRolled;
        session.CheckerMoved += OnCheckerMoved;
        session.TurnChanged += OnTurnChanged;
        session.MatchEnded += OnMatchEnded;
        session.StateChanged += Refresh;

        session.StartMatch();
    }

    private void OnDiceRolled(int[] values)
    {
        dice.PlayRollAnimation();

        if (waitingForOpeningRoll)
        {
            waitingForOpeningRoll = false;
            hud.ShowInfo($"White rolled {values[0]}, Black rolled {values[1]}.");
        }
    }

    private void OnCheckerMoved(int from, int to, bool hit)
    {
        if (hit)
        {
            int other = session.CurrentPlayer == GameSession.White ? GameSession.Black : GameSession.White;
            hud.ShowInfo($"Hit! {PlayerName(other)} goes to the bar.");
        }
    }

    // The undone move may have been a hit, so its message must go too.
    private void OnUndoPressed()
    {
        hud.ShowInfo("");
        session.UndoMove();
    }

    private void OnTurnChanged(int player) => hud.ShowInfo("");

    private void OnMatchEnded(int winner) => result = $"{PlayerName(winner)} wins!";

    private void Refresh()
    {
        board.Refresh();
        dice.ShowDice(session.GetDice(), session.GetDiceUsed());

        rollButton.Disabled = !session.CanRoll;
        undoButton.Disabled = !session.CanUndo;
        endTurnButton.Disabled = !session.CanEndTurn;

        hud.ShowStatus(StatusText());
        hud.ShowCheckersOff(session.OffCount(GameSession.White), session.OffCount(GameSession.Black));
    }

    private string StatusText()
    {
        if (result != null)
        {
            return result;
        }
        if (waitingForOpeningRoll)
        {
            return "Roll to see who starts.";
        }

        string player = PlayerName(session.CurrentPlayer);

        if (session.CanRoll)
        {
            return $"{player}: roll the dice.";
        }
        if (!session.CanEndTurn)
        {
            return $"{player}: move a checker.";
        }
        return session.HasDiceLeft
            ? $"{player} has no legal move. End your turn."
            : $"{player}: all dice played. End your turn.";
    }

    private static string PlayerName(int player)
    {
        return player == GameSession.White ? "White" : "Black";
    }
}
