namespace BaristaTrainer3D;

public class BrewSubmission
{
    public int RecipeLevel { get; set; }
    public bool IsCustomerOrder { get; set; }
    public bool IsTutorial { get; set; }
    public string? ModifierLabel { get; set; }
    public double TargetDoseGrams { get; set; }
    public double TargetTempCelsius { get; set; }
    public double TargetExtractionSeconds { get; set; }
    public double TargetMilkVolumeMl { get; set; }
    public double TargetAerationSeconds { get; set; }
    public double TargetMilkTempCelsius { get; set; }
    public double TipBonus { get; set; }

    public double PuckKnocked { get; set; }
    public double GrindSetting { get; set; } // Ideal = 5.0 (1..9 scale)
    public double ActualDoseGrams { get; set; }
    public double WdtAccuracy { get; set; }
    public double TampAccuracy { get; set; }
    public double FlushCompleted { get; set; }
    public double PortafilterLocked { get; set; }
    public double ActualTempCelsius { get; set; }
    public double ActualExtractionSeconds { get; set; }
    public double ActualMilkVolumeMl { get; set; }
    public double ActualAerationSeconds { get; set; }
    public double ActualMilkTempCelsius { get; set; }
    public double WandPurged { get; set; }
    public double LatteArtScore { get; set; }
}

public class BrewResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public double OverallAccuracy { get; set; }
    public double AccuracyPercent { get; set; }
    public double SalePrice { get; set; }
    public double TipEarned { get; set; }
    public double IngredientCost { get; set; }
    public double NetProfit { get; set; }
    public bool QualifiedForMastery { get; set; }
    public bool UnlockedNextLevel { get; set; }
    public string? UnlockedRecipeName { get; set; }
    public Dictionary<string, double> StepScores { get; set; } = new();
    public string BaristaNotes { get; set; } = string.Empty;
    public string CustomerReaction { get; set; } = string.Empty;
}

public static class BrewEvaluator
{
    private static double CalculateStepAccuracy(double actual, double target, double tolerance)
    {
        double diff = Math.Abs(actual - target);
        if (diff <= tolerance * 0.14) return 1.0;
        double score = 1.0 - (diff / tolerance);
        return Math.Clamp(score, 0.0, 1.0);
    }

    public static BrewResult Evaluate(Recipe recipe, BrewSubmission sub)
    {
        var stepScores = new Dictionary<string, double>();

        double targetDose = sub.TargetDoseGrams > 0 ? sub.TargetDoseGrams : recipe.TargetDoseGrams;
        double targetTemp = sub.TargetTempCelsius > 0 ? sub.TargetTempCelsius : recipe.TargetTempCelsius;
        double targetExt = sub.TargetExtractionSeconds > 0 ? sub.TargetExtractionSeconds : recipe.TargetExtractionSeconds;
        double targetMilkVol = sub.TargetMilkVolumeMl > 0 ? sub.TargetMilkVolumeMl : recipe.TargetMilkVolumeMl;
        double targetAer = sub.TargetAerationSeconds > 0 ? sub.TargetAerationSeconds : recipe.TargetAerationSeconds;
        double targetMilkTemp = sub.TargetMilkTempCelsius > 0 ? sub.TargetMilkTempCelsius : recipe.TargetMilkTempCelsius;

        double grindDialAcc = CalculateStepAccuracy(sub.GrindSetting > 0 ? sub.GrindSetting : 5.0, 5.0, 4.2);
        double doseAcc = CalculateStepAccuracy(sub.ActualDoseGrams, targetDose, 2.6);
        double grindCombined = Math.Clamp((doseAcc * 0.72) + (grindDialAcc * 0.18) + (sub.PuckKnocked * 0.10), 0.0, 1.0);
        stepScores["Knock & Grind"] = Math.Round(grindCombined * 100, 1);

        double wdtAcc = Math.Clamp(sub.WdtAccuracy, 0.0, 1.0);
        stepScores["WDT Stir"] = Math.Round(wdtAcc * 100, 1);

        double tampAcc = Math.Clamp(sub.TampAccuracy, 0.0, 1.0);
        stepScores["Level Tamp"] = Math.Round(tampAcc * 100, 1);

        double lockFlushAcc = Math.Clamp((sub.FlushCompleted * 0.45) + (sub.PortafilterLocked * 0.55), 0.0, 1.0);
        stepScores["Flush & Lock"] = Math.Round(lockFlushAcc * 100, 1);

        double tempAcc = CalculateStepAccuracy(sub.ActualTempCelsius, targetTemp, 4.2);
        stepScores["Boiler PID"] = Math.Round(tempAcc * 100, 1);

        double extAcc = CalculateStepAccuracy(sub.ActualExtractionSeconds, targetExt, 6.2);
        stepScores["9-Bar Pull"] = Math.Round(extAcc * 100, 1);

        double overallAccuracy;

        if (!recipe.RequiresMilk)
        {
            overallAccuracy =
                (grindCombined * 0.22) +
                (wdtAcc * 0.12) +
                (tampAcc * 0.12) +
                (lockFlushAcc * 0.12) +
                (tempAcc * 0.14) +
                (extAcc * 0.28);
        }
        else
        {
            double volTol = targetMilkVol <= 20 ? 12.0 : 36.0;
            double volAcc = CalculateStepAccuracy(sub.ActualMilkVolumeMl, targetMilkVol, volTol);
            double aerAcc = CalculateStepAccuracy(sub.ActualAerationSeconds, targetAer, 2.2);
            double steamTempAcc = CalculateStepAccuracy(sub.ActualMilkTempCelsius, targetMilkTemp, 12.0);
            double steamScore = Math.Clamp((volAcc * 0.25) + (aerAcc * 0.35) + (steamTempAcc * 0.30) + (sub.WandPurged * 0.10), 0.0, 1.0);
            stepScores["Vortex Steam"] = Math.Round(steamScore * 100, 1);

            double artScore = Math.Clamp(sub.LatteArtScore, 0.0, 1.0);
            stepScores["Latte Art"] = Math.Round(artScore * 100, 1);

            overallAccuracy =
                (grindCombined * 0.14) +
                (wdtAcc * 0.08) +
                (tampAcc * 0.08) +
                (lockFlushAcc * 0.08) +
                (tempAcc * 0.08) +
                (extAcc * 0.18) +
                (steamScore * 0.20) +
                (artScore * 0.16);
        }

        double salePrice = Math.Round(recipe.BasePrice * (1.0 + overallAccuracy * 0.5), 2);
        double tipEarned = sub.IsCustomerOrder && overallAccuracy >= 0.80
            ? Math.Round(sub.TipBonus * overallAccuracy, 2)
            : 0.0;
        double cost = sub.IsTutorial ? 0.0 : recipe.IngredientCost;
        double netProfit = Math.Round((salePrice + tipEarned) - cost, 2);
        double accPct = Math.Round(overallAccuracy * 100.0, 1);
        bool qualified = accPct >= 95.0;

        return new BrewResult
        {
            Success = true,
            OverallAccuracy = overallAccuracy,
            AccuracyPercent = accPct,
            SalePrice = salePrice,
            TipEarned = tipEarned,
            IngredientCost = cost,
            NetProfit = netProfit,
            QualifiedForMastery = qualified,
            StepScores = stepScores,
            BaristaNotes = GenerateTastingNotes(recipe, sub, targetDose, targetExt, targetAer, targetMilkTemp, accPct),
            CustomerReaction = GenerateCustomerReaction(sub.IsCustomerOrder, sub.IsTutorial, accPct)
        };
    }

    private static string GenerateCustomerReaction(bool isCustomer, bool isTutorial, double accPct)
    {
        if (isTutorial) return "\"Barista Certification complete! You mastered the entire 3D espresso workflow.\"";
        if (!isCustomer) return "Practice cup logged on the bar.";
        if (accPct >= 96.0) return "\"Whoa—the crema, temperature, and pour are world-class. Leaving an extra tip!\"";
        if (accPct >= 88.0) return "\"Really smooth and balanced, nailed the request. Thanks!\"";
        if (accPct >= 75.0) return "\"Pretty good! Hits the spot for today.\"";
        return "\"A little off on the balance, but I appreciate the craft!\"";
    }

    private static string GenerateTastingNotes(
        Recipe r, BrewSubmission s, double tDose, double tExt, double tAer, double tMilkTemp, double accPct)
    {
        if (accPct >= 98.0) return "God-shot! 9-bar tiger-striped crema, glossy microfoam, and crisp latte art.";
        if (accPct >= 95.0) return "Cafe-grade precision! Mastery star earned toward the next menu tier.";

        var issues = new List<string>();
        if (Math.Abs(s.GrindSetting - 5.0) > 1.2)
            issues.Add(s.GrindSetting < 5.0 ? "grind collar too fine (choking 11+ bar)" : "grind collar too coarse (fast 6 bar pull)");
        if (Math.Abs(s.ActualDoseGrams - tDose) > 0.65)
            issues.Add(s.ActualDoseGrams < tDose ? "under-dosed basket" : "over-dosed basket");
        if (s.WdtAccuracy < 0.80)
            issues.Add("clumpy grounds (stir 3x with WDT)");
        if (s.PortafilterLocked < 1.0)
            issues.Add("portafilter not twist-locked");
        if (Math.Abs(s.ActualExtractionSeconds - tExt) > 2.0)
            issues.Add(s.ActualExtractionSeconds < tExt ? "under-extracted/sour pull" : "over-extracted/blonding shot");
        if (r.RequiresMilk && Math.Abs(s.ActualAerationSeconds - tAer) > 0.7)
            issues.Add(s.ActualAerationSeconds < tAer ? "thin/flat milk" : "airy/bubbly foam");
        if (r.RequiresMilk && Math.Abs(s.ActualMilkTempCelsius - tMilkTemp) > 4.0)
            issues.Add(s.ActualMilkTempCelsius < tMilkTemp ? "lukewarm milk" : "over-steamed milk");
        if (r.RequiresMilk && s.LatteArtScore < 0.65)
            issues.Add("pour closer to center for cleaner latte art");

        return issues.Count == 0
            ? "Solid cup—tighten your stop timing slightly to break the 95% mastery mark."
            : "Tasting notes: " + string.Join(", ", issues) + ".";
    }
}
