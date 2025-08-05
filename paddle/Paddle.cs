using Godot;
using System;
using static CollisionLayers;

public enum PaddleSide { Left, Right }

public partial class Paddle : CharacterBody2D
{
	[Export] public PaddleSide Side;
	[Export] public AudioStreamPlayer2D HitSound;
	[Export] public float Speed = 800.0f; // pixels per second
	[Export] public Vector2 Size = new(32.0f, 144.0f); // Size of the paddle in pixels (TODO: make this dynamic)

	private float _heaven;
	private float _hell;

	public override void _Ready()
	{
		var viewportRect = GetViewportRect();
		_heaven = viewportRect.Position.Y;
		_hell = viewportRect.Position.Y + viewportRect.End.Y;

		// Set collision layers
		SetCollisionLayerValue(GetLayerNum(CollisionLayerName.LeftPaddle), Side == PaddleSide.Left);
		SetCollisionLayerValue(GetLayerNum(CollisionLayerName.RightPaddle), Side == PaddleSide.Right);
	}

	public override void _PhysicsProcess(double delta)
	{
		var yDirection = 0;
		if (Side == PaddleSide.Left && InputActions.IsLeftPaddleUp) yDirection += -1;
		if (Side == PaddleSide.Left && InputActions.IsLeftPaddleDown) yDirection += 1;
		if (Side == PaddleSide.Right && InputActions.IsRightPaddleUp) yDirection += -1;
		if (Side == PaddleSide.Right && InputActions.IsRightPaddleDown) yDirection += 1;
		Position = new Vector2(
			Position.X,
			Mathf.Clamp(Position.Y + yDirection * Speed * (float)delta, _heaven, _hell - Size.Y)
		);
	}

	public void PlayHitSound()
	{
		HitSound.Play();
	}
}
