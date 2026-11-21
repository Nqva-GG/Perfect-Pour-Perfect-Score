namespace BaristaTrainer3D;

public class Recipe
{
    public int Level { get; set; }
    public string Name { get; set; } = string.Empty;
    public double BasePrice { get; set; }
    public double IngredientCost { get; set; }
    public double TargetDoseGrams { get; set; }
    public double TargetTempCelsius { get; set; }
    public double TargetExtractionSeconds { get; set; }
    public bool RequiresMilk { get; set; }
    public double TargetMilkVolumeMl { get; set; }
    public double TargetMilkTempCelsius { get; set; }
    public double TargetAerationSeconds { get; set; }
    public bool HasChocolate { get; set; }

    public static List<Recipe> GetAllRecipes()
    {
        return new List<Recipe>
        {
            new Recipe
            {
                Level = 1,
                Name = "Single Espresso",
                BasePrice = 3.00,
                IngredientCost = 0.28,
                TargetDoseGrams = 9.0,
                TargetTempCelsius = 93.0,
                TargetExtractionSeconds = 27.0,
                RequiresMilk = false
            },
            new Recipe
            {
                Level = 2,
                Name = "Double Espresso",
                BasePrice = 3.75,
                IngredientCost = 0.45,
                TargetDoseGrams = 18.0,
                TargetTempCelsius = 93.0,
                TargetExtractionSeconds = 28.0,
                RequiresMilk = false
            },
            new Recipe
            {
                Level = 3,
                Name = "Macchiato",
                BasePrice = 4.25,
                IngredientCost = 0.38,
                TargetDoseGrams = 18.0,
                TargetTempCelsius = 93.0,
                TargetExtractionSeconds = 28.0,
                RequiresMilk = true,
                TargetMilkVolumeMl = 15.0,
                TargetMilkTempCelsius = 60.0,
                TargetAerationSeconds = 1.5
            },
            new Recipe
            {
                Level = 4,
                Name = "Cortado",
                BasePrice = 4.50,
                IngredientCost = 0.42,
                TargetDoseGrams = 18.0,
                TargetTempCelsius = 93.0,
                TargetExtractionSeconds = 28.0,
                RequiresMilk = true,
                TargetMilkVolumeMl = 60.0,
                TargetMilkTempCelsius = 55.0,
                TargetAerationSeconds = 1.5
            },
            new Recipe
            {
                Level = 5,
                Name = "Cappuccino",
                BasePrice = 4.75,
                IngredientCost = 0.48,
                TargetDoseGrams = 18.0,
                TargetTempCelsius = 93.0,
                TargetExtractionSeconds = 28.0,
                RequiresMilk = true,
                TargetMilkVolumeMl = 120.0,
                TargetMilkTempCelsius = 65.0,
                TargetAerationSeconds = 4.0
            },
            new Recipe
            {
                Level = 6,
                Name = "Flat White",
                BasePrice = 4.75,
                IngredientCost = 0.48,
                TargetDoseGrams = 18.0,
                TargetTempCelsius = 93.0,
                TargetExtractionSeconds = 21.0,
                RequiresMilk = true,
                TargetMilkVolumeMl = 120.0,
                TargetMilkTempCelsius = 60.0,
                TargetAerationSeconds = 1.5
            },
            new Recipe
            {
                Level = 7,
                Name = "Latte",
                BasePrice = 5.00,
                IngredientCost = 0.56,
                TargetDoseGrams = 18.0,
                TargetTempCelsius = 93.0,
                TargetExtractionSeconds = 28.0,
                RequiresMilk = true,
                TargetMilkVolumeMl = 200.0,
                TargetMilkTempCelsius = 65.0,
                TargetAerationSeconds = 2.5
            },
            new Recipe
            {
                Level = 8,
                Name = "Mocha",
                BasePrice = 5.50,
                IngredientCost = 0.79,
                TargetDoseGrams = 18.0,
                TargetTempCelsius = 93.0,
                TargetExtractionSeconds = 28.0,
                RequiresMilk = true,
                TargetMilkVolumeMl = 200.0,
                TargetMilkTempCelsius = 65.0,
                TargetAerationSeconds = 2.5,
                HasChocolate = true
            }
        };
    }
}
