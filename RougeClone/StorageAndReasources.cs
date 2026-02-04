using GameSystems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using Utility;

namespace GameSystems
{
    internal static class Enemies
    {
        // Level Number One Entities
        public static readonly BasicEnemy Skeleton_lvl1 = new('|', "Skeleton", 3, 1, 3, 1, Weapons.short_sword, 5, new(0, 2), null, 5f); // The esiest, most common enemy
        public static readonly BasicEnemy Goblin_lvl1 = new('!', "Goblin", 4, 2, 4, 1, Weapons.short_sword, 10, new(4, 7), null, 5f); // Goblins are fast but easy to kill
        public static readonly BasicEnemy Troll_lvl1 = new('#', "Troll", 12, .5, 7, 1, Weapons.fist, 15, new(6, 7), null, 3.5f); // Trolls are slow, but have decent health and damage. They are easy to take care of if alone.
        public static readonly BasicEnemy Giant_lvl1 = new('8', "Giant", 23, .25, 21, 1, Weapons.hammer, 35, new(3, 4), null, 6f); // Giants do a LOT of damage, and have a LOT of health, but are REALLY slow. Mainly they are obsticles.
        public static readonly BasicEnemy Orc_lvl1 = new('&', "Orc", 10, 1.5f, 12, 1f, Weapons.orc_cleaver, 35, new(7, 10), null, 3f); // A mini bross kind of, it is unlickly they wont get a hit, it may be better to avoid them if possible.

        // Level Number Two Entities
        public static readonly BasicEnemy Skeleton_lvl2 = new('|', "Skeleton", 3, 1, 4, 1, Weapons.pike, 15, new(2, 5), null, 5f); // Level two skeletons are largly the same, but they get a pike.
        public static readonly BasicEnemy Goblin_lvl2 = new('!', "Goblin", 4, 2, 6, 1, Weapons.short_sword, 25, new(6, 10), null, 5f); // Just updated the values to corresdpond with new diffuculty level
        public static readonly BasicEnemy Kobold_lvl1 = new('$', "Kobold", 14, 1, 3, 1, Weapons.short_sword, 25, new(6, 10), null, 5f); // An annoying common enemy, kinda like a kamakazi. They will just tank a hit and hit back.
        public static readonly BasicEnemy Serpent_warrior_lvl1 = new('~', "Serpent Warrior", 10, 1, 12, 1.5f, Weapons.serpintine_trident, 45, new(10, 14), null, 4f); // The mini boss of the second level, not as fast, but has a LOT of range.
    }

    /// <summary>
    /// The entities that occupy a level but are not enemies.
    /// </summary>
    internal static class ChestTables
    {
        // Level Number One Chests:

        // The most common chest, doesnt do very much.
        public static readonly Chest lvl1_chest_1 = new(
        [
            new("nothing", 0),
            new("nothing", 0),
            new("nothing", 0),
            new("nothing", 0), // 4 / 15, a one in three chance
            new("gold", 10),
            new("gold", 10),
            new("gold", 10),
            new("gold", 20),
            new("gold", 20),
            new("gold", 30), // 6 / 15 (2/5) chance to get gold
            new("EXP", 25),
            new("EXP", 25),
            new("EXP", 25),
            new("EXP", 50),
            new("EXP", 50), // 5 / 15 chance for XP
        ], null);

        // The second most common chest, focusses more on gold than EXP
        public static readonly Chest lvl1_chest_2 = new(
        [
            new("nothing", 0),
            new("nothing", 0),
            new("nothing", 0), // 3 / 15 chance to get nothing.
            new("gold", 20),
            new("gold", 20),
            new("gold", 20),
            new("gold", 30),
            new("gold", 30),
            new("gold", 40),
            new("gold", 40), // 7 / 15 chance to get gold
            new("health", 2),
            new("health", 2),
            new("health", 3),
            new("health", 3),
            new("health", 4), // 5 / 15 chance to regain some health
        ], null);

        // The second most common chest, this one has more EXP and some level ups even.
        public static readonly Chest lvl1_chest_3 = new(
        [
            new("nothing", 0),
            new("nothing", 0),
            new("nothing", 0), // 3/ 15 chance to get nothing.
            new("EXP", 30),
            new("EXP", 30),
            new("EXP", 30),
            new("EXP", 50),
            new("EXP", 50), // 5 / 15 chance to get EXP
            new("level_up", 1),
            new("level_up", 1), // 2 / 15 chance to get a level up
            new("health", 2),
            new("health", 2),
            new("health", 3),
            new("health", 3),
            new("health", 5), // 5 / 15 chance to get health.
        ], null);

        public static List<Chest> lvl_1_chests = [lvl1_chest_1, lvl1_chest_2, lvl1_chest_3];

        // Level Number two Chests:

        // The most common chest, doesnt do very much.
        public static readonly Chest lvl2_chest_1 = new(
        [
            new("nothing", 0),
            new("nothing", 0),
            new("nothing", 0),
            new("nothing", 0), // 4 / 15, a one in three chance
            new("gold", 15),
            new("gold", 15),
            new("gold", 15),
            new("gold", 30),
            new("gold", 30),
            new("gold", 50), // 6 / 15 (2/5) chance to get gold
            new("EXP", 40),
            new("EXP", 40),
            new("EXP", 40),
            new("EXP", 90),
            new("EXP", 90), // 5 / 15 chance for XP
        ], null);

        // The second most common chest, focusses more on gold than EXP
        public static readonly Chest lvl2_chest_2 = new(
        [
            new("nothing", 0),
            new("nothing", 0),
            new("nothing", 0), // 3 / 15 chance to get nothing.
            new("gold", 30),
            new("gold", 30),
            new("gold", 30),
            new("gold", 50),
            new("gold", 50),
            new("gold", 70),
            new("gold", 70), // 7 / 15 chance to get gold
            new("health", 3),
            new("health", 3),
            new("health", 5),
            new("health", 5),
            new("health", 7), // 5 / 15 chance to regain some health
        ], null);

        // The second most common chest, this one has more EXP and some level ups even.
        public static readonly Chest lvl2_chest_3 = new(
        [
            new("nothing", 0),
            new("nothing", 0),
            new("nothing", 0), // 3/ 15 chance to get nothing.
            new("EXP", 50),
            new("EXP", 50),
            new("EXP", 50),
            new("EXP", 90),
            new("EXP", 90), // 5 / 15 chance to get EXP
            new("level_up", 1),
            new("level_up", 1), // 2 / 15 chance to get a level up
            new("health", 3),
            new("health", 3),
            new("health", 5),
            new("health", 5),
            new("health", 8), // 5 / 15 chance to get health.
        ], null);

        public static List<Chest> lvl_2_chests = [lvl2_chest_1, lvl2_chest_2, lvl2_chest_3];
    }

    internal static class RoomPopulations
    {
        public static readonly IEntity[] standard_room_entities_lvl1 =
        [
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1,
            Enemies.Skeleton_lvl1, // A total of 16 out of 40 (35% chance)

            Enemies.Goblin_lvl1,
            Enemies.Goblin_lvl1,
            Enemies.Goblin_lvl1,
            Enemies.Goblin_lvl1,
            Enemies.Goblin_lvl1,
            Enemies.Goblin_lvl1,
            Enemies.Goblin_lvl1,
            Enemies.Goblin_lvl1,
            Enemies.Goblin_lvl1, // A total of 8 out of 40 (22.5% chance)

            Enemies.Troll_lvl1,
            Enemies.Troll_lvl1,
            Enemies.Troll_lvl1,
            Enemies.Troll_lvl1,
            Enemies.Troll_lvl1,
            Enemies.Troll_lvl1,
            Enemies.Troll_lvl1,
            Enemies.Troll_lvl1, // A total of 8 out of 40 (15% chance)

            Enemies.Giant_lvl1,
            Enemies.Giant_lvl1,
            Enemies.Giant_lvl1,
            Enemies.Giant_lvl1,
            Enemies.Giant_lvl1,
            Enemies.Giant_lvl1, // A total of 6 out of 40 (10% chance)

            Enemies.Orc_lvl1, // A total of 1 out of 40 (2.5% chance)
        ];

        public static readonly IEntity[] standard_room_entities_lvl2 =
        [
            // 50 total enemies

            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2,
            Enemies.Goblin_lvl2, // 15 / 50 = 30 % chance

            Enemies.Skeleton_lvl2,
            Enemies.Skeleton_lvl2,
            Enemies.Skeleton_lvl2,
            Enemies.Skeleton_lvl2,
            Enemies.Skeleton_lvl2,
            Enemies.Skeleton_lvl2,
            Enemies.Skeleton_lvl2,
            Enemies.Skeleton_lvl2,
            Enemies.Skeleton_lvl2,
            Enemies.Skeleton_lvl2, // 10 / 50 = 20% chance

            Enemies.Kobold_lvl1,
            Enemies.Kobold_lvl1,
            Enemies.Kobold_lvl1,
            Enemies.Kobold_lvl1,
            Enemies.Kobold_lvl1,
            Enemies.Kobold_lvl1,
            Enemies.Kobold_lvl1,
            Enemies.Kobold_lvl1,
            Enemies.Kobold_lvl1,
            Enemies.Kobold_lvl1, // 10 / 50 = 20% chance

            Enemies.Giant_lvl1,
            Enemies.Giant_lvl1,
            Enemies.Giant_lvl1,
            Enemies.Giant_lvl1,
            Enemies.Giant_lvl1,
            Enemies.Giant_lvl1,
            Enemies.Giant_lvl1, // 7 / 50 = 14% chance

            Enemies.Orc_lvl1,
            Enemies.Orc_lvl1,
            Enemies.Orc_lvl1,
            Enemies.Orc_lvl1,
            Enemies.Orc_lvl1, // 5 / 50 = 10% chance

            Enemies.Serpent_warrior_lvl1,
            Enemies.Serpent_warrior_lvl1,
            Enemies.Serpent_warrior_lvl1, // 3 / 50 = 6% chance
        ];
    }

    internal static class LevelUpResources
    {
        /// <summary>
        /// The universal index when it comes to leveling up, regulates the amount of EXP needed and what the level up will do
        /// Whenever the index is changed, then one is added to the EXP requirement, which recalculates it with the new Index
        /// </summary>
        public static int Index
        {
            get { return _index; }
            set
            {
                _index = value;

                EXP_requirement++;

                // Updated the costs of the shop items based on the new level.
                foreach (IShopItem i in LevelManager.current_level.shop_items)
                {
                    i.UpdateCost();
                }
            }
        }
        private static int _index = 0;

        /// <summary>
        /// The required EXP for a level up, is determined by the 100 times 1.06 to the Index power.
        /// </summary>
        public static int EXP_requirement
        {
            get { return _EXP_requirement; }
            set
            {
                _EXP_requirement = (int)Math.Round((double)(175 + (25 * Index) + (25 * (.20 * Index))));
            }
        }
        private static int _EXP_requirement = 175;

        /// <summary>
        /// The array that keeps track of the effect of level ups. (represented by key-value pairs)
        /// The key marks where the level up goes, the value dictates the amount to change, always add this value,
        /// it'll be negative if something is to be decreased.
        /// </summary>
        public static readonly KeyValuePair<string, float>[] level_up_array =
        [
            new("health", 3),
            new("strength", 2),
            new("health", 3),
            new("strength", 2),
            new("health", 3),
            new("range", .5f),
            new("health", 3),
            new("strength", 2),
            new("health", 3),
            new("speed", 1)
        ];
    }

    internal static class LevelManager
    {
        readonly static public Player player = new(null);
        static public List<Level> levels =
        [
            
            /*new Level(player, new Vector2(0, 0), 30, 30, new int[30, 30] // Level One
            {
{ 1,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0, 0, 0},
{ 1,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0, 0 },
{ 1,  1,  1,  1,  1,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  0, 0 },
{ 1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  0, 0 },
{ 1,  1,  1,  1,  1,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  0, 0 },
{ 0,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  0, 0 },
{ 0,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  0, 0 },
{ 0,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  0, 0 },
{ 0,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  0, 0 },
{ 0,  0,  1,  1,  1,  1,  0,  0,  1,  1,  1,  1,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  0, 0 },
{ 0,  0,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  1,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  0,  1,  0,  0,  1,  0, 0 },
{ 0,  0,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  1,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  0,  1,  0,  0,  1,  0, 0 },
{ 0,  0,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  1,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  0,  1,  0,  0,  1,  0, 0 },
{ 0,  0,  1,  1,  1,  1,  0,  0,  0,  0,  0,  0,  1,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  0,  1,  0,  0,  1,  0, 0 },
{ 0,  0,  1,  1,  1,  1,  0,  0,  0,  0,  0,  1,  1,  1,  1,  0,  1,  1,  1,  1,  1,  1,  1,  0,  1,  0,  0,  1,  0, 0 },
{ 0,  0,  1,  1,  1,  1,  0,  0,  0,  0,  0,  1,  1,  1,  1,  0,  1,  1,  1,  1,  1,  1,  1,  0,  1,  0,  0,  1,  0, 0 },
{ 0,  0,  0,  1,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  0,  1,  1,  1,  1,  1,  1,  1,  1,  1,  0,  0,  1,  0, 0 },
{ 0,  0,  0,  1,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  0,  1,  1,  1,  1,  1,  1,  1,  0,  0,  0,  0,  1,  0, 0 },
{ 0,  0,  0,  1,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  0,  1,  1,  1,  1,  1,  1,  1,  0,  0,  0,  0,  1,  0, 0 },
{ 0,  0,  0,  1,  1,  1,  1,  1,  1,  0,  0,  1,  1,  1,  1,  0,  1,  1,  1,  1,  1,  1,  1,  0,  0,  0,  0,  1,  0, 0 },
{ 0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  0,  1,  1,  1,  1,  1,  1,  1,  0,  0,  1,  1,  1,  1, 0 },
{ 0,  0,  0,  1,  1,  1,  1,  1,  1,  0,  0,  1,  1,  1,  1,  0,  1,  1,  1,  1,  1,  1,  1,  0,  0,  1,  1,  1,  1, 0 },
{ 0,  0,  0,  1,  1,  1,  1,  1,  1,  0,  0,  0,  1,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  0,  0,  1,  1,  1,  1, 0 },
{ 0,  0,  0,  1,  1,  1,  1,  1,  1,  0,  0,  0,  1,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  0,  0,  1,  1,  1,  1, 0 },
{ 0,  0,  0,  1,  1,  1,  1,  1,  1,  0,  0,  0,  1,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  0,  0,  1,  1,  1,  1, 0 },
{ 0,  0,  0,  1,  1,  1,  1,  1,  1,  0,  0,  0,  1,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  0,  0,  1,  1,  1,  1, 0 },
{ 0,  0,  0,  1,  1,  1,  1,  1,  1,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  0,  0,  1,  1,  1,  1, 0 },
{ 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  0,  0,  1,  1,  1,  1, 0 },
{ 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1,  1,  1,  1,  0,  0,  1,  1,  1,  1, 0 },
{ 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  1,  1,  1,  1, 0 },
            },
                [
                Enemies.Goblin.Clone(new GameSpace(new Vector2(4, 4))),
                Enemies.Goblin.Clone(new GameSpace(new Vector2(28, 28))),
                Enemies.Troll.Clone(new GameSpace(new Vector2(12, 6)))
                ])
            */
            new Level(player, 40, 40, RoomPopulations.standard_room_entities_lvl1, ChestTables.lvl_1_chests, new Vector2(1, 3), new Vector2(4, 6), new Vector2(8, 11), ShopTables.shop_table_lvl1),
            new Level(player, 40, 40, RoomPopulations.standard_room_entities_lvl2, ChestTables.lvl_2_chests, new Vector2(1, 2), new Vector2(3, 5), new Vector2(6, 9), ShopTables.shop_table_lvl1),
        ];
        static public int current_level_number { get; set; } = 0;
        static public Level current_level { get; set; } = levels[current_level_number];

        // In order to make the pricing more appropreite for each level, because the amount of gold enemies drop will increase, we need to multiply the base prices for each level
        public const float Cost_per_level_multiplier = 1.23f;

        static public string text_display { get; set; } = "";

        /// <summary>
        /// Changes levels to a level of given index, changes the current level and number, along with revealing spaces close to the players start position
        /// </summary>
        /// <param name="new_level_number">The index of the new level on the levels array, current_level_number + 1 means next level</param>
        static public void ChangeLevel(int new_level_number)
        {
            current_level_number = new_level_number;
            current_level = levels[current_level_number];

            // places the player at the starting spot
            current_level.player.Current_Space = current_level.level[(int)current_level.player_start_pos.Y, (int)current_level.player_start_pos.X];
            current_level.level[(int)current_level.player_start_pos.Y, (int)current_level.player_start_pos.X].entity = current_level.player;

            // Reveals squares around the players staring position, but a bit more range
            Level.RevealSquaresInRange(current_level.player, current_level.player.fog_of_war_revealing_range + 1);

            // Updates the cost of all the new items (just in case they werent changed before).
            foreach(IShopItem item in current_level.shop_items)
            {
                item.UpdateCost();
            }
        }

        static public void BottomTextDisplay(string text)
        {
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write("                                                                                                                          ");
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write(text);
        }
    }

    [Serializable]
    internal class InvalidMoveException : Exception
    {
        public InvalidMoveException() { }
        public InvalidMoveException(string message) : base(message) { }
        public InvalidMoveException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// A pattern coresponding to the range of the 
    /// </summary>
    internal struct RangePattern
    {
        // A 2D array that represents the attack pattern
        public int[,] pattern;
        private int height;
        private int width;
        private Vector2 pattern_center;

        // Constructor
        public RangePattern(int[,] pattern)
        {
            this.pattern = pattern;
            height = pattern.GetLength(0);
            width = pattern.GetLength(1);
            pattern_center = new((int)((width / 2) + 1), (int)((height / 2) + 1));
        }

        /// <summary>
        /// Checks a space from a search compaired to the pattern 
        /// </summary>
        /// <param name="direction">The direction the attack / search was directed</param>
        /// <param name="position_relative_to_origin">The position of the space to check relative to the origin of the search</param>
        /// <returns>If the space in the search would be allowed in the pattern</returns>
        public readonly bool CheckSpaceAgainstPattern(Vector2 direction, Vector2 position_relative_to_origin)
        {
            // To do this, we reallign every space to what it would be if the input direction was towards the top (because this is the way the pattern will be)
            // Then we will shift the new position based on the size of the pattern so that all needed values are positive (because of the array)
            // Then we will check them against the pattern to see if it fits.

            //Console.WriteLine($"Rearranging the spot to be upward");
            if (direction == new Vector2(0, 1)) // if the direction is down, switch both signs
            {
                //Console.WriteLine($"The origional direction was down.");
                position_relative_to_origin.X *= -1;
                position_relative_to_origin.Y *= -1;
            }
            else if (direction == new Vector2(1, 0)) // If the direction is to the right, its a bit more complicated
            {
                //Console.WriteLine($"The origional direction was to the right");
                // First we change the values on the X axis
                if (position_relative_to_origin.Y == 0)
                {
                    //Console.WriteLine($"It was on the X Axis");
                    position_relative_to_origin.Y = -position_relative_to_origin.X;
                    position_relative_to_origin.X = 0;
                }
                // then we change points non on the X-axis (switched sign because of 2d array)
                else
                {
                    //Console.WriteLine($"It was above the X axis");
                    // First we need to change the X and the Y
                    int stored_x = (int)position_relative_to_origin.X;
                    position_relative_to_origin.X = position_relative_to_origin.Y;
                    position_relative_to_origin.Y = stored_x;

                    // Then we switch the sign of the Y.
                    position_relative_to_origin.Y *= -1;
                }

            }
            else if (direction == new Vector2(-1, 0)) // Simular deal for left
            {
                //Console.WriteLine($"Origional direction was left");
                // First we change the values on the X axis
                if (position_relative_to_origin.Y == 0)
                {
                    //Console.WriteLine($"It was on the X axis");
                    position_relative_to_origin.Y = position_relative_to_origin.X;
                    position_relative_to_origin.X = 0;
                }
                // Then we change the values NOT on the X Axis
                else
                {
                    //Console.WriteLine($"it was below the X axis");
                    // First we need to change the X and the Y
                    int stored_x = (int)position_relative_to_origin.X;
                    position_relative_to_origin.X = position_relative_to_origin.Y;
                    position_relative_to_origin.Y = stored_x;

                    // Then we switch the sign of the X.
                    position_relative_to_origin.X *= -1;
                }
            }
            //Console.WriteLine($"New position: {position_relative_to_origin}");
            // Now that we have the point oreinted upwards, we need to adjust the values based on the center so that they correspond to the 
            // pattern.
            Vector2 position_on_pattern = position_relative_to_origin + pattern_center;
            //Console.WriteLine($"Position on pattern: {position_on_pattern}");

            // The first check we do is to return false for any vector outside the scope of the array
            if ((position_on_pattern.X <= 0 || position_on_pattern.X > width) || (position_on_pattern.Y <= 0 || position_on_pattern.Y > height))
            {
                //Console.WriteLine($"It is outside the bounds of the array");
                return false;
            }

            //Console.WriteLine($"What the Pattern looks like: {pattern}");
            //Console.WriteLine($"What is this space on the pattern: {pattern[(int)position_on_pattern.Y - 1, (int)position_on_pattern.X - 1]}");
            //Console.WriteLine($"Is it on the pattern? {pattern[(int)position_on_pattern.Y - 1, (int)position_on_pattern.X - 1] == 1}");
            // Finally, we check it against the pattern, and return the result.
            //Console.ReadLine();
            return pattern[(int)position_on_pattern.Y - 1, (int)position_on_pattern.X - 1] == 1;
        }
    }

    internal class RangePatterns
    {
        public static readonly RangePattern sword_swing_small = new(new int[5, 3]
        {
            { 0, 1, 0 },
            { 1, 1, 1 },
            { 0, 0, 0 },
            { 0, 0, 0 },
            { 0, 0, 0 }
        });
        public static readonly RangePattern sword_swing_medium = new(new int[5, 5] 
        {
            { 0, 1, 1, 1, 0 },
            { 1, 1, 1, 1, 1 },
            { 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0 },
            { 0, 0, 0, 0, 0 }
        });
        public static readonly RangePattern sword_swing_large = new(new int[7, 7]
        {
            {0,0,1,1,1,0,0},
            {0,1,1,1,1,1,0},
            {1,1,1,1,1,1,1},
            {1,1,0,0,0,1,1},
            {0,0,0,0,0,0,0},
            {0,0,0,0,0,0,0},
            {0,0,0,0,0,0,0}
        });
        public static readonly RangePattern linear_strike = new(new int[21, 1]
        {
            { 1 },
            { 1 },
            { 1 },
            { 1 },
            { 1 },
            { 1 },
            { 1 },
            { 1 },
            { 1 },
            { 1 },
            { 0 },
            { 0 },
            { 0 },
            { 0 },
            { 0 },
            { 0 },
            { 0 },
            { 0 },
            { 0 },
            { 0 },
            { 0 },
        });
        public static readonly RangePattern hammer_spread_small = new(new int[5, 3]
        {
            {1,1,1},
            {1,1,1},
            {1,0,1},
            {0,0,0},
            {0,0,0},
        });
        public static readonly RangePattern hammer_spread_medidum = new(new int[7, 5]
        {
            {1,1,1,1,1},
            {1,1,1,1,1},
            {1,1,1,1,1},
            {1,1,0,1,1},
            {1,1,1,1,1},
            {0,0,0,0,0},
            {0,0,0,0,0}
        });
        public static readonly RangePattern hammer_spread_large = new(new int[9, 7]
        {
            {1,1,1,1,1,1,1},
            {1,1,1,1,1,1,1},
            {1,1,1,1,1,1,1},
            {1,1,1,1,1,1,1},
            {1,1,1,0,1,1,1},
            {1,1,1,1,1,1,1},
            {1,1,1,1,1,1,1},
            {0,0,0,0,0,0,0},
            {0,0,0,0,0,0,0},
        });

    }

    /// <summary>
    /// Will be used specifically for the range / get things in range function.
    /// Contains code and intructions to manage directions / restrictions on the area affected by an attack
    /// and or search.
    /// </summary>
    /// <param name="set_range">The defininate range (if applicable), put -1 if not ot be used</param>
    /// <param name="range_mult">The range multiplier (if applicable)</param>
    internal struct RangeInstructions(float set_range, float range_mult, RangePattern range_pattern, bool use_pattern = true)
    {
        /// <summary>
        /// The range of the cast, if this has a value of 0 or greator than it is used explicitly,
        /// otherwise a range multiplier is used, which is better in the long run because it
        /// multiplies by the players set range, which can increase.
        /// </summary>
        public float set_range = range_mult == 0 ? set_range : -1;

        public float range_multiplier = range_mult;

        // Sets the range pattern, it can be null, which means there are no pattern restrictions
        public RangePattern range_pattern = range_pattern;

        // Tells code when to use the pattern, might not want to some times.
        public bool use_pattern = use_pattern;
    }

    /// <summary>
    /// A container of data to be used during damage and range calculations
    /// </summary>
    /// <param name="dmg_mod">The damage modifier, will be multiplied by the strength of the user</param>
    /// <param name="rng_instr">The range instructions of the weapon</param>
    /// <param name="name">The name of the weapon</param>
    internal struct Weapon(float dmg_mod, RangeInstructions rng_instr, string name, string description, float strength_requirement = 0) : IItem
    {
        // The damager modifier is used to determine damage as a function of strength
        public float damage_modifier = dmg_mod;

        // The instructions for managing the range / space retreiving function
        public RangeInstructions range_instructions = rng_instr;

        // The strength level required to use the weapon.
        public float strength_requirement = strength_requirement;

        // The name of the weapon
        public string Name { get; } = name;

        public string Description { get; } = description;
        /// <returns>A string containing the neccesary information about the weapon</returns>
        public string GetInfo()
        {
            string output = $"{Name}:    ";
            output += range_instructions.set_range == -1 ? $"Range Multiplier: {range_instructions.range_multiplier}" : $"Range: {range_instructions.set_range}";
            output += $". Damage Multiplier: {damage_modifier}. ";
            output += strength_requirement != 0 ? $"Strength Requirement: {strength_requirement}" : " ";
            output += Description;

            return output;
        }
    }

    /// <summary>
    /// A collection of weapons to be used in the game
    /// They do not need a clone function, as they are just used as data containers for use in other functions
    /// </summary>
    internal class Weapons
    {
        // basic weapons
        public static readonly Weapon fist = new(1, new(-1, 1, RangePatterns.linear_strike), "fist", "A basic linear attack with a variable range");
        public static readonly Weapon short_sword = new(1, new(-1, 1, RangePatterns.sword_swing_small), "short sword", "A basic sword that has the possibility of an arc swing"); // Anouther basic attack, basically the same thing but this one has the possibility of having an arc swing
        public static readonly Weapon long_sword = new(1, new(-1, 1, RangePatterns.sword_swing_medium), "long sword", "A basic sword with a long blade, when weilded well, it can swing far", 9); // Essentially the same as the short sword, but has a larger possible swing.
        public static readonly Weapon partisan = new(1, new(-1, 1, RangePatterns.sword_swing_large), "partisan", "A sword tip on a staff, when weilded well, its range is massive", 17);

        // slightly enhancing weapons
        public static readonly Weapon hammer = new(.75f, new(1.7f, 0, RangePatterns.hammer_spread_small), "hammer", "A basic hammer with limited spread", 13); // A heavy tool that will be used by giants and other large creatures.
        public static readonly Weapon orc_cleaver = new(.8f, new(-1, 1.42f, RangePatterns.sword_swing_medium), "orc cleaver", "A large Orc made cleaver, its a bit unrefined.", 9); // A curved sword used by orcs, has a non - zero damage multiplier and a slight range multiplier, a rare treasure first level
        public static readonly Weapon pike = new(1f, new(-1, 2f, RangePatterns.linear_strike), "pike", "A standard issue pike that can do a mid-length forward strike");

        // enhancing weapons
        public static readonly Weapon guards_sworn_sword = new(2f, new(-1, 2f, RangePatterns.sword_swing_medium), "guards sworn sword", "A longsword weilded by a crypt guard all its life, it is lightweight but sturdy", 9); // An amazing find if you can beat the enemy, third level most likely.
        public static readonly Weapon serpintine_trident = new(1.5f, new(-1, 2f, RangePatterns.linear_strike), "serpintine trident", "A honored weapon among the serptintine, its impressive length will be helpful for sure.", 9); // Same level as the guards sworn sword with less damage, more range.


        // Just absolutly broken
        public static readonly Weapon p_sword = new(100, new(10, 0, RangePatterns.sword_swing_large), "the P sword", "You shouldn't have this");
    }

    /// <summary>
    /// A class for storing and managing items that will be accessed later
    /// </summary>
    internal class StorageManagement
    {
        /// <summary>
        /// The main list of weapons the player has access too
        /// </summary>
        public static List<Weapon> weapons_storage = [Weapons.fist];
        public static int weapon_index = 0;
    }

    /// <summary>
    /// Some constants and tools that I will use throughout the program.
    /// Not all will be marked with const, by the nature of them, but they will never change.
    /// </summary>
    internal class Constants
    {
        // The range instructions that will be used for all searches that need the standard circle cast
        static public readonly RangeInstructions standard_circle_range = new(-1, 1, RangePatterns.sword_swing_small, false);

        // An list of vector 2's with the direction to the left (in a circle) to the left of that direction in the array.
        // starts at the top. (negative y means up)
        static public readonly List<Vector2> direction_cycle = [new(0, -1), new(-1, 0), new(0, 1), new(1, 0)];
    }
}
