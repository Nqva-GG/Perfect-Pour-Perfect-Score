namespace BaristaTrainer3D;

public class CustomerOrder
{
    public string OrderId { get; set; } = Guid.NewGuid().ToString("N")[..6];
    public string CustomerName { get; set; } = string.Empty;
    public string RegularTag { get; set; } = string.Empty;
    public string Dialogue { get; set; } = string.Empty;
    public string AvatarColor { get; set; } = "#d99b52";
    public int RecipeLevel { get; set; }
    public string DrinkName { get; set; } = string.Empty;
    public string ModifierLabel { get; set; } = "House Standard";
    public string MilkType { get; set; } = "Whole Milk";
    public double TipBonus { get; set; }

    public double TargetDoseGrams { get; set; }
    public double TargetTempCelsius { get; set; }
    public double TargetExtractionSeconds { get; set; }
    public bool RequiresMilk { get; set; }
    public double TargetMilkVolumeMl { get; set; }
    public double TargetMilkTempCelsius { get; set; }
    public double TargetAerationSeconds { get; set; }
    public bool HasChocolate { get; set; }
}

public static class CustomerOrderGenerator
{
    private static readonly Random _rng = new();

    private record CustomerPersona(string Name, string Tag, string Color, bool IsCoffeeNerd);

    private static readonly List<CustomerPersona> _personas = new()
    {
        new("Maya", "Architecture Student", "#c97a63", false),
        new("Julian", "Roastery Regular", "#6d9dc5", true),
        new("Elena", "Bookshop Owner", "#8fb996", false),
        new("Kenji", "Espresso Enthusiast", "#d9a05b", true),
        new("Sora", "Morning Commuter", "#b5838d", false),
        new("Mateo", "Vinyl Collector", "#7f9183", true)
    };

    public static CustomerOrder Generate(List<Recipe> allRecipes, int highestUnlockedLevel)
    {
        var unlocked = allRecipes.Where(r => r.Level <= highestUnlockedLevel).ToList();
        var recipe = unlocked[_rng.Next(unlocked.Count)];
        var persona = _personas[_rng.Next(_personas.Count)];

        var order = new CustomerOrder
        {
            CustomerName = persona.Name,
            RegularTag = persona.Tag,
            AvatarColor = persona.Color,
            RecipeLevel = recipe.Level,
            DrinkName = recipe.Name,
            TargetDoseGrams = recipe.TargetDoseGrams,
            TargetTempCelsius = recipe.TargetTempCelsius,
            TargetExtractionSeconds = recipe.TargetExtractionSeconds,
            RequiresMilk = recipe.RequiresMilk,
            TargetMilkVolumeMl = recipe.TargetMilkVolumeMl,
            TargetMilkTempCelsius = recipe.TargetMilkTempCelsius,
            TargetAerationSeconds = recipe.TargetAerationSeconds,
            HasChocolate = recipe.HasChocolate
        };

        int modRoll = _rng.Next(recipe.RequiresMilk ? 6 : 3);

        if (modRoll == 0)
        {
            order.ModifierLabel = "House Standard";
            order.TipBonus = 0.50;
            order.Dialogue = persona.IsCoffeeNerd
                ? $"Hey! Just a clean {recipe.Name} dialed to your house spec—love how balanced your roast is."
                : $"Morning! Could I get a {recipe.Name}? No rush at all, I'm enjoying the cafe vibe.";
        }
        else if (modRoll == 1)
        {
            order.ModifierLabel = "Ristretto Pull (-5s)";
            order.TargetExtractionSeconds = Math.Max(16.0, recipe.TargetExtractionSeconds - 5.0);
            order.TipBonus = 0.85;
            order.Dialogue = persona.IsCoffeeNerd
                ? $"Pull that {recipe.Name} as a ristretto—cut it around {order.TargetExtractionSeconds:0}s so it's extra syrupy and sweet."
                : $"Could you make my {recipe.Name} shorter and extra rich today? Less bitterness, super concentrated!";
        }
        else if (modRoll == 2)
        {
            order.ModifierLabel = "Lungo Pull (+5s)";
            order.TargetExtractionSeconds = recipe.TargetExtractionSeconds + 5.0;
            order.TipBonus = 0.85;
            order.Dialogue = persona.IsCoffeeNerd
                ? $"I'm feeling a lungo pull on a {recipe.Name} today—let it run closer to {order.TargetExtractionSeconds:0}s for floral clarity."
                : $"Can I get a {recipe.Name} pulled a little longer than usual? Want to sip it slowly while I read.";
        }
        else if (modRoll == 3)
        {
            order.ModifierLabel = "Oat Milk (58°C Max)";
            order.MilkType = "Barista Oat Milk";
            order.TargetMilkTempCelsius = Math.Min(58.0, recipe.TargetMilkTempCelsius - 3.0);
            order.TipBonus = 0.90;
            order.Dialogue = persona.IsCoffeeNerd
                ? $"Oat {recipe.Name} please—keep the steam around {order.TargetMilkTempCelsius:0}°C so the oat sweetness doesn't scorch."
                : $"Could we do oat milk in my {recipe.Name}? Not too hot so the oat flavor stays creamy!";
        }
        else if (modRoll == 4)
        {
            order.ModifierLabel = "Extra Hot (+5°C)";
            order.TargetMilkTempCelsius = Math.Min(70.0, recipe.TargetMilkTempCelsius + 5.0);
            order.TipBonus = 0.80;
            order.Dialogue = persona.IsCoffeeNerd
                ? $"Give me an extra-hot {recipe.Name}—take the pitcher up to {order.TargetMilkTempCelsius:0}°C for my walk."
                : $"It's chilly outside! Can you steam my {recipe.Name} extra hot today? Around {order.TargetMilkTempCelsius:0}°C would be amazing.";
        }
        else
        {
            order.ModifierLabel = "Warm / Kids Temp (50°C)";
            order.TargetMilkTempCelsius = 50.0;
            order.TipBonus = 0.80;
            order.Dialogue = persona.IsCoffeeNerd
                ? $"Can we do a warm {recipe.Name} right at 50°C? Ready to drink straight away."
                : $"Could you make my {recipe.Name} warm instead of piping hot? I want to drink it right at the bar.";
        }

        return order;
    }
}
