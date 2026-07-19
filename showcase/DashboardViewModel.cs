using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FitnessCompanion.Showcase;

public sealed class DashboardViewModel : INotifyPropertyChanged
{
    private DailySummary? _summary;

    public event PropertyChangedEventHandler? PropertyChanged;

    public DailySummary? Summary
    {
        get => _summary;
        private set
        {
            if (Equals(_summary, value)) return;
            _summary = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CalorieLabel));
        }
    }

    public string CalorieLabel => Summary is null
        ? "No data"
        : $"{Summary.Calories:N0} / {Summary.CalorieGoal:N0} kcal";

    public void Load(DailySummary summary) => Summary = summary;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
