using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using EmcQijie.ViewModels;

namespace EmcQijie.Views;

public sealed partial class MainWindow : Window
{
    private readonly GlassMaterial _material = new();
    private IPointer? _dragPointer;
    private Point _dragOrigin;
    private double _startRight;
    private double _startTop;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _material;
    }

    private void ShowMaterial(object? sender, RoutedEventArgs e) => MaterialNav.IsChecked = true;

    private void ApplyClearPreset(object? sender, RoutedEventArgs e) => _material.Reset();

    private void ApplyFrostedPreset(object? sender, RoutedEventArgs e) =>
        _material.ApplyPreset("磨砂", 13, 11, false);

    private void ApplyPrismPreset(object? sender, RoutedEventArgs e) =>
        _material.ApplyPreset("棱镜", 2.5, 44, true);

    private void StartLensDrag(object? sender, PointerPressedEventArgs e)
    {
        if (_dragPointer is not null || !e.GetCurrentPoint(LensField).Properties.IsLeftButtonPressed)
            return;

        _dragOrigin = e.GetPosition(LensField);
        _startRight = Canvas.GetRight(Lens);
        _startTop = Canvas.GetTop(Lens);
        _dragPointer = e.Pointer;
        e.Pointer.Capture(Lens);
    }

    private void MoveLens(object? sender, PointerEventArgs e)
    {
        if (e.Pointer != _dragPointer)
            return;

        Vector distance = e.GetPosition(LensField) - _dragOrigin;
        PlaceLens(_startRight - distance.X, _startTop + distance.Y);
    }

    private void EndLensDrag(object? sender, PointerReleasedEventArgs e)
    {
        if (e.Pointer != _dragPointer)
            return;

        _dragPointer = null;
        e.Pointer.Capture(null);
    }

    private void CancelLensDrag(object? sender, PointerCaptureLostEventArgs e)
    {
        if (e.Pointer == _dragPointer)
            _dragPointer = null;
    }

    private void KeepLensInBounds(object? sender, SizeChangedEventArgs e) =>
        PlaceLens(Canvas.GetRight(Lens), Canvas.GetTop(Lens));

    private void PlaceLens(double right, double top)
    {
        const double inset = 8;
        double maxRight = Math.Max(inset, LensField.Bounds.Width - Lens.Width - inset);
        double maxTop = Math.Max(inset, LensField.Bounds.Height - Lens.Height - inset);
        Canvas.SetRight(Lens, Math.Clamp(right, inset, maxRight));
        Canvas.SetTop(Lens, Math.Clamp(top, inset, maxTop));
    }
}
