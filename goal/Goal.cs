using Godot;
using System;

public enum GoalSide { Left, Right }

public partial class Goal : StaticBody2D
{
    [Export] public GoalSide Side;
    [Export] public AudioStreamPlayer2D GoalSound;

    public void PlayGoalSound()
    {
        GoalSound.Play();
    }
}
