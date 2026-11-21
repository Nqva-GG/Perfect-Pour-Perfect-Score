using System;
using System.Collections.Generic;

namespace BaristaTrainer
{
    class Program
    {
        static void Main(string[] args)
        {
            var recipes = Recipe.GetAllRecipes();
            var progression = new ProgressionManager(startingBalance: 20.00m);

            while (true)
            {
                Console.WriteLine("\n===================================================================================");
                Console.WriteLine("                   SPECIALTY COFFEE BARISTA SKILL TRAINER                          ");
                Console.WriteLine("===================================================================================");
                Console.WriteLine($" Cafe Balance: ${progression.Balance:F2}   |   Unlocked Up To: Level {progression.HighestUnlockedLevel}/8   |   Unlock Goal: 95%+ (3x)");
                Console.WriteLine("-----------------------------------------------------------------------------------");
                PrintRecipeMenu(recipes, progression);

                Console.WriteLine("\nEnter a Drink Level [1-8] to brew, [B] for $5.00 training grant if low on funds, or [Q] to quit:");
                Console.Write("> ");
                string? input = Console.ReadLine()?.Trim().ToUpper();

                if (input == "Q")
                {
                    Console.WriteLine("Thanks for training! Keep dialing in those shots.");
                    break;
                }

                if (input == "B")
                {
                    if (progression.Balance < 1.00m)
                    {
                        progression.AddEmergencyBailout(5.00m);
                        Console.WriteLine("+$5.00 training grant added! Press any key to continue...");
                    }
                    else
                    {
                        Console.WriteLine("Grant only available when balance is under $1.00. Press any key...");
                    }
                    Console.ReadKey(true);
                    continue;
                }

                if (!int.TryParse(input, out int selectedLevel) || selectedLevel < 1 || selectedLevel > recipes.Count)
                {
                    Console.WriteLine("Invalid selection. Press any key to try again...");
                    Console.ReadKey(true);
                    continue;
                }

                if (!progression.IsUnlocked(selectedLevel))
                {
                    Console.WriteLine($"Level {selectedLevel} is LOCKED! Score 95.0%+ three times on Level {progression.HighestUnlockedLevel} first.");
                    Console.WriteLine("Press any key to return...");
                    Console.ReadKey(true);
                    continue;
                }

                Recipe selectedRecipe = recipes[selectedLevel - 1];
                RunBrewSession(selectedRecipe, progression, recipes);
            }
        }

        static void PrintRecipeMenu(List<Recipe> recipes, ProgressionManager progression)
        {
            Console.WriteLine(" Lvl | Drink            | Status   | Mastery | Base Price | Cost  | Target Specs");
            Console.WriteLine("-----+------------------+----------+---------+------------+-------+----------------------------");

            foreach (var r in recipes)
            {
                bool unlocked = progression.IsUnlocked(r.Level);
                string status = unlocked ? "UNLOCKED" : "LOCKED  ";
                int mastery = progression.GetMasteryCount(r.Level);
                string specs = r.RequiresMilk
                    ? $"{r.TargetDoseGrams}g | {r.TargetWaterTempC}°C | {r.TargetExtractionSeconds}s | {r.TargetMilkVolumeMl}ml@{r.TargetMilkTempC}°C"
                    : $"{r.TargetDoseGrams}g | {r.TargetWaterTempC}°C | {r.TargetExtractionSeconds}s | Black";

                Console.WriteLine($"  {r.Level}  | {r.Name,-16} | {status} |   {mastery}/3   |   ${r.BaseSellingPrice,5:F2}   | ${r.IngredientCost,4:F2} | {specs}");
            }
        }

        static void RunBrewSession(Recipe recipe, ProgressionManager progression, List<Recipe> allRecipes)
        {
            if (!progression.TryPayForIngredients(recipe.IngredientCost))
            {
                Console.WriteLine($"\nNot enough balance (${progression.Balance:F2}) to cover ${recipe.IngredientCost:F2} in ingredients.");
                Console.WriteLine("Press [B] on the main menu for a training grant. Press any key...");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine("\n===================================================================================");
            Console.WriteLine($" BREWING LEVEL {recipe.Level}: {recipe.Name.ToUpper()}  (Ingredient Cost: -${recipe.IngredientCost:F2})");
            Console.WriteLine("===================================================================================");
            Console.WriteLine($" Target Recipe -> Dose: {recipe.TargetDoseGrams}g | Water: {recipe.TargetWaterTempC}°C | Time: {recipe.TargetExtractionSeconds}s");
            if (recipe.RequiresMilk)
            {
                Console.WriteLine($" Milk Target   -> Volume: {recipe.TargetMilkVolumeMl}ml | Temp: {recipe.TargetMilkTempC}°C | Texture: {Recipe.FormatTextureName(recipe.RequiredTexture)}");
            }

            var attempt = new BrewAttempt
            {
                ActualDoseGrams = MinigameEngine.PlayGrinderDoseMinigame(recipe.TargetDoseGrams),
                ActualWaterTempC = MinigameEngine.PlayWaterTempMinigame(recipe.TargetWaterTempC),
                ActualExtractionSeconds = MinigameEngine.PlayExtractionTimerMinigame(recipe.TargetExtractionSeconds)
            };

            if (recipe.RequiresMilk)
            {
                attempt.ActualMilkVolumeMl = MinigameEngine.PlayMilkVolumeMinigame(recipe.TargetMilkVolumeMl);
                attempt.ActualMilkTempC = MinigameEngine.PlayMilkSteamTempMinigame(recipe.TargetMilkTempC);
                attempt.SelectedTexture = MinigameEngine.PlayMilkTextureMinigame(recipe);
            }
            else
            {
                attempt.SelectedTexture = MilkTexture.None;
            }

            var result = BrewEvaluator.Evaluate(recipe, attempt);
            progression.AddEarnings(result.AdjustedSellingPrice);
            bool unlockedNext = progression.RecordBrewResult(recipe.Level, result.OverallAccuracy);

            Console.WriteLine("\n===================================================================================");
            Console.WriteLine($" BREW RESULTS: {recipe.Name.ToUpper()}");
            Console.WriteLine("===================================================================================");
            Console.WriteLine($"  * Coffee Dose Accuracy:      {result.DoseAccuracy * 100,6:F1}%  ({attempt.ActualDoseGrams:F1}g vs {recipe.TargetDoseGrams:F1}g)");
            Console.WriteLine($"  * Water Temp Accuracy:       {result.WaterTempAccuracy * 100,6:F1}%  ({attempt.ActualWaterTempC:F1}°C vs {recipe.TargetWaterTempC:F1}°C)");
            Console.WriteLine($"  * Extraction Time Accuracy:  {result.ExtractionAccuracy * 100,6:F1}%  ({attempt.ActualExtractionSeconds:F1}s vs {recipe.TargetExtractionSeconds:F1}s)");

            if (recipe.RequiresMilk)
            {
                Console.WriteLine($"  * Milk Volume Accuracy:      {result.MilkVolumeAccuracy * 100,6:F1}%  ({attempt.ActualMilkVolumeMl:F0}ml vs {recipe.TargetMilkVolumeMl:F0}ml)");
                Console.WriteLine($"  * Milk Temp Accuracy:        {result.MilkTempAccuracy * 100,6:F1}%  ({attempt.ActualMilkTempC:F1}°C vs {recipe.TargetMilkTempC:F1}°C)");
                Console.WriteLine($"  * Milk Texture Accuracy:     {result.MilkTextureAccuracy * 100,6:F1}%  ({Recipe.FormatTextureName(attempt.SelectedTexture)})");
            }

            Console.WriteLine("-----------------------------------------------------------------------------------");
            Console.WriteLine($"  OVERALL ACCURACY:            {result.OverallAccuracy * 100,6:F2}%");
            Console.WriteLine($"  AUTOMATIC SELLING PRICE:     ${result.AdjustedSellingPrice:F2}  (Base: ${recipe.BaseSellingPrice:F2} + Accuracy Bonus)");
            Console.WriteLine($"  UPDATED CAFE BALANCE:        ${progression.Balance:F2}");
            Console.WriteLine($"  LEVEL {recipe.Level} MASTERY PROGRESS:    {progression.GetMasteryCount(recipe.Level)}/3  (Requires 95.0%+ to count)");
            Console.WriteLine("-----------------------------------------------------------------------------------");

            Console.WriteLine(" BARISTA COACHING FEEDBACK:");
            foreach (var tip in result.CoachingTips)
            {
                Console.WriteLine($"  - {tip}");
            }

            if (unlockedNext)
            {
                var nextRecipe = allRecipes[progression.HighestUnlockedLevel - 1];
                Console.WriteLine("\n***********************************************************************************");
                Console.WriteLine($"  LEVEL UNLOCKED! You mastered {recipe.Name} (3/3) and unlocked Level {nextRecipe.Level}: {nextRecipe.Name}!");
                Console.WriteLine("***********************************************************************************");
            }

            Console.WriteLine("\nPress any key to return to the drink menu...");
            Console.ReadKey(true);
        }
    }
}
