using Godot;
using System;
using static CollisionLayers;

public partial class Ball : CharacterBody2D
{
	[Export] public AudioStreamPlayer2D BounceWallSound;
	[Export] public float Speed = 1000.0f;
	[Export] public float InitialAngle = 0.0f; // Angle in radians
	[Export] public Vector2 Size = new(48.0f, 48.0f); // Size of the ball in pixels (TODO: make this dynamic)

	[Signal] public delegate void ScoredOnEventHandler(GoalSide side);

	public override void _PhysicsProcess(double delta)
	{
		var collision = MoveAndCollide(Velocity * (float)delta);

		if (collision != null)
		{
			var collider = collision.GetCollider();
			if (collider is Paddle paddle)
			{
				// Calculate the clamped angle of reflection based on the position of the paddle and the ball
				var paddleCenter = paddle.Position + paddle.Size / 2.0f;
				var ballCenter = Position + Size / 2.0f;

				var xDelta = ballCenter.X - paddleCenter.X;
				var yDelta = ballCenter.Y - paddleCenter.Y;
				var angle = Mathf.Atan2(yDelta, xDelta);

				var clampedAngle = Mathf.Clamp(angle, -Mathf.Pi / 4, Mathf.Pi / 4);
				var xDirection = paddle.Side == PaddleSide.Left ? 1.0f : -1.0f;

				Velocity = new Vector2(
					xDirection * Mathf.Cos(clampedAngle),
					Mathf.Sin(clampedAngle)
				).Normalized() * Speed;

				// Disable collision with this paddle and enable collision with the opposite paddle
				SetCollisionMaskValue(GetLayerNum(CollisionLayerName.LeftPaddle), paddle.Side != PaddleSide.Left);
				SetCollisionMaskValue(GetLayerNum(CollisionLayerName.RightPaddle), paddle.Side != PaddleSide.Right);

				paddle.PlayHitSound();
			}
			else if (collider is Goal goal)
			{
				goal.PlayGoalSound();
				EmitSignal(SignalName.ScoredOn, Variant.From(goal.Side));
			}
			else if (collider is StaticBody2D) // Assuming walls are StaticBody2D
			{
				Velocity = Velocity.Bounce(collision.GetNormal()); // Reflect off the wall
				BounceWallSound.Play();
			}
			else
			{
				throw new ArgumentException($"Unexpected collider type: {collider.GetType()}");
			}
		}
	}

	public void Start(Vector2 position, Vector2 direction)
	{
		Position = position;
		Velocity = direction.Normalized() * Speed;
		ResetPhysicsInterpolation();
		// Enable collision with both paddles
		SetCollisionMaskValue(GetLayerNum(CollisionLayerName.LeftPaddle), true);
		SetCollisionMaskValue(GetLayerNum(CollisionLayerName.RightPaddle), true);
	}
}
