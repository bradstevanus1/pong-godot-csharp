using Godot;

public static class InputActions
{
    public static readonly StringName LeftPaddleUp = new("left_paddle_up");
    public static readonly StringName LeftPaddleDown = new("left_paddle_down");
    public static readonly StringName RightPaddleUp = new("right_paddle_up");
    public static readonly StringName RightPaddleDown = new("right_paddle_down");

    public static bool IsLeftPaddleUp => Input.IsActionPressed(LeftPaddleUp);
    public static bool IsLeftPaddleDown => Input.IsActionPressed(LeftPaddleDown);
    public static bool IsRightPaddleUp => Input.IsActionPressed(RightPaddleUp);
    public static bool IsRightPaddleDown => Input.IsActionPressed(RightPaddleDown);
}