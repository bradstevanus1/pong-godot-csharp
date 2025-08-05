using Godot;

public enum ScoreSide { Left, Right }

public partial class HUD : CanvasLayer
{
    [Export] public Label LeftScore;
    [Export] public Label RightScore;

    public void UpdateScore(int score, ScoreSide side)
    {
        var scoreText = score.ToString();
        if (side == ScoreSide.Left)
            LeftScore.Text = scoreText;
        else
            RightScore.Text = scoreText;
    }
}
