using System;
using System.Collections.Generic;

namespace BaristaTrainer
{
    public enum MilkTexture
    {
        None,
        ThickDollopFoam,
        ThinMicrofoam,
        ThickWetFoam,
        SilkyMicrofoam,
        LightMicrofoam,
        LightMicrofoamChocolate
    }

    public class Recipe
    {
        public int Level { get; }
        public string Name { get; }
        public double TargetDoseGrams { get; }
        public double TargetWaterTempC { get; }
        public double TargetExtractionSeconds { get; }
        public double TargetMilkVolumeMl { get; }
        public double TargetMilkTempC { get; }
        public MilkTexture RequiredTexture { get; }
        public decimal BaseSellingPrice { get; }
        public decimal IngredientCost { get; }

        public bool RequiresMilk => TargetMilkVolumeMl > 0;

        public Recipe(
            int level,
            string name,
            double doseGrams,
            double waterTempC,
            double extractionSeconds,
            double milkVolumeMl,
            double milkTempC,
            MilkTexture requiredTexture,
            decimal baseSellingPrice,
            decimal ingredientCost)
        {
            Level = level;
            Name = name;
            TargetDoseGrams = doseGrams;
            TargetWaterTempC = waterTempC;
            TargetExtractionSeconds = extractionSeconds;
            TargetMilkVolumeMl = milkVolumeMl;
            TargetMilkTempC = milkTempC;
            RequiredTexture = requiredTexture;
            BaseSellingPrice = baseSellingPrice;
            IngredientCost = ingredientCost;
        }

        public static List<Recipe> GetAllRecipes()
        {
            return new List<Recipe>
            {
                new Recipe(1, "Single Espresso", 9.0,  93.0, 28.0, 0.0,   0.0,  MilkTexture.None,                    3.50m, 0.18m),
                new Recipe(2, "Double Espresso", 18.0, 93.0, 28.0, 0.0,   0.0,  MilkTexture.None,                    4.00m, 0.36m),
                new Recipe(3, "Macchiato",       18.0, 93.0, 28.0, 15.0,  60.0, MilkTexture.ThickDollopFoam,         4.25m, 0.38m),
                new Recipe(4, "Cortado",         18.0, 93.0, 28.0, 60.0,  55.0, MilkTexture.ThinMicrofoam,           4.50m, 0.42m),
                new Recipe(5, "Cappuccino",      18.0, 93.0, 28.0, 120.0, 65.0, MilkTexture.ThickWetFoam,            4.75m, 0.48m),
                new Recipe(6, "Flat White",      18.0, 93.0, 21.0, 120.0, 60.0, MilkTexture.SilkyMicrofoam,          4.75m, 0.48m),
                new Recipe(7, "Latte",           18.0, 93.0, 28.0, 200.0, 65.0, MilkTexture.LightMicrofoam,          5.00m, 0.56m),
                new Recipe(8, "Mocha",           18.0, 93.0, 28.0, 200.0, 65.0, MilkTexture.LightMicrofoamChocolate, 5.50m, 0.79m)
            };
        }

        public static string FormatTextureName(MilkTexture texture)
        {
            return texture switch
            {
                MilkTexture.None => "None",
                MilkTexture.ThickDollopFoam => "Thick Dollop Foam",
                MilkTexture.ThinMicrofoam => "Thin Microfoam",
                MilkTexture.ThickWetFoam => "Thick Wet Foam",
                MilkTexture.SilkyMicrofoam => "Silky Microfoam",
                MilkTexture.LightMicrofoam => "Light Microfoam",
                MilkTexture.LightMicrofoamChocolate => "Light Microfoam + Chocolate",
                _ => texture.ToString()
            };
        }
    }
}
