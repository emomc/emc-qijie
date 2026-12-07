using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EmcQijie.ViewModels;

public sealed class GlassMaterial : INotifyPropertyChanged
{
    private double _blurRadius = 1.2;
    private double _refractionAmount = 28;
    private bool _useDispersion = true;
    private string _presetName = "透亮";
    private bool _isApplyingPreset;

    public event PropertyChangedEventHandler? PropertyChanged;

    public double BlurRadius
    {
        get => _blurRadius;
        set => SetMaterialValue(ref _blurRadius, value);
    }

    public double RefractionAmount
    {
        get => _refractionAmount;
        set => SetMaterialValue(ref _refractionAmount, value);
    }

    public bool UseDispersion
    {
        get => _useDispersion;
        set => SetMaterialValue(ref _useDispersion, value);
    }

    public string PresetName
    {
        get => _presetName;
        private set
        {
            if (_presetName == value)
                return;

            _presetName = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PresetName)));
        }
    }

    public void ApplyPreset(string name, double blurRadius, double refractionAmount, bool useDispersion)
    {
        _isApplyingPreset = true;
        try
        {
            BlurRadius = blurRadius;
            RefractionAmount = refractionAmount;
            UseDispersion = useDispersion;
            PresetName = name;
        }
        finally
        {
            _isApplyingPreset = false;
        }
    }

    public void Reset() => ApplyPreset("透亮", 1.2, 28, true);

    private void SetMaterialValue<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        if (!_isApplyingPreset)
            PresetName = "自定义";
    }
}
