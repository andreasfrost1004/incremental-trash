using Godot;

public partial class Trashcan : Area2D
{
    private AnimatedSprite2D _sprite = null!;

    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _sprite.Animation = "default";
        _sprite.Stop();
        _sprite.Frame = 0;
        _sprite.FrameProgress = 0.0f;
    }

    public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
    {
        if (IsAnimationRestartInput(@event))
        {
            RestartAnimation();
        }
    }

    private static bool IsAnimationRestartInput(InputEvent @event)
    {
        return @event is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true }
            || @event is InputEventScreenTouch { Pressed: true };
    }

    private void RestartAnimation()
    {
        _sprite.Stop();
        _sprite.Frame = 0;
        _sprite.FrameProgress = 0.0f;
        _sprite.Play("default");
    }
}
