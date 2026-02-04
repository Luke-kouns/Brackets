using GameSystems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GameSystems
{
    // The text and resources for all of the screens in the game
    internal static class ScreenDisplays
    {
        public static readonly string main_menu_display =
            "                                               Brackets                                                     \n\n\n" +
            "                                         press any key to play                                              ";
        public static readonly string death_screen =
            "                                               You Died                                                     \n\n\n" +
            "                                press any key to return to the main menu                                    ";
    }

    internal class Menus
    {
        public static void CommandsLoop()
        {
            while (true)
            {
                Console.SetCursorPosition(0, Console.CursorTop - 1);
                Console.Write("                                                                                                                                                            ");
                Console.SetCursorPosition(0, 0);
                LevelManager.current_level.RedisplayLevel();

                string input = Console.ReadLine();

                switch(input)
                {
                    case ("move_to"):
                        Console.Write("move to where? ");
                        int x = int.Parse(Console.ReadLine());
                        int y = int.Parse(Console.ReadLine());

                        // Changes the players position
                        LevelManager.player.Current_Space.entity = null;

                        LevelManager.player.Current_Space = LevelManager.current_level.level[y, x];
                        LevelManager.current_level.level[y, x].entity = LevelManager.player;

                        Console.SetCursorPosition(0, Console.CursorTop - 1);
                        Console.Write("                                                                                                                                                            ");
                        Console.SetCursorPosition(0, Console.CursorTop - 1);
                        Console.Write("                                                                                                                                                            ");
                        break;
                    case ("move_to_entity"):
                        {
                            Console.Write("Move to which entity?");
                            string name = Console.ReadLine();

                            Vector2 position = new(0,0);

                            // Finds the position of the entity
                            foreach (GameSpace g in LevelManager.current_level.level)
                            {
                                if (g.entity != null)
                                {
                                    if (g.entity.Name == name)
                                    {
                                        position = g.position;
                                        break;
                                    }
                                }
                            }

                            // Changes the players position
                            LevelManager.player.Current_Space.entity = null;

                            LevelManager.player.Current_Space = LevelManager.current_level.level[(int)(position.Y + 1), (int)position.X];
                            LevelManager.current_level.level[(int)(position.Y + 1), (int)position.X].entity = LevelManager.player;

                            Console.SetCursorPosition(0, Console.CursorTop - 1);
                            Console.Write("                                                                                                                                                            ");
                            Console.SetCursorPosition(0, Console.CursorTop - 1);
                            Console.Write("                                                                                                                                                            ");
                            break;
                        }
                    case ("level_up"):
                        Console.Write("go to what level? ");
                        int level = int.Parse(Console.ReadLine());

                        Console.SetCursorPosition(0, Console.CursorTop - 1);
                        Console.Write("                                                                                                                                                            ");
                        Console.SetCursorPosition(0, Console.CursorTop - 1);
                        Console.Write("                                                                                                                                                            ");

                        LevelManager.player.LevelUp(LevelUpResources.Index + 1 >= level ? 0 : level - 1 - LevelUpResources.Index);
                        break;
                    case ("give_gold"):
                        Console.Write("how much? ");
                        int gold = int.Parse(Console.ReadLine());

                        LevelManager.player.gold += gold;
                        Console.SetCursorPosition(0, Console.CursorTop - 1);
                        Console.Write("                                                                                                                                                            ");

                        break;
                    case ("exit"):
                        goto exit;
                }
            }

            exit:;
        }

        public static void MainMenu()
        {
            Console.Clear();
            Console.Write(ScreenDisplays.main_menu_display);
            Console.ReadKey();
            foreach (Level l in LevelManager.levels)
            {
                l.GenerateRandomLevel();
            }
            LevelManager.ChangeLevel(0);
            LevelManager.current_level.fadeLevelIn(true);
        }

        public static void DeathScreen()
        {
            UIManagement.FadeOut(5);
            Console.SetCursorPosition(0, 0);
            Console.Write(ScreenDisplays.death_screen, 1);
            Console.ReadKey();
            MainMenu();
        }

        /// <summary>
        /// The shop screen pulls up, displays the shop items, and then loops until the player exits 
        /// </summary>
        public static void ShopScreen()
        {
            // For the pointless reason of re-display being "slow", i track to see if this is the initial run through
            bool first_time = true;

            // Happens once during the beginning, these annotations will stay for the whole shop process.
            UIManagement.FadeOut();
            UIManagement.GradualWrite("\"You've got " + LevelManager.player.gold + " gold. Make a purchase, won't you?\"", 0);
            UIManagement.GradualWrite("Enter number to purchase item, press Z to exit", 2);

            // Repeats until exit
            while (true) 
            {
                // First we display the shop items:
                UIManagement.LoadShopItems(LevelManager.current_level.shop_items, first_time? 25 : 5);
                Console.SetCursorPosition(0, Console.CursorTop);

                // Gets a random number
                int number;
                while (true)
                {
                    string input = Console.ReadKey().KeyChar.ToString();

                    if (input == "z") { goto exit; }

                    try
                    {
                        number = int.Parse(input);
                        break;
                    }
                    catch
                    {
                        continue;
                    }
                }

                // Once we got the number, we can try to buy that item.
                IShopItem item = LevelManager.current_level.shop_items[number];

                if (LevelManager.player.gold >= item.Cost)
                {
                    LevelManager.player.gold -= item.Cost;
                    LevelManager.current_level.shop_items.RemoveAt(number);
                    item.ItemEffect();

                    UIManagement.GradualWrite("You purchased a " + item.Name, Console.CursorTop);
                    Thread.Sleep(500);
                }
                else
                {
                    UIManagement.GradualWrite("You do not have enough gold", Console.CursorTop);
                    Thread.Sleep(500);
                }

                // At the end we update the gold amount
                UIManagement.GradualWrite("\"You've got " + LevelManager.player.gold + " gold. Make a purchase, won't you?\"", 0, 2);
                first_time = false;
            }

        exit:
            LevelManager.current_level.fadeLevelIn();

        }

        public static void StatsScreen()
        {
            // Fades out and displays all the player's stats.
            UIManagement.FadeOut();
            UIManagement.GradualWrite("Here are all your current stats, when your done looking, press \"z\" to exit.", 0, 2);

            Player p = LevelManager.player;

            UIManagement.GradualWrite($"Health: {p.Current_health}/{p.Max_health}\n\nStrength: {p.Strength}\n\nSpeed: {p.Speed}\n\nBase Range: {p.Base_Range}\n\nSight Distance: {p.fog_of_war_revealing_range}\n\nEXP Multiplier: {p.EXP_multiplier}\n\nGold Increase: {p.base_gold_increase}\n\nWeapon Drop Chance Increase: {p.weapon_drop_chance_increase}", 3, 1);

            char key;
            do
            {
                key = Console.ReadKey().KeyChar;
            } while (key != 'z');

            LevelManager.current_level.fadeLevelIn();
        }
    }

    internal class UIManagement
    {
        public static void GradualWrite(string output, int y, int delay = 10)
        {
            int x = 0;

            for (int i = 0; i < output.Length; i++, x++)
            {
                Console.SetCursorPosition(x, y);

                if (output[i] == '\n')
                {
                    y++;
                    x = -1;
                    continue;
                }
                Console.Write(output[i]);

                Thread.Sleep(delay);
            }
        }
           
        public static void FadeOut(int delay = 15)
        {
            int screenHeight = LevelManager.current_level.height + 1;

            for (int i = 0; i < screenHeight; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write("                                                                                                                                                            ");
                Thread.Sleep(delay);
            }
        }

        /// <summary>
        /// Loads a menu of items to choose from, can be used for shops or weapon selection etc.
        /// </summary>
        /// <param name="itemList">The list of items to choose from</param>
        public static void LoadWeaponMenu(List<Weapon> item_list)
        {
            // First we clear the screen 
            FadeOut();

            // Then we write the title
            GradualWrite("Weapon Selection: Type number to choose", 0);

            Thread.Sleep(500);

            int screenHeight = LevelManager.current_level.height - 6;

            bool writeItem;
            for (int i = 0; i < screenHeight; i++)
            {
                writeItem = false;
                if (i >= 0 && i < item_list.Count) { writeItem = true; }

                // Prints the weapon info when appropreate (not outside the bounds of the array)
                if (writeItem) 
                { 
                    Console.SetCursorPosition(0, (i*2)+6); 
                    Console.Write(i + ": " + item_list[i].GetInfo()); 
                }

                // adds delay for dramatic effect
                Thread.Sleep(10);              
            }

            ChangeWeaponUsingMenu();
        }

        public static void ChangeWeaponUsingMenu()
        {
            int max = StorageManagement.weapons_storage.Count - 1;

            while (true)
            {
                int input = Utility.Util.ReadConsoleKeyInt();

                if (input > max || input < 0)
                {
                    continue;
                }
                else
                {
                    StorageManagement.weapon_index = input;
                    LevelManager.player.Weapon = StorageManagement.weapons_storage[input];

                    LevelManager.current_level.fadeLevelIn();
                    LevelManager.BottomTextDisplay("Changed weapon to " + LevelManager.player.Weapon.Name);
                    return;
                }
            }
          
        }

        // Shop display
        public static void LoadShopItems(List<IShopItem> shop_items, int delay = 25)
        { 

            int screenHeight = LevelManager.current_level.height - 6;

            bool writeItem;
            for (int i = 0; i < screenHeight; i++)
            {
                writeItem = false;
                if ((i%2 == 0) && (i/2 >= 0 && i/2 < shop_items.Count)) { writeItem = true; }

                // Clears the line
                Console.Write("                                                                                                                                                            ");

                // Prints the weapon info when appropreate (not outside the bounds of the array)
                if (writeItem)
                {
                    Console.SetCursorPosition(0, i + 6);
                    Console.Write(i / 2 + ": " + shop_items[i / 2].GetInfo());
                }

                // adds delay for dramatic effect
                Thread.Sleep(delay);
            }
        }

    }
}
