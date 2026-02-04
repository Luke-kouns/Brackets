using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace GameSystems
{
    // All of these functions are for shop items, they include a description, cost, name, and a functionalty that generally includes changing some player stat.

    internal class HealthPotion(string name, string desc, int cost, double increase, int health_change) : IShopItem
    {
        public string Name { get; } = name;
        public string Description { get; } = desc;
        public int Cost { get; set; } = cost;
        public int Base_cost { get; set; } = cost;
        public double Percentage_increase { get; set; } = increase;

        // The amount to change health by.
        private readonly int health_change = health_change;

        public string GetInfo()
        {
            return Name + ": " + Description + "  -  " + Cost + " gold.";
        }

        public void ItemEffect()
        {
            LevelManager.player.ChangeHealth(LevelManager.player, health_change);
        }
    }

    internal class HealthIncrease(string name, string desc, int cost, double increase, int max_health_change) : IShopItem
    {
        public string Name { get; } = name;
        public string Description { get; } = desc;
        public int Cost { get; set; } = cost;
        public int Base_cost { get; set; } = cost;
        public double Percentage_increase { get; set; } = increase;

        // The amount to change health by.
        private readonly int health_change = max_health_change;

        public string GetInfo()
        {
            return Name + ": " + Description + "  -  " + Cost + " gold.";
        }

        public void ItemEffect()
        {
            LevelManager.player.Max_health += health_change;
            LevelManager.player.ChangeHealth(LevelManager.player, health_change);
        }
    }

    internal class StrengthIncrease(string name, string desc, int cost, double increase, int strength_change) : IShopItem
    {
        public string Name { get; } = name;
        public string Description { get; } = desc;
        public int Cost { get; set; } = cost;
        public int Base_cost { get; set; } = cost;
        public double Percentage_increase { get; set; } = increase;

        // The amount to change health by.
        private readonly int strength_change = strength_change;

        public string GetInfo()
        {
            return Name + ": " + Description + "  -  " + Cost + " gold.";
        }

        public void ItemEffect()
        {
            LevelManager.player.Strength += strength_change;
        }
    }

    internal class SightIncrease(string name, string desc, int cost, double increase, float sight_range_increase) : IShopItem
    {
        public string Name { get; } = name;
        public string Description { get; } = desc;
        public int Cost { get; set; } = cost;
        public int Base_cost { get; set; } = cost;
        public double Percentage_increase { get; set; } = increase;

        // The amount to change health by.
        private readonly float range_increase = sight_range_increase;

        public string GetInfo()
        {
            return Name + ": " + Description + "  -  " + Cost + " gold.";
        }

        public void ItemEffect()
        {
            LevelManager.player.fog_of_war_revealing_range += range_increase;
        }
    }

    internal class SpeedIncrease(string name, string desc, int cost, double increase, float speed_increase) : IShopItem
    {
        public string Name { get; } = name;
        public string Description { get; } = desc;
        public int Cost { get; set; } = cost;
        public int Base_cost { get; set; } = cost;
        public double Percentage_increase { get; set; } = increase;

        // The amount to change health by.
        private readonly float speed_increase = speed_increase;

        public string GetInfo()
        {
            return Name + ": " + Description + "  -  " + Cost + " gold.";
        }

        public void ItemEffect()
        {
            LevelManager.player.Speed += speed_increase;
        }
    }

    internal class EXPGatheringIncrease(string name, string desc, int cost, double increase, float EXP_gathering_increase) : IShopItem
    {
        public string Name { get; } = name;
        public string Description { get; } = desc;
        public int Cost { get; set; } = cost;
        public int Base_cost { get; set; } = cost;
        public double Percentage_increase { get; set; } = increase;

        // The amount to change health by.
        private readonly float EXP_gathering_increase = EXP_gathering_increase;

        public string GetInfo()
        {
            return Name + ": " + Description + "  -  " + Cost + " gold.";
        }

        public void ItemEffect()
        {
            LevelManager.player.EXP_multiplier += EXP_gathering_increase;
        }
    }

    internal class LootingSkillIncrease(string name, string desc, int cost, double increase, float looting_increase, int gold_gathering_increase) : IShopItem
    {
        public string Name { get; } = name;
        public string Description { get; } = desc;
        public int Cost { get; set; } = cost;
        public int Base_cost { get; set; } = cost;
        public double Percentage_increase { get; set; } = increase;

        // The amount to change health by.
        private readonly float looting_increase = looting_increase;
        private int gold_gathering_increase = gold_gathering_increase;

        public string GetInfo()
        {
            return Name + ": " + Description + "  -  " + Cost + " gold.";
        }

        public void ItemEffect()
        {
            LevelManager.player.weapon_drop_chance_increase += looting_increase;
            LevelManager.player.base_gold_increase += gold_gathering_increase;
        }
    }

    /// <summary>
    /// A collection of various shop items.
    /// </summary>
    internal class ShopItems
    {
        // Health
        static public HealthPotion health_potion_lvl1 = new("Health Potion", "A potion that restores 3 health", 20, .2, 3);
        public static HealthPotion health_potion_lvl2 = new("Health Potion", "A potion that restored 6 health", 35, .18, 6);
        public static HealthPotion health_potion_lvl3 = new("Health Potion", "A potion that restores 10 health", 60, .15, 10);

        // Health Increase
        public static HealthIncrease health_increase_lvl1 = new("Super Health Potion", "A potion that not only restores 3 health, but increase max health by 3", 50, .2, 3);
        public static HealthIncrease health_increase_lvl2 = new("Super Health Potion", "A potion that not only restores 6 health, but increase max health by 6", 90, .19, 6);
        public static HealthIncrease health_increase_lvl3 = new("Super Health Potion", "A potion that not only restores 10 health, but increase max health by 10", 150, .18, 10);

        // Strength Increase
        public static StrengthIncrease strength_increase_lvl1 = new("Steriods", "Enhances muscle mass, increasing strength by 1", 60, .2, 1);
        public static StrengthIncrease strength_increase_lvl2 = new("Fitness Magazine", "\"Read for 5 minutes and see an instant 2 point strength increase!\"", 100, .15, 2);
        public static StrengthIncrease strength_increase_lvl3 = new("Electrode Stimulation Therapy", "Uses electricity to enhance muscle fibers to +3, kinda freaky", 150, .15, 3);
        public static StrengthIncrease strength_increase_lvl4 = new("Actual workout session", "Actual hard work increases your strength by 5", 230, .1, 5);

        // fog of war range increase
        public static SightIncrease sight_increase_lvl1 = new("Cool Sunglasses", "They are stylish, but only give +1 sight", 65, .2, 1);
        public static SightIncrease sight_increase_lvl2 = new("Prescription Glasses", "Who took your eye exam down here? Eh, its +2 sight, who cares", 115, .15, 2);
        public static SightIncrease sight_increase_lvl3 = new("A flashlight", "who would've thought, a flashlight helps you see +3", 165, .13, 3);
        public static SightIncrease sight_increase_lvl4 = new("\"We have a light switch you know.\"", "\"wait, what?\"", 350, .1, 7);

        // Speed Increases
        public static SpeedIncrease speed_increase_lvl1 = new("Steriods", "Enhances muscle mass, Increasing speed by .25", 100, .2, .25f);
        public static SpeedIncrease speed_increase_lvl2 = new("Running Shoes", "Some stylish new swag, its +.5 speed too", 190, .18, .5f);
        public static SpeedIncrease speed_increase_lvl3 = new("Dummy's Guide to Walking", "\"Realize you've been walking wrong this entire time\"", 360, .16, 1);

        // EXP Gathering
        public static EXPGatheringIncrease EXP_increase_lvl1 = new("How To Book", "An insightful look that gives you +.3x EXP gathering", 75, .2, .3f);
        public static EXPGatheringIncrease EXP_increase_lvl2 = new("Practice and Repetition", "Gives you the skill you need to gather +.5x EXP", 125, .18, .5f);
        public static EXPGatheringIncrease EXP_increase_lvl3 = new("Looting III", "You knew I would have to refrence minecraft sometime (+1x EXP Gathering)", 225, .15, 1);

        // Looting.
        public static LootingSkillIncrease looting_increase_lvl1 = new("Magnet", "Helps find loose gold coins on corpses", 100, .2, 2, 2);
        public static LootingSkillIncrease looting_increase_lvl2 = new("Metal Detector", "REALLY helps with finding loose change", 175, .17, 5, 4);
        public static LootingSkillIncrease looting_increase_lvl3 = new("X-ray glasses", "You might think this would be useful for things other than finding loose change, but I dont want to code that", 280, .13, 7, 7);
    }

    internal class ShopTables
    {
        public static List<Type> shop_types = [typeof(HealthPotion), typeof(HealthIncrease), typeof(StrengthIncrease), typeof(SightIncrease), typeof(SpeedIncrease), typeof(EXPGatheringIncrease), typeof(LootingSkillIncrease)];

        public static List<IShopItem> shop_table_lvl1 = 
        [
            // Health:  36 / 100
            ShopItems.health_potion_lvl1,
            ShopItems.health_potion_lvl1,
            ShopItems.health_potion_lvl1,
            ShopItems.health_potion_lvl1,
            ShopItems.health_potion_lvl1,
            ShopItems.health_potion_lvl1,
            ShopItems.health_potion_lvl1,
            ShopItems.health_potion_lvl1,
            ShopItems.health_potion_lvl1,
            ShopItems.health_potion_lvl1,
            ShopItems.health_potion_lvl1, // 11 / 100

            ShopItems.health_potion_lvl2,
            ShopItems.health_potion_lvl2,
            ShopItems.health_potion_lvl2,
            ShopItems.health_potion_lvl2,
            ShopItems.health_potion_lvl2,
            ShopItems.health_potion_lvl2,
            ShopItems.health_potion_lvl2,
            ShopItems.health_potion_lvl2,
            ShopItems.health_potion_lvl2, // 9 / 100

            ShopItems.health_potion_lvl3,
            ShopItems.health_potion_lvl3,
            ShopItems.health_potion_lvl3,
            ShopItems.health_potion_lvl3,
            ShopItems.health_potion_lvl3,
            ShopItems.health_potion_lvl3, // 6 / 100

            ShopItems.health_increase_lvl1,
            ShopItems.health_increase_lvl1,
            ShopItems.health_increase_lvl1,
            ShopItems.health_increase_lvl1,
            ShopItems.health_increase_lvl1, // 5 / 100

            ShopItems.health_increase_lvl2,
            ShopItems.health_increase_lvl2,
            ShopItems.health_increase_lvl2, // 3 / 100

            ShopItems.health_increase_lvl3,
            ShopItems.health_increase_lvl3, // 2 / 100 chance

            // strength: 10 / 100
            ShopItems.strength_increase_lvl1,
            ShopItems.strength_increase_lvl1,
            ShopItems.strength_increase_lvl1,
            ShopItems.strength_increase_lvl1, // 4 / 100

            ShopItems.strength_increase_lvl2,
            ShopItems.strength_increase_lvl2,
            ShopItems.strength_increase_lvl2, // 3 / 100

            ShopItems.strength_increase_lvl3,
            ShopItems.strength_increase_lvl3, // 2 / 100

            ShopItems.strength_increase_lvl4, // 1 / 100

            // Speed 10 / 100
            ShopItems.speed_increase_lvl1,
            ShopItems.speed_increase_lvl1,
            ShopItems.speed_increase_lvl1,
            ShopItems.speed_increase_lvl1,
            ShopItems.speed_increase_lvl1, // 5 / 10

            ShopItems.speed_increase_lvl2,
            ShopItems.speed_increase_lvl2,
            ShopItems.speed_increase_lvl2, // 3 / 10

            ShopItems.speed_increase_lvl3,
            ShopItems.speed_increase_lvl3, // 2 / 10

            // Fog of war revealing range 17 / 100
            ShopItems.sight_increase_lvl1,
            ShopItems.sight_increase_lvl1,
            ShopItems.sight_increase_lvl1,
            ShopItems.sight_increase_lvl1,
            ShopItems.sight_increase_lvl1,
            ShopItems.sight_increase_lvl1,
            ShopItems.sight_increase_lvl1,
            ShopItems.sight_increase_lvl1, // 8 / 100

            ShopItems.sight_increase_lvl2,
            ShopItems.sight_increase_lvl2,
            ShopItems.sight_increase_lvl2,
            ShopItems.sight_increase_lvl2,
            ShopItems.sight_increase_lvl2, // 5 / 100

            ShopItems.sight_increase_lvl3,
            ShopItems.sight_increase_lvl3,
            ShopItems.sight_increase_lvl3, // 3 / 100

            ShopItems.sight_increase_lvl4, // 1 / 100

            // EXP boosters 16 / 100
            ShopItems.EXP_increase_lvl1,
            ShopItems.EXP_increase_lvl1,
            ShopItems.EXP_increase_lvl1,
            ShopItems.EXP_increase_lvl1,
            ShopItems.EXP_increase_lvl1,
            ShopItems.EXP_increase_lvl1,
            ShopItems.EXP_increase_lvl1,
            ShopItems.EXP_increase_lvl1, // 8 / 100

            ShopItems.EXP_increase_lvl2,
            ShopItems.EXP_increase_lvl2,
            ShopItems.EXP_increase_lvl2,
            ShopItems.EXP_increase_lvl2,
            ShopItems.EXP_increase_lvl2, // 5 / 100

            ShopItems.EXP_increase_lvl3,
            ShopItems.EXP_increase_lvl3,
            ShopItems.EXP_increase_lvl3, // 3 / 100

            // Looting boosters, 11 / 100
            ShopItems.looting_increase_lvl1,
            ShopItems.looting_increase_lvl1,
            ShopItems.looting_increase_lvl1,
            ShopItems.looting_increase_lvl1,
            ShopItems.looting_increase_lvl1, // 5 / 100

            ShopItems.looting_increase_lvl1,
            ShopItems.looting_increase_lvl1,
            ShopItems.looting_increase_lvl1,
            ShopItems.looting_increase_lvl1, // 4 / 100

            ShopItems.looting_increase_lvl1,
            ShopItems.looting_increase_lvl1, // 2 / 100
        ];

    }
}
