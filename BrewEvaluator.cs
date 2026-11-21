namespace BaristaTrainer3D;

public class BrewSubmission
{
    public int RecipeLevel { get; set; }
    public double ActualDoseGrams { get; set; }
    public double TampAccuracy { get; set; } // 0.0 to 1.0
    public double ActualTempCelsius { get; set; }
    public double ActualExtractionSeconds { get; set; }
    public double ActualMilkVolumeMl { get; set; }
    public double ActualAerationSeconds { get; set; }
    public double ActualMilkTempCelsius { get; set; }
}

public class BrewResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public double OverallAccuracy { get; set; } // 0.0 to 1.0
    public double AccuracyPercent { get; set; } // 0 to 100
    public double SalePrice { get; set; }
    public double IngredientCost { get; set; }
    public double NetProfit { get; set; }
    public bool QualifiedForMastery { get; set; }
    public bool UnlockedNextLevel { get; set; }
    public string? UnlockedRecipeName { get; set; }
    public Dictionary<string, double> StepScores { get; set; } = new();
    public string BaristaNotes { get; set; } = string.Empty;
}

public static class BrewEvaluator
{
    private static double CalculateStepAccuracy(double actual, double target, double tolerance)
    {
        double diff = Math.Abs(actual - target);
        if (diff <= tolerance * 0.12) return 1.0; // Generous sweet-spot center
        double score = 1.0 - (diff / tolerance);
        return Math.Clamp(score, 0.0, 1.0);
    }

    public static BrewResult Evaluate(Recipe recipe, BrewSubmission sub)
    {
        var stepScores = new Dictionary<string, double>();

        // 1. Dose accuracy (tolerance 2.5g)
        double doseAcc = CalculateStepAccuracy(sub.ActualDoseGrams, recipe.TargetDoseGrams, 2.5);
        stepScores["Grind Dose"] = Math.Round(doseAcc * 100, 1);

        // 2. Tamp & Lock-in accuracy
        double tampAcc = Math.Clamp(sub.TampAccuracy, 0.0, 1.0);
        stepScores["Tamp & Lock"] = Math.Round(tampAcc * 100, 1);

        // 3. Boiler PID temp (tolerance 4.0 C)
        double tempAcc = CalculateStepAccuracy(sub.ActualTempCelsius, recipe.TargetTempCelsius, 4.0);
        stepScores["Boiler Temp"] = Math.Round(tempAcc * 100, 1);

        // 4. Extraction time (tolerance 6.0s)
        double extAcc = CalculateStepAccuracy(sub.ActualExtractionSeconds, recipe.TargetExtractionSeconds, 6.0);
        stepScores["Extraction"] = Math.Round(extAcc * 100, 1);

        double overallAccuracy;

        if (!recipe.RequiresMilk)
        {
            overallAccuracy = (doseAcc * 0.25) + (tampAcc * 0.20) + (tempAcc * 0.20) + (extAcc * 0.35);
        }
        else
        {
            // 5. Milk Volume (tolerance 35ml or 12ml for macchiato)
            double volTol = recipe.TargetMilkVolumeMl <= 20 ? 12.0 : 35.0;
            double volAcc = CalculateStepAccuracy(sub.ActualMilkVolumeMl, recipe.TargetMilkVolumeMl, volTol);
            stepScores["Milk Volume"] = Math.Round(volAcc * 100, 1);

            // 6. Aeration foam time (tolerance 2.2s)
            double aerAcc = CalculateStepAccuracy(sub.ActualAerationSeconds, recipe.TargetAerationSeconds, 2.2);
            stepScores["Foam Aeration"] = Math.Round(aerAcc * 100, 1);

            // 7. Milk Steaming Temp (tolerance 12.0 C)
            double milkTempAcc = CalculateStepAccuracy(sub.ActualMilkTempCelsius, recipe.TargetMilkTempCelsius, 12.0);
            stepScores["Milk Temp"] = Math.Round(milkTempAcc * 100, 1);

            overallAccuracy =
                (doseAcc * 0.16) +
                (tampAcc * 0.12) +
                (tempAcc * 0.12) +
                (extAcc * 0.22) +
                (volAcc * 0.12) +
                (aerAcc * 0.13) +
                (milkTempAcc * 0.13);
        }

        // Spreadsheet formula: BasePrice * (1 + Accuracy * 0.5)
        double salePrice = Math.Round(recipe.BasePrice * (1.0 + overallAccuracy * 0.5), 2);
        double netProfit = Math.Round(salePrice - recipe.IngredientCost, 2);
        double accPct = Math.Round(overallAccuracy * 100.0, 1);
        bool qualified = accPct >= 95.0;

        string notes = GenerateTastingNotes(recipe, sub, accPct);

        return new BrewResult
        {
            Success = true,
            OverallAccuracy = overallAccuracy,
            AccuracyPercent = accPct,
            SalePrice = salePrice,
            IngredientCost = recipe.IngredientCost,
            NetProfit = netProfit,
            QualifiedForMastery = qualified,
            StepScores = stepScores,
            BaristaNotes = notes
        };
    }

    private static string GenerateTastingNotes(Recipe r, BrewSubmission s, double accPct)
    {
        if (accPct >= 98.0) return "God-shot! Syrupy tiger-striped crema, velvety microfoam, and balanced sweetness.";
        if (accPct >= 95.0) return "Cafe-grade perfection! Mastery credit earned toward the next menu tier.";

        var issues = new List<string>();
        if (Math.Abs(s.ActualDoseGrams - r.TargetDoseGrams) > 0.6)
            issues.Add(s.ActualDoseGrams < r.TargetDoseGrams ? "under-dosed basket" : "over-dosed basket");
        if (s.TampAccuracy < 0.85)
            issues.Add("uneven tamp bed");
        if (Math.Abs(s.ActualExtractionSeconds - r.TargetExtractionSeconds) > 2.0)
            issues.Add(s.ActualExtractionSeconds < r.TargetExtractionSeconds ? "fast/sour shot" : "over-extracted/bitter shot");
        if (r.RequiresMilk && Math.Abs(s.ActualAerationSeconds - r.TargetAerationSeconds) > 0.7)
            issues.Add(s.ActualAerationSeconds < r.TargetAerationSeconds ? "thin/flat milk" : "too bubbly/dry foam");
        if (r.RequiresMilk && Math.Abs(s.ActualMilkTempCelsius - r.TargetMilkTempCelsius) > 4.0)
            issues.Add(s.ActualMilkTempCelsius < r.TargetMilkTempCelsius ? "lukewarm milk" : "scalded milk");

        return issues.Count == 0
            ? "Solid cup, just tighten your timing slightly to break the 95% mastery mark."
            : "Tasting notes: " + string.Join(", ", issues) + ".";
    }
}
