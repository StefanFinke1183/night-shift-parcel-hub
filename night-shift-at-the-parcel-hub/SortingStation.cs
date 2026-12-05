using Godot;

public partial class SortingStation : Control
{
    private enum Side
    {
        Left,
        Right
    }

    private Label _parcelNumber = null!;
    private Label _destinationLabel = null!;
    private Label _correctCount = null!;
    private Label _incorrectCount = null!;
    private Label _feedback = null!;
    private Side _destination;
    private int _correct;
    private int _incorrect;

    public override void _Ready()
    {
        _parcelNumber = GetNode<Label>("Parcel/ParcelNumber");
        _destinationLabel = GetNode<Label>("Parcel/Destination");
        _correctCount = GetNode<Label>("CorrectCount");
        _incorrectCount = GetNode<Label>("IncorrectCount");
        _feedback = GetNode<Label>("Feedback");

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
        if (selectedSide == _destination)
        {
            _correct++;
            _correctCount.Text = $"Korrekt  {_correct}";
            _feedback.Text = "Richtig sortiert";
        }
        else
        {
            _incorrect++;
            _incorrectCount.Text = $"Falsch  {_incorrect}";
            _feedback.Text = "Falscher Abwurf";
        }

        PresentNextParcel();
    }

    private void PresentNextParcel()
    {
        _destination = GD.RandRange(0, 1) == 0 ? Side.Left : Side.Right;
        _parcelNumber.Text = $"Paket {_correct + _incorrect + 1}";
        _destinationLabel.Text = _destination == Side.Left ? "← Links" : "Rechts →";
    }
}
