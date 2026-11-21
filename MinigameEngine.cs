using System;
using System.Diagnostics;
using System.Threading;

namespace BaristaTrainer
{
    public static class MinigameEngine
    {
        private static void ClearInputBuffer()
        {
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }
        }

        private static bool WasSpaceOrEnterPressed()
        {
            if (!Console.KeyAvailable) return false;
            var key = Console.ReadKey(true).Key;
            return key == ConsoleKey.Spacebar || key == ConsoleKey.Enter;
        }

        public static double PlayGrinderDoseMinigame(double targetGrams)
        {
            Console.WriteLine($"\n[STEP 1: GRINDER SCALE] Target Dose: {targetGrams:F1}g");
            Console.WriteLine("Real-life connection: Grind fresh beans into the portafilter on a digital scale.");
            Console.WriteLine("Press SPACE or ENTER when ready to start grinding...");
            ClearInputBuffer();
            Console.ReadKey(true);

            double currentGrams = 0.0;
            double maxGrams = targetGrams * 1.45;
            var sw = Stopwatch.StartNew();

            Console.WriteLine("Grinding... Press [SPACE] to stop the burr grinder!");
            while (currentGrams < maxGrams)
            {
                currentGrams = Math.Round(sw.Elapsed.TotalSeconds * 6.5, 1);
                int barLength = (int)Math.Clamp((currentGrams / maxGrams) * 30, 0, 30);
                string bar = new string('#', barLength).PadRight(30, '-');

                Console.Write($"\rScale: [{bar}] {currentGrams,5:F1}g / Target: {targetGrams:F1}g   ");

                if (WasSpaceOrEnterPressed())
                    break;

                Thread.Sleep(35);
            }

            Console.WriteLine($"\n-> Dosed {currentGrams:F1}g of ground coffee.");
            return currentGrams;
        }

        public static double PlayWaterTempMinigame(double targetTempC)
        {
            Console.WriteLine($"\n[STEP 2: PID BOILER TEMP] Target Water Temp: {targetTempC:F1}°C");
            Console.WriteLine("Real-life connection: Lock in group-head water stability before pulling the shot.");
            Console.WriteLine("Press SPACE or ENTER to start the boiler sweep...");
            ClearInputBuffer();
            Console.ReadKey(true);

            var sw = Stopwatch.StartNew();
            double currentTemp = 88.0;

            Console.WriteLine("Stabilizing boiler... Press [SPACE] right at 93.0°C!");
            while (true)
            {
                double wave = Math.Sin(sw.Elapsed.TotalSeconds * 2.4);
                currentTemp = Math.Round(93.0 + (wave * 7.0), 1);

                int pos = (int)Math.Clamp(((currentTemp - 86.0) / 14.0) * 28, 0, 28);
                char[] track = new string('-', 29).ToCharArray();
                track[14] = '|';
                track[pos] = 'O';

                Console.Write($"\rBoiler: [{new string(track)}] {currentTemp,5:F1}°C (Target: {targetTempC:F1}°C)   ");

                if (WasSpaceOrEnterPressed())
                    break;

                Thread.Sleep(35);
            }

            Console.WriteLine($"\n-> Locked brew water at {currentTemp:F1}°C.");
            return currentTemp;
        }

        public static double PlayExtractionTimerMinigame(double targetSeconds)
        {
            Console.WriteLine($"\n[STEP 3: SHOT EXTRACTION TIMER] Target Extraction: {targetSeconds:F1}s");
            Console.WriteLine("Real-life connection: Watch the espresso stream (pre-infusion -> honey crema -> blonding) and stop the pump.");
            Console.WriteLine("Press SPACE or ENTER to engage the espresso pump...");
            ClearInputBuffer();
            Console.ReadKey(true);

            const double speedMultiplier = 2.5;
            double maxSeconds = targetSeconds * 1.4;
            var sw = Stopwatch.StartNew();
            double shotSeconds = 0.0;

            Console.WriteLine("Pump ON... Press [SPACE] to stop the shot!");
            while (shotSeconds < maxSeconds)
            {
                shotSeconds = Math.Round(sw.Elapsed.TotalSeconds * speedMultiplier, 1);

                string visualCue = shotSeconds switch
                {
                    < 6.0 => "Pre-infusion (first dark drops)",
                    < 18.0 => "Rich hazelnut tiger-striping",
                    <= 30.0 => "Thick golden crema flow",
                    _ => "WARNING: Stream turning pale/blonding!"
                };

                Console.Write($"\rTimer: {shotSeconds,5:F1}s / {targetSeconds:F1}s  |  {visualCue,-38}");

                if (WasSpaceOrEnterPressed())
                    break;

                Thread.Sleep(35);
            }

            Console.WriteLine($"\n-> Stopped extraction at {shotSeconds:F1}s.");
            return shotSeconds;
        }

        public static double PlayMilkVolumeMinigame(double targetMl)
        {
            Console.WriteLine($"\n[STEP 4: COLD MILK PITCHER POUR] Target Milk Volume: {targetMl:F0}ml");
            Console.WriteLine("Real-life connection: Pour cold whole milk to the exact pitcher fill line for proper drink ratio.");
            Console.WriteLine("Press SPACE or ENTER to begin pouring milk...");
            ClearInputBuffer();
            Console.ReadKey(true);

            double maxMl = Math.Max(targetMl * 1.5, 40.0);
            double ratePerSec = maxMl / 5.5;
            var sw = Stopwatch.StartNew();
            double currentMl = 0.0;

            Console.WriteLine("Pouring milk... Press [SPACE] to stop!");
            while (currentMl < maxMl)
            {
                currentMl = Math.Round(sw.Elapsed.TotalSeconds * ratePerSec, 0);
                int barLen = (int)Math.Clamp((currentMl / maxMl) * 30, 0, 30);
                string bar = new string('~', barLen).PadRight(30, '.');

                Console.Write($"\rPitcher: [{bar}] {currentMl,4:F0}ml / Target: {targetMl:F0}ml   ");

                if (WasSpaceOrEnterPressed())
                    break;

                Thread.Sleep(35);
            }

            Console.WriteLine($"\n-> Poured {currentMl:F0}ml of cold milk.");
            return currentMl;
        }

        public static double PlayMilkSteamTempMinigame(double targetTempC)
        {
            Console.WriteLine($"\n[STEP 5: STEAM WAND THERMOMETER] Target Milk Temp: {targetTempC:F1}°C");
            Console.WriteLine("Real-life connection: Submerge wand tip to whirlpool milk; shut off valve before scalding (>70°C).");
            Console.WriteLine("Press SPACE or ENTER to open the steam valve...");
            ClearInputBuffer();
            Console.ReadKey(true);

            var sw = Stopwatch.StartNew();
            double currentTemp = 6.0;

            Console.WriteLine("Steaming milk... Press [SPACE] to close steam valve!");
            while (currentTemp < 85.0)
            {
                currentTemp = Math.Round(6.0 + (sw.Elapsed.TotalSeconds * 10.5), 1);

                string status = currentTemp switch
                {
                    < 38.0 => "Cold - stretching phase",
                    < 52.0 => "Warm - texturing whirlpool",
                    <= 67.0 => "Sweet spot zone!",
                    _ => "DANGER: Scalding milk!"
                };

                Console.Write($"\rThermometer: {currentTemp,5:F1}°C / {targetTempC:F1}°C  |  {status,-28}");

                if (WasSpaceOrEnterPressed())
                    break;

                Thread.Sleep(35);
            }

            Console.WriteLine($"\n-> Shut off steam at {currentTemp:F1}°C.");
            return currentTemp;
        }

        public static MilkTexture PlayMilkTextureMinigame(Recipe recipe)
        {
            Console.WriteLine($"\n[STEP 6: AERATION & FOAM TEXTURE] Target Texture: {Recipe.FormatTextureName(recipe.RequiredTexture)}");
            Console.WriteLine("Real-life connection: Match the aeration time ('paper-tearing' hiss) to the drink's required foam.");
            Console.WriteLine("Choose the milk texture technique to finish the pitcher:");
            Console.WriteLine("  1. Thick Dollop Foam (3-4s heavy aeration, spooned foam cap)");
            Console.WriteLine("  2. Thin Microfoam (1s subtle hiss, glossy paint-like finish)");
            Console.WriteLine("  3. Thick Wet Foam (3s steady aeration, velvety high-volume foam)");
            Console.WriteLine("  4. Silky Microfoam (1.5s gentle hiss, tight micro-bubbles for latte art)");
            Console.WriteLine("  5. Light Microfoam (2s light aeration, smooth creamy body)");
            Console.WriteLine("  6. Light Microfoam + Chocolate (2s light aeration + whisked 15ml chocolate syrup)");

            ClearInputBuffer();
            while (true)
            {
                Console.Write("Select texture [1-6]: ");
                var key = Console.ReadKey(true).KeyChar;
                Console.WriteLine(key);

                switch (key)
                {
                    case '1': return MilkTexture.ThickDollopFoam;
                    case '2': return MilkTexture.ThinMicrofoam;
                    case '3': return MilkTexture.ThickWetFoam;
                    case '4': return MilkTexture.SilkyMicrofoam;
                    case '5': return MilkTexture.LightMicrofoam;
                    case '6': return MilkTexture.LightMicrofoamChocolate;
                    default:
                        Console.WriteLine("Invalid choice. Press a number from 1 to 6.");
                        break;
                }
            }
        }
    }
}
