using System;
using System.Collections.Generic;

namespace BaristaTrainer
{
    public class BrewAttempt
    {
        public double ActualDoseGrams { get; set; }
        public double ActualWaterTempC { get; set; }
        public double ActualExtractionSeconds { get; set; }
        public double ActualMilkVolumeMl { get; set; }
        public double ActualMilkTempC { get; set; }
        public MilkTexture SelectedTexture { get; set; }
    }

    public class BrewEvaluationResult
    {
        public double DoseAccuracy { get; set; }
        public double WaterTempAccuracy { get; set; }
        public double ExtractionAccuracy { get; set; }
        public double MilkVolumeAccuracy { get; set; }
        public double MilkTempAccuracy { get; set; }
        public double MilkTextureAccuracy { get; set; }
        public double OverallAccuracy { get; set; }
        public decimal AdjustedSellingPrice { get; set; }
        public List<string> CoachingTips { get; set; } = new List<string>();
    }

    public static class BrewEvaluator
    {
        public static double CalculateMetricAccuracy(double actual, double target)
        {
            if (target <= 0) return 1.0;
            double errorRatio = Math.Abs(actual - target) / target;
            return Math.Clamp(1.0 - errorRatio, 0.0, 1.0);
        }

        public static BrewEvaluationResult Evaluate(Recipe recipe, BrewAttempt attempt)
        {
            var result = new BrewEvaluationResult();
            var scores = new List<double>();

            result.DoseAccuracy = CalculateMetricAccuracy(attempt.ActualDoseGrams, recipe.TargetDoseGrams);
            scores.Add(result.DoseAccuracy);

            if (attempt.ActualDoseGrams < recipe.TargetDoseGrams - 0.5)
                result.CoachingTips.Add($"Under-dosed ({attempt.ActualDoseGrams:F1}g vs {recipe.TargetDoseGrams:F1}g): Water flows too fast through the puck, causing a weak, sour shot.");
            else if (attempt.ActualDoseGrams > recipe.TargetDoseGrams + 0.5)
                result.CoachingTips.Add($"Over-dosed ({attempt.ActualDoseGrams:F1}g vs {recipe.TargetDoseGrams:F1}g): Chokes the group head, leading to uneven, bitter extraction.");

            result.WaterTempAccuracy = CalculateMetricAccuracy(attempt.ActualWaterTempC, recipe.TargetWaterTempC);
            scores.Add(result.WaterTempAccuracy);

            if (attempt.ActualWaterTempC < recipe.TargetWaterTempC - 1.5)
                result.CoachingTips.Add($"Water too cool ({attempt.ActualWaterTempC:F1}°C vs {recipe.TargetWaterTempC:F1}°C): Fails to dissolve sweet oils, leaving sharp acidity.");
            else if (attempt.ActualWaterTempC > recipe.TargetWaterTempC + 1.5)
                result.CoachingTips.Add($"Water too hot ({attempt.ActualWaterTempC:F1}°C vs {recipe.TargetWaterTempC:F1}°C): Scalds coffee grounds and extracts harsh, astringent compounds.");

            result.ExtractionAccuracy = CalculateMetricAccuracy(attempt.ActualExtractionSeconds, recipe.TargetExtractionSeconds);
            scores.Add(result.ExtractionAccuracy);

            if (attempt.ActualExtractionSeconds < recipe.TargetExtractionSeconds - 2.0)
                result.CoachingTips.Add($"Under-extracted ({attempt.ActualExtractionSeconds:F1}s vs {recipe.TargetExtractionSeconds:F1}s): Shot stopped too early—tastes salty and sour with thin crema.");
            else if (attempt.ActualExtractionSeconds > recipe.TargetExtractionSeconds + 2.0)
                result.CoachingTips.Add($"Over-extracted ({attempt.ActualExtractionSeconds:F1}s vs {recipe.TargetExtractionSeconds:F1}s): Shot ran into blonding—tastes hollow, dry, and overly bitter.");

            if (recipe.RequiresMilk)
            {
                result.MilkVolumeAccuracy = CalculateMetricAccuracy(attempt.ActualMilkVolumeMl, recipe.TargetMilkVolumeMl);
                scores.Add(result.MilkVolumeAccuracy);

                if (Math.Abs(attempt.ActualMilkVolumeMl - recipe.TargetMilkVolumeMl) > recipe.TargetMilkVolumeMl * 0.1)
                    result.CoachingTips.Add($"Milk ratio off ({attempt.ActualMilkVolumeMl:F0}ml vs {recipe.TargetMilkVolumeMl:F0}ml): Throws off espresso-to-milk balance for a {recipe.Name}.");

                result.MilkTempAccuracy = CalculateMetricAccuracy(attempt.ActualMilkTempC, recipe.TargetMilkTempC);
                scores.Add(result.MilkTempAccuracy);

                if (attempt.ActualMilkTempC > 70.0)
                    result.CoachingTips.Add($"Milk scorched ({attempt.ActualMilkTempC:F1}°C): Above 70°C, milk proteins denature and lose natural lactose sweetness.");
                else if (attempt.ActualMilkTempC < recipe.TargetMilkTempC - 4.0)
                    result.CoachingTips.Add($"Milk lukewarm ({attempt.ActualMilkTempC:F1}°C vs {recipe.TargetMilkTempC:F1}°C): Drink cools too quickly and lacks silky mouthfeel.");

                result.MilkTextureAccuracy = attempt.SelectedTexture == recipe.RequiredTexture ? 1.0 : 0.0;
                scores.Add(result.MilkTextureAccuracy);

                if (result.MilkTextureAccuracy < 1.0)
                    result.CoachingTips.Add($"Wrong foam texture: {recipe.Name} requires '{Recipe.FormatTextureName(recipe.RequiredTexture)}' (you prepared '{Recipe.FormatTextureName(attempt.SelectedTexture)}').");
            }

            double sum = 0;
            foreach (var s in scores) sum += s;
            result.OverallAccuracy = sum / scores.Count;

            decimal multiplier = 1.0m + ((decimal)result.OverallAccuracy * 0.5m);
            result.AdjustedSellingPrice = Math.Round(recipe.BaseSellingPrice * multiplier, 2);

            if (result.CoachingTips.Count == 0)
            {
                result.CoachingTips.Add("Cafe-grade execution! Every brewing parameter hit the sweet spot.");
            }

            return result;
        }
    }
}
