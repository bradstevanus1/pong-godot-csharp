using Godot;
using System;

public partial class Main : Node
{
    [Export] public Ball ball;
    [Export] public HUD Hud;

    private static readonly Vector2 centerPosition = new(720, 360);

    private int _leftScore;
    private int _rightScore;

    public override void _Ready()
    {
        _leftScore = 0;
        _rightScore = 0;
        ball.ScoredOn += OnBallScoredOn;
        ResetBall();
    }

    private void ResetBall()
    {
        var position = new Vector2(centerPosition.X - ball.Size.X, centerPosition.Y - ball.Size.Y);
        var randomAngle = (float)GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);
        var randomXDirection = GD.Randf() < 0.5f ? -1.0f : 1.0f;
        var direction = new Vector2(randomXDirection * Mathf.Cos(randomAngle), Mathf.Sin(randomAngle));
        ball.Start(position, direction);
    }

    private void OnBallScoredOn(GoalSide side)
    {
        if (side == GoalSide.Left)
        {
            _rightScore += 1;
            Hud.UpdateScore(_rightScore, ScoreSide.Right);
        }
        else
        {
            _leftScore += 1;
            Hud.UpdateScore(_leftScore, ScoreSide.Left);
        }
        ResetBall();
    }
}
