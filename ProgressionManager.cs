namespace BaristaTrainer3D;

public class PlayerState
{
    public double Balance { get; set; } = 15.00;
    public int HighestUnlockedLevel { get; set; } = 1;
    public Dictionary<int, int> MasteryCounts { get; set; } = new();
    public int TotalDrinksServed { get; set; } = 0;
    public double TotalRevenue { get; set; } = 0.0;
}

public class ProgressionManager
{
    private readonly PlayerState _state = new();
    private readonly List<Recipe> _recipes = Recipe.GetAllRecipes();
    private CustomerOrder _currentCustomer;

    public ProgressionManager()
    {
        foreach (var r in _recipes)
        {
            _state.MasteryCounts[r.Level] = 0;
        }
        _currentCustomer = CustomerOrderGenerator.Generate(_recipes, _state.HighestUnlockedLevel);
    }

    public object GetDashboardState()
    {
        var menu = _recipes.Select(r => new
        {
            r.Level,
            r.Name,
            r.BasePrice,
            r.IngredientCost,
            r.TargetDoseGrams,
            r.TargetTempCelsius,
            r.TargetExtractionSeconds,
            r.RequiresMilk,
            r.TargetMilkVolumeMl,
            r.TargetMilkTempCelsius,
            r.TargetAerationSeconds,
            r.HasChocolate,
            IsUnlocked = r.Level <= _state.HighestUnlockedLevel,
            MasteryCount = _state.MasteryCounts.GetValueOrDefault(r.Level, 0)
        });

        int timePhaseIndex = (_state.TotalDrinksServed / 2) % 4;
        string[] phaseNames = { "Morning Golden Hour", "Warm Afternoon", "Amber Sunset", "Cozy Night Shift" };

        return new
        {
            Balance = Math.Round(_state.Balance, 2),
            _state.HighestUnlockedLevel,
            _state.TotalDrinksServed,
            TotalRevenue = Math.Round(_state.TotalRevenue, 2),
            TimePhaseIndex = timePhaseIndex,
            TimePhaseName = phaseNames[timePhaseIndex],
            CurrentCustomer = _currentCustomer,
            Recipes = menu
        };
    }

    public CustomerOrder NextCustomer()
    {
        _currentCustomer = CustomerOrderGenerator.Generate(_recipes, _state.HighestUnlockedLevel);
        return _currentCustomer;
    }

    public BrewResult ProcessBrew(BrewSubmission submission)
    {
        var recipe = _recipes.FirstOrDefault(r => r.Level == submission.RecipeLevel);
        if (recipe == null)
            return new BrewResult { Success = false, Message = "Recipe not found." };

        if (recipe.Level > _state.HighestUnlockedLevel)
            return new BrewResult { Success = false, Message = "Recipe is locked." };

        if (!submission.IsTutorial && _state.Balance < recipe.IngredientCost)
            return new BrewResult { Success = false, Message = "Insufficient balance for ingredients." };

        if (!submission.IsTutorial)
        {
            _state.Balance -= recipe.IngredientCost;
        }

        var result = BrewEvaluator.Evaluate(recipe, submission);

        double totalCredit = result.SalePrice + result.TipEarned;
        _state.Balance = Math.Round(_state.Balance + totalCredit, 2);
        _state.TotalDrinksServed++;
        _state.TotalRevenue = Math.Round(_state.TotalRevenue + totalCredit, 2);

        if (result.QualifiedForMastery)
        {
            int current = _state.MasteryCounts.GetValueOrDefault(recipe.Level, 0);
            if (current < 3)
            {
                current++;
                _state.MasteryCounts[recipe.Level] = current;
            }

            if (current >= 3 && recipe.Level == _state.HighestUnlockedLevel && _state.HighestUnlockedLevel < _recipes.Count)
            {
                _state.HighestUnlockedLevel++;
                var nextRecipe = _recipes.First(r => r.Level == _state.HighestUnlockedLevel);
                result.UnlockedNextLevel = true;
                result.UnlockedRecipeName = nextRecipe.Name;
            }
        }

        if (submission.IsCustomerOrder)
        {
            _currentCustomer = CustomerOrderGenerator.Generate(_recipes, _state.HighestUnlockedLevel);
        }

        return result;
    }

    public double ClaimTrainingGrant()
    {
        if (_state.Balance < 2.00)
        {
            _state.Balance = Math.Round(_state.Balance + 5.00, 2);
        }
        return _state.Balance;
    }
}
