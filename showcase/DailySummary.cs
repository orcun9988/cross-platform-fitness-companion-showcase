namespace FitnessCompanion.Showcase;

public sealed record DailySummary(
    DateOnly Date,
    int Calories,
    int CalorieGoal,
    int ProteinGrams,
    double WaterLitres,
    TimeSpan Sleep)
{
    public double CalorieProgress => CalorieGoal <= 0
        ? 0
        : Math.Clamp((double)Calories / CalorieGoal, 0, 1);
}
