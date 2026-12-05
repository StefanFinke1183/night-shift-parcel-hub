using Godot;

public partial class SortingStation : Control
{
    private enum Side
    {
        Left,
        Right
    }

    private static readonly Color Mint = new("73eab8");
    private static readonly Color Amber = new("ffac53");
    private static readonly Color Error = new("ffb9ad");

    private Node2D _parcel = null!;
    private Label _parcelMark = null!;
    private Curve2D _upperRoute = null!;
    private Curve2D _lowerRoute = null!;
    private Label _destinationLabel = null!;
    private Label _correctCount = null!;
    private Label _incorrectCount = null!;
    private Label _feedback = null!;
    private Side _destination;
    private int _correct;
    private int _incorrect;

    public override void _Ready()
    {
        _parcel = GetNode<Node2D>("Parcel");
        _parcelMark = _parcel.GetNode<Label>("Mark");
        _upperRoute = GetNode<Path2D>("UpperRoute").Curve;
        _lowerRoute = GetNode<Path2D>("LowerRoute").Curve;
        _destinationLabel = GetNode<Label>("Status/Destination");
        _correctCount = GetNode<Label>("Hud/Correct");
        _incorrectCount = GetNode<Label>("Hud/Incorrect");
        _feedback = GetNode<Label>("Status/Feedback");

        PresentNextParcel();
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key)
        {
            return;
        }

        switch (key.Keycode)
        {
            case Key.Left:
                SortParcel(Side.Left);
                break;
            case Key.Right:
                SortParcel(Side.Right);
                break;
            default:
                return;
        }

        GetViewport().SetInputAsHandled();
    }

    private void SortParcel(Side selectedSide)
    {
        SendParcel(selectedSide == Side.Left ? _upperRoute : _lowerRoute);

        if (selectedSide == _destination)
        {
            _correct++;
            _correctCount.Text = $"Korrekt  {_correct}";
            _feedback.Text = "Richtig sortiert";
            _feedback.AddThemeColorOverride("font_color", Mint);
        }
        else
        {
            _incorrect++;
            _incorrectCount.Text = $"Falsch  {_incorrect}";
            _feedback.Text = "Falscher Abwurf";
            _feedback.AddThemeColorOverride("font_color", Error);
        }

        PresentNextParcel();
    }

    private void PresentNextParcel()
    {
        _destination = GD.RandRange(0, 1) == 0 ? Side.Left : Side.Right;
        bool goesUp = _destination == Side.Left;
        Color routeColor = goesUp ? Mint : Amber;
        string mark = goesUp ? "■" : "●";
        string outlet = goesUp ? "oben" : "unten";
        _parcelMark.Text = mark;
        _parcelMark.AddThemeColorOverride("font_color", routeColor);
        _destinationLabel.Text = $"Paket {_correct + _incorrect + 1}  ·  Ziel {mark} {outlet}";
        _destinationLabel.AddThemeColorOverride("font_color", routeColor);
    }

    private void SendParcel(Curve2D route)
    {
        var outgoingParcel = (Node2D)_parcel.Duplicate();
        AddChild(outgoingParcel);

        Tween movement = outgoingParcel.CreateTween();
        movement.TweenMethod(
            Callable.From<float>(distance => outgoingParcel.Position = route.SampleBaked(distance, true)),
            0.0f,
            route.GetBakedLength(),
            1.15);
        movement.Parallel().TweenProperty(outgoingParcel, "modulate:a", 0.0f, 0.15).SetDelay(1.0);
        movement.TweenCallback(Callable.From(outgoingParcel.QueueFree));
    }
}
