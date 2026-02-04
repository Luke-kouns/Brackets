using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility;
using System.Runtime.CompilerServices;
using System.Reflection;
using Microsoft.VisualBasic.FileIO;
using System.ComponentModel;
using static System.Net.Mime.MediaTypeNames;
using System.Runtime.InteropServices.Marshalling;

namespace GameSystems
{
    /// <summary>
    /// The level that is being played (Contains a grid of game spaces)
    /// </summary>
    internal class Level
    {
        public Player player;

        // Because of that werid thing that happens, I need to keep track of the players start position.
        public Vector2 player_start_pos;

        public int height, width;

        // Values for generating a random level
        IEntity[] level_entities;
        List<Chest> chest_list;

        Vector2 small_room_range;
        Vector2 medium_room_range;
        Vector2 large_room_range;
        Rect level_rect;

        /// <summary>
        /// The actual array filled with game spacesS
        /// </summary>
        public GameSpace[,] level;

        // A list of all the action entities in the level, will be used to activate all the entities actions
        // Set to empty at the beginning because there is no guarentee an enemy will be here.
        public List<IActionEntity> action_entities = [];

        // A list of all the entites that were disabled, they will all be deleted at the end of the action entities turn
        public List<IEntity> disabled_entites = [];

        // For the shop, we need a list to store the items that stays consistant every level.
        public List<IShopItem> shop_items = [];
        // We also need the table to choose those items from
        private List<IShopItem> shop_item_table = [];

        public Level(Player player, Vector2 player_start_position, int height, int width, List<IEntity> level_entities)
        {
            this.height = height;
            this.width = width;

            // Sets the size of the level and generates it
            level = new GameSpace[height, width];
            CreateLevel(height, width, level_entities);

            // Sets the player and its initial position, this is specified so no random entities are spawned there
            this.player = player;
            player.Current_Space = level[(int)player_start_position.Y, (int)player_start_position.X];

            // Sets the game space at the characters starting position to have the player as it's entity
            level[(int)player_start_position.Y, (int)player_start_position.X].entity = player;
        }

        /// The constructor for making more complicated maps
        public Level(Player player, Vector2 player_start_position, int height, int width, int[,] level_layout, List<IEntity> level_entities)
        {
            this.height = height;
            this.width = width;

            // Sets the size of the level and generates it
            level = new GameSpace[height, width];
            CreateLevel(height, width, level_layout, level_entities);

            // Sets the player and its initial position, this is specified so no random entities are spawned there
            this.player = player;
            player.Current_Space = level[(int)player_start_position.Y, (int)player_start_position.X];

            // Sets the game space at the characters starting position to have the player as it's entity
            level[(int)player_start_position.Y, (int)player_start_position.X].entity = player;
        }

        /// <summary>
        /// The constructor used to generate randomly generated levels
        /// </summary>
        /// <param name="player">The player entity</param>
        /// <param name="height">The height of the level</param>
        /// <param name="width">The width of the level</param>
        /// <param name="entity_array">The list of entities to populate the level with</param>
        /// <param name="small_room_range">The range of entities for a small room</param>
        /// <param name="medium_room_range">The range of entities for a medium room</param>
        /// <param name="large_room_range">The Range of entities for a large room</param>
        /// <param name="shop_item_table">The table of possible shop items for this level.</param>
        public Level(Player player, int height, int width, IEntity[] entity_array, List<Chest> chest_list, Vector2 small_room_range, Vector2 medium_room_range, Vector2 large_room_range, List<IShopItem> shop_item_table)
        {
            Console.WriteLine($"Starting random generation with level size {width} x {height}");
            this.height = height;
            this.width = width;

            level_entities = entity_array;
            this.chest_list = chest_list;

            this.small_room_range = small_room_range;
            this.medium_room_range = medium_room_range;
            this.large_room_range = large_room_range;
            this.shop_item_table = shop_item_table;

            // sets the size of the level
            level = new GameSpace[height, width];

            this.player = player;

            // Generates a rectangle for the level
            level_rect = new(new Vector2(0, 0), width, height);

            Console.WriteLine($"Created level rectangle with final size of {level_rect.width} x {level_rect.height}");

            // Generates a random level
            //GenerateRandomLevel();
        }

        /// <summary>
        /// Used for revealing squares from the fog of war, gets all squares in a range and sets their visability to true
        /// </summary>
        /// <param name="range">The "Radius" of the area to reveal</param>
        /// <param name="entity">The entity for the revealing to originate from, must be at least an IActionEntity</param>
        public static void RevealSquaresInRange(IActionEntity entity, float range)
        {
            // Gets all the game spaces within the given range
            List<GameSpace> spaces = LevelManager.current_level.GetSpacesInRange(entity.Current_Space, range, new(0, 1), Constants.standard_circle_range, true);

            // Loops through all the spaces and makes them visable,
            // Since this just sets the value to true, I dont have to worry about calling this for already visable squares.
            foreach (GameSpace space in spaces)
            {
                space.is_visable = true;
            }
        }

        /// <summary>
        /// Creates a square level of the specified height and width filled with game spaces.
        /// </summary>
        /// <param name="height">The height of the level in GameSpaces</param>
        /// <param name="width">The width of the level in GameSpaces</param>
        /// <param name="level_entities">The list of entities in the level, mainly enemies and interactables.</param>
        public void CreateLevel(int height, int width, List<IEntity> level_entities)
        {
            //Console.WriteLine("Starting generation");
            // Creates the game board, this one will just be a square
            for (int h = 0; h < height; h++)
            {
                //Console.WriteLine("At layer: " + h);
                for (int w = 0; w < width; w++)
                {
                    //Console.WriteLine("At width spot " + w);
                    level[h, w] = new GameSpace(new Vector2(w, h));
                    //Console.WriteLine("Input GameSpace " + level[h, w].GetSpaceString());
                }
            }

            // Populates the level with entities
            foreach (IEntity e in level_entities)
            {
                // gets the entity's temp space position, finds that position on the level, and connects the,
                level[(int)e.Current_Space.position.Y, (int)e.Current_Space.position.X].entity = e;
                e.Current_Space = level[(int)e.Current_Space.position.Y, (int)e.Current_Space.position.X];

                if (e is IActionEntity action_e)
                {
                    action_entities.Add(action_e);
                }
            }
        }

        /// <summary>
        /// Fills the creates level with game spaces, unlike the first one, this one comes with a 1 / 0 grid that allows for more complex levels
        /// </summary>
        /// <param name="height">The height of the total grid</param>
        /// <param name="width">The width of the total grid</param>
        /// <param name="level_layout">A 2d array that differentes free and empty spaces (walls)</param>
        public void CreateLevel(int height, int width, int[,] level_layout, List<IEntity> level_entities)
        {
            //Console.WriteLine("Starting generation");
            // Sets up the level
            for (int h = 0; h < height; h++)
            {
                //Console.WriteLine("At layer: " + h);
                for (int w = 0; w < width; w++)
                {
                    //Console.WriteLine("At width spot " + w);
                    level[h, w] = new GameSpace(new Vector2(w, h));
                    //Console.WriteLine("Input GameSpace " + level[h, w].GetSpaceString());

                    // Checks to see if this space should be empty space and fills its entity accourdingly
                    level[h, w].entity = (level_layout[h, w] == 1 ? null : new EmptySpace(level[h, w]));
                }
            }

            // Populates the level with entities
            foreach (IEntity e in level_entities)
            {
                // gets the entitie's temp space position, finds that position on the level, and connects the,
                level[(int)e.Current_Space.position.Y, (int)e.Current_Space.position.X].entity = e;
                e.Current_Space = level[(int)e.Current_Space.position.Y, (int)e.Current_Space.position.X];

                if (e is IActionEntity action_e)
                {
                    action_entities.Add(action_e);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="level_rectangle"></param>
        /// <param name="level_entities"></param>
        public void GenerateRandomLevel()
        {
            Console.WriteLine($"Setting every space to a wall");
            // Sets up the level, Makes every space within the level a wall
            for (int h = 0; h < level_rect.height; h++)
            {
                Console.WriteLine($"Height: {h}");

                for (int w = 0; w < level_rect.width; w++)
                {
                    Console.WriteLine($"Width: {w}");

                    // Creates a new gamespace in the position and gives the gamespace the position it was placed in
                    level[h, w] = new(new Vector2(w, h));

                    // Sets the spaces entity to a wall 
                    level[h, w].entity = new EmptySpace(level[h, w]);
                    Console.WriteLine($"Space {w}, {h} turned into an empty space");
                }
            }

                                                                                // Generates the rooms
            // Allows for random numbers
            Random rand = new();

            // A list of rooms placed in the level
            List<Room> placed_rooms = [];

            // A bool for checking to make sure its valid
            bool IsRoomPlacementIsValid(Rect room_rect)
            {
                // Checks if the room is in the level (This should never be the case, but redundancy is nice
                if (!room_rect.IsEnclosed(level_rect))
                {
                    Console.WriteLine("hey, this room was outside the rectangle when it shouldnt have been, you might want to check that\n");
                    return false;
                }

                Console.WriteLine($"Checks to see if the rectangle intersects with any existing rectangles, number of existing rectangkes is {placed_rooms.Count}");
                // Checks to see if the rectangle intersects with any existing rectangles
                foreach (Room r in placed_rooms)
                {
                    Console.WriteLine($"Testing with room {r}, r's border's top left is {r.border_rectangle.top_left}, top right is {r.border_rectangle.bottom_right}");
                    if (r.border_rectangle.IsIntersecting(room_rect))
                    {
                        Console.WriteLine($"The rectangles intersect, returning false");
                        return false;
                    }
                }

                Console.WriteLine($"The room is good to go, returning true");
                // If none of these conditions are met, return true, the placement is valid 
                return true;
            }

            // Generates the room inside the level
            void GenerateRoomInLevel(Room room)
            {
                // Places the room by looping through the room as if the top left was at <0, 0>, then editing the space at the looped space + the top left,
                // therefore editing the corresponding space where the room should go.
                for (int h = 0; h < room.room_rectangle.height; h++)
                {
                    Console.WriteLine($"Height of spot on rectangle is {h}");
                    for (int w = 0;  w < room.room_rectangle.width; w++)
                    {
                        Console.WriteLine($"Width of spot on rectangle is {w}");

                        // sets the entity of the space in the level to the entity of the corresponding space on the room
                        level[h + (int)room.room_rectangle.top_left.Y, w + (int)room.room_rectangle.top_left.X].entity = room.spaces[h, w].entity;
                        Console.WriteLine($"Changing spot {w + (int)room.room_rectangle.top_left.X}, {h + (int)room.room_rectangle.top_left.Y} to corresponding entity {room.spaces[h, w].entity}");
                    }
                }
                Console.WriteLine("\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n");
                RedisplayLevel();
                Console.WriteLine($"Populating room");

                // Finally populate the room
                room.PopulateRoom(level, action_entities, chest_list);
            }

            // A function for placing new rooms within the level.
            // number of tries = 0 means it will run forever
            void PlaceRoomInLevel(Room room, IEntity[] room_entities, Vector2 entity_range, int num_of_tries = 20)
            {
                Console.WriteLine($"Starting to place the room {room.name} in the level: Room entities: {room_entities}, Entity Range: {entity_range.X} - {entity_range.Y}, Number of tries: {num_of_tries}");

                // Tries to place the room ten times, if it cannot place the room in ten tries, move on
                // sets i to -1 when running infinatly
                for (int i = (num_of_tries == 0 ? -1 : 0); i < num_of_tries; i++)
                {
                    Console.WriteLine($"Number of times trying to place: {i}");

                    // Generates a new top left
                    // Do this my generating a random number between 0 and the end of the rectangle minus the width/height of the room, plus 1 (0-101 is between 1 and 100).
                    Vector2 new_top_left = new(rand.Next(0, width - room.room_rectangle.width + 1), rand.Next(0, height - room.room_rectangle.width + 1));

                    Console.WriteLine($"Max top left is {width - room.room_rectangle.width}, {height - room.room_rectangle.width}");
                    Console.WriteLine($"Random new top left is {new_top_left.X}, {new_top_left.Y}");

                    // Creates a clone of the rooms rectangle with the new top_left to check if its placement is valid
                    Rect room_rect = room.room_rectangle;
                    room_rect.MoveRect(new_top_left);

                    Console.WriteLine($"Rectangle moved to test for collisions, new top left is {room_rect.top_left}, new bottom right is {room_rect.bottom_right}");

                    Console.WriteLine($"Checking for valid room placement");
                    // Checks if the room's placement is valid
                    if (IsRoomPlacementIsValid(room_rect))
                    {
                        int num_of_entities = rand.Next((int)entity_range.X, (int)entity_range.Y + 1);

                        Console.WriteLine($"Clones the room, with a new top left of {new_top_left} and {num_of_entities} entities");

                        // Makes the actual room (done here so its only repeated once) using the generated top_left and a randomly generated number of entities
                        Room new_room = room.Clone(new_top_left, room_entities, num_of_entities);

                        Console.WriteLine($"generating the room display");

                        // generates the room in the level display
                        GenerateRoomInLevel(new_room);

                        // Adds the new room to the list of placed rooms
                        placed_rooms.Add(new_room);

                        Console.WriteLine($"Room added to the placed rooms list, new count is {placed_rooms.Count}\n\n");

                        return;
                    }

                    if (i == -1)
                    {
                        Console.WriteLine($"This room must be placed, running indefinatly");

                        i--;
                    }
                }
                Console.WriteLine($"Room Placement ran out of tries.\n\n");
            }


            //                                                         NOW WE ACTUALLY PLACE THE ROOMS


            Console.WriteLine($"Placing the two neccesary rooms");
            // Places the two neccesary rooms first
            PlaceRoomInLevel(Rooms.utility_room, [new Teleporter()], new Vector2(1, 1), 0); // Teleporter room
            PlaceRoomInLevel(Rooms.utility_room, [player], new Vector2(1, 1), 0); // Player Spawn Room

            // There is a random chance of a shop spawning, 60%
            // First we generate a random number 0 - 9

            // Actually I made the change 100 percent right now, because I think it is neccesary.
            int shop_randomizer_number = rand.Next(10);

            if (shop_randomizer_number < 10)
            {
                // If there is to be a shop this level, then we create a shopkeeper entity with the levels chosen shop table
                ShopKeeper shop_keeper = new(shop_item_table);
                
                // then we pick ten of his shop items to be in the shop randomly.
                for (int i = 0; i < 10; i++)
                {
                    // Creates the item
                    IShopItem item = shop_item_table[rand.Next(100)];

                    Console.WriteLine($"The item chosen is a {item.Name} with a price of {item.Cost}");

                    // Updates the price based on the level
                    /*
                    Console.WriteLine($"Increasing price {LevelManager.levels.IndexOf(this)} times");
                    for (int j = 0; j < LevelManager.levels.IndexOf(this); j++)
                    {
                        item.Cost = (int)(item.Cost * LevelManager.Cost_per_level_multiplier);
                        Console.WriteLine($"New cost: {item.Cost}");
                    }
                    */
                    
                    // This changed, there is a player level based system now.

                    shop_items.Add(item);
                }

                // Then we sort the list to make them in order of cost.
                bool done_sorting = false;
                while (!done_sorting)
                {
                    done_sorting = true;
                    for (int i = 0; i < shop_items.Count - 1; i++)
                    {
                        if (shop_items[i].Cost > shop_items[i + 1].Cost)
                        {
                            done_sorting = false;

                            // Switch them
                            (shop_items[i + 1], shop_items[i]) = (shop_items[i], shop_items[i + 1]);
                        }
                    }
                }

                // finally we place him in the level
                PlaceRoomInLevel(Rooms.utility_room, [shop_keeper], new Vector2(1, 1), 0);
            }

            // Records the starting position of the player
            player_start_pos = player.Current_Space.position;

            Console.WriteLine($"Placing large rooms");

            // adds a number of large rooms within the range 2 - 3
            // Each room has 20 tries, which should likly happen as no rooms have been placed yet.
            for (int i = 0; i < rand.Next(2, 4); i++)
            {
                Console.WriteLine($"Room {i + 1}");

                PlaceRoomInLevel(Rooms.large_rooms[rand.Next(0, Rooms.large_rooms.Length)], level_entities, large_room_range);
            }

            Console.WriteLine($"Placing medium rooms");

            // adds a number of medium rooms within the range 3 - 5
            for (int i = 0; i < rand.Next(3, 6); i++)
            {
                Console.WriteLine($"Room {i + 1}");

                PlaceRoomInLevel(Rooms.medium_rooms[rand.Next(0, Rooms.medium_rooms.Length)], level_entities, medium_room_range);
            }

            Console.WriteLine($"Placing small Rooms");

            // adds a number of small rooms within the range 6 - 11
            // These rooms get 40 tries because i know they will fit, but they need more chances too
            for (int i = 0; i < rand.Next(6, 11); i++)
            {
                Console.WriteLine($"Room {i + 1}");

                PlaceRoomInLevel(Rooms.small_rooms[rand.Next(0, Rooms.small_rooms.Length)], level_entities, small_room_range, 40);
            }
            
           


            //                                                          Connecting the rooms. 

            // Loops through every single room and tries twice (MIGHT CHANGE) to connect them to anouther room
            // At the end of the last round, I will check to make sure all of the rooms are connected, if not, then it'll loop one more time

            bool final_connections = false; // The bool that stops room assignments, used when making the final connection at the end

            // A list of the rooms previously tried for final connections, we need to mamke sure they are not tried again.
            List<Room> prev_tried_rooms = [];

            Room r = placed_rooms[0]; // The room that will serve as the starting point for connections, its blank right now, but it will be assigned at the beginning of every iteration

           for (int i = 0; i < placed_rooms.Count; i++)
           {
                if (!final_connections) { r = placed_rooms[i]; } // Assigns the room that will be the starting point, but ONLY if NOT doing final connections

                Console.WriteLine($"Starting connections with room {r.name} at {r.room_rectangle.top_left}, top left: {r.room_rectangle.top_left}, bottom right: {r.room_rectangle.bottom_right}");
                // The first step is to find the nearest room with a wall segment that crosses with a wall segment of the current room 

                // Variables for keeping track of room centers (needed distance and direction calculations)
                // I need to define these here because I will assign to them in the foreach function but use them after.
                Vector2 room_center = r.room_rectangle.top_left + new Vector2(r.room_rectangle.width / 2, r.room_rectangle.height / 2);

                // Same deal as up but with distances
                List<Room> room_intermediary = [];
                List<double> room_distances = [];

                // The final array of all rooms sorted by their distance from the perspective room.
                List<Room> rooms_sorted_by_distance = [];

                // Finds the nearest room 

                // First find the distance between this room and all of the other rooms and add them to an array
                foreach (Room not_r in placed_rooms)
                {
                    Console.WriteLine($"Testing room {not_r.name} at {not_r.room_rectangle.top_left}, top left: {not_r.room_rectangle.top_left}, bottom right: {not_r.room_rectangle.bottom_right}");
                    if (r != not_r) // Makes sure we are not calculating with the base room 
                    {
                        //Console.WriteLine($"{not_r.name} is not {r.name}");

                        // Calculates the centers of the test room
                        Vector2 test_room_center = not_r.room_rectangle.top_left + new Vector2(r.room_rectangle.width / 2, r.room_rectangle.height / 2);

                        //Console.WriteLine($"{r.name}'s center is {room_center}, {not_r.name}'s center is {test_room_center}");

                        // --------------------------------------------------------------------------------------------------------------------------

                        // Before continuing to the distance sorting, we need to eleminate all possibilities of including rooms that cannot be connected
                        // because they share not common wall space


                        // An explaination of the leftupmost and rightbottommost, they represent both the left and up most (or right and down most) values that are shares between two rooms
                        // Mathematically speaking, left and up / right and down have the same function and do the same thing, they are just calculated different ways,
                        // By combining them into one, we can simplfy some code by reducing the number of paths
                        //
                        //           rightmost
                        // [____________]
                        //      ____________
                        //     [            ]
                        //   leftmost
                        int leftupmost;
                        int rightdownmost;

                        // Fist, figure out if the rooms are further horizontally or vertically
                        
                        if (Math.Abs(room_center.Y - test_room_center.Y) > Math.Abs(room_center.X - test_room_center.X)) // if rise is greater than run
                        {
                            // Find the leftmost and rightmost of the rooms shared border
                            leftupmost = r.room_rectangle.top_left.X > not_r.room_rectangle.top_left.X ? (int)r.room_rectangle.top_left.X : (int)not_r.room_rectangle.top_left.X;
                            rightdownmost = r.room_rectangle.bottom_right.X < not_r.room_rectangle.bottom_right.X ? (int)r.room_rectangle.bottom_right.X : (int)not_r.room_rectangle.bottom_right.X;
                        }
                        else
                        {
                            // Find the upmost and downmost of the rooms shared border
                            leftupmost = r.room_rectangle.top_left.Y > not_r.room_rectangle.top_left.Y ? (int)r.room_rectangle.top_left.Y : (int)not_r.room_rectangle.top_left.Y;
                            rightdownmost = r.room_rectangle.bottom_right.Y < not_r.room_rectangle.bottom_right.Y ? (int)r.room_rectangle.bottom_right.Y : (int)not_r.room_rectangle.bottom_right.Y;
                        }

                        // If the calculated left most or up most value is ever larger than the right most or down most value, then there is no shared border, move on.
                        // This makes it so any room added to the final sorted closest room list will work for trying to make a hallway.
                        Console.WriteLine($"{r.name} and {not_r.name}'s leftupmost is {leftupmost} and rightdownmost is {rightdownmost}");
                        if (leftupmost > rightdownmost) { Console.WriteLine("not valid");  continue; }
                        Console.WriteLine("Valid");

                        // ---------------------------------------------------------------------------------------------------------------------------

                        // Calculates the distance between them 
                        double distance = Math.Sqrt(Math.Pow(room_center.X - test_room_center.X, 2) + Math.Pow(room_center.Y - test_room_center.Y, 2));

                        //Console.WriteLine($"The distance between them is {distance}");

                        // Adds both the distance and the corresponding room to their responctive arrays
                        room_intermediary.Add(not_r);
                        room_distances.Add(distance);

                        //Console.WriteLine($"Current room_intermediary, room_distances, and room centers, count: {room_intermediary.Count}\n");
                        //foreach(Room room in room_intermediary) { Console.WriteLine(room.name); }
                        //foreach(double dist in room_distances) { Console.WriteLine(dist); }

                        //foreach (Vector2 center in room_centers) { Console.WriteLine(center); }
                    }
                }

                int initial_intermediary_count = room_intermediary.Count; // store this value to use it (as the actual value will change)

                // Next, loop through both of those arrays and put the rooms in order of shortest distance 
                for (int e = 0; e < initial_intermediary_count; e++)
                {
                    Console.WriteLine($"Sorting by distance");

                    // calculate the smallest distance by setting the smallest distance to the the first distance in the list,
                    // then checking if every other value is smaller until the smallest one is found

                    double smallest_distance = room_distances[0];

                    foreach (double distance in room_distances) // By the end of this loop the smallest distance of the list will be found
                    {
                        //Console.WriteLine($"checking distance of {distance}");
                        if (distance < smallest_distance) { smallest_distance = distance; }
                        //Console.WriteLine($"smallest distance is {smallest_distance}");
                    }

                    // Now that I have the smallest distance and its index, we add the room at that index to the final list
                    // and remove the values at those indexs from the intermediary arrays so that they can be used to find the next smallest

                    //Console.WriteLine($"Adding room {room_intermediary[room_distances.IndexOf(smallest_distance)].name} to the sorted list");

                    rooms_sorted_by_distance.Add(room_intermediary[room_distances.IndexOf(smallest_distance)]);
                    room_intermediary.RemoveAt(room_distances.IndexOf(smallest_distance));
                    room_distances.Remove(smallest_distance);
                }


                // Quick test before bed
                Console.WriteLine($"Room {r.name} at position {r.room_rectangle.top_left}'s list of closest viable neighbors\n");

                foreach (Room test in rooms_sorted_by_distance) { Console.WriteLine($"{test.name} at position {test.room_rectangle.top_left}"); }

                Console.WriteLine($"");

                // We now have a list of the closed rooms in which corridors can be drawn to

                // Step two is to attempt to place a corridor between the closest of these rooms without clipping into anouther room or corridor 

                // A list of rectangles representing corridors so that corridors do not clip
                List<Rect> corridor_colliders = [];

                // Loops through all of the valid rooms and attempts to create a corridor between them.
                foreach (Room connecting_room in rooms_sorted_by_distance)
                {
                    Console.WriteLine($"Room {r.name} at {r.room_rectangle.top_left} is trying to connect to the room {connecting_room.name}");

                    // This function will be used to check for the valididy of a corridor placement 
                    bool IsCorridorPlacementValid(Rect corridor, bool horizontal)
                    {
                        Console.WriteLine($"Checking for placement validaty");

                        /* This didnt work if the rectangle was just one space 
                        // Determine if the corridor is vertical or horizontal
                        // Basically is the y level of the start and end point are the same, then the corridor moves horizontally,
                        // if they are subtracted, then they would be zero, so I can turn that into a boolean.
                        bool horizontal = (corridor.top_left - corridor.bottom_right).Y == 0;
                        */

                        Console.WriteLine($"Is the corridor horizontal? {horizontal}");

                        // Check for collisions with every rooms boundry EXCEPT the room the corridor is connecting to and coming from 
                        // I cant just check rooms in the sorted list because the rooms boundry might be in the corridor placement area even if the room is not.
                        foreach (Room room in placed_rooms)
                        {
                            Console.WriteLine($"Testing with room {room.name}");

                            if (room == connecting_room || room == r) { Console.WriteLine($"Excpetion, {room.name} is either the connecting room or the starting room"); continue; }

                            if (corridor.IsIntersecting(room.border_rectangle)) { Console.WriteLine($"The corridor would collide with room {room.name}"); return false; } // returns false if the corridor ever intersects with the room's border in any way

                            Console.WriteLine($"The corridor would not collide with this room.");
                        }

                        // Then check for intersections with other corridors
                        foreach (Rect c in corridor_colliders)
                        {
                            if (corridor.IsIntersecting(c)) { Console.WriteLine($"The corridor would collide with corridor at pos {c.top_left}"); return false; } // return false if they collide.
                        }

                        // Finally we need to make sure the spots on the room where this corridor connect are not walls / empty space
                        // This one depends on the direction so I use the horizontal boolean

                        Vector2 leftup_check;
                        Vector2 rightdown_check;

                        if (horizontal)
                        {
                            // Calculate the spots to check by taking the left and right spots of the rect and going one left and one right
                            leftup_check = corridor.top_left + new Vector2(-1, 0);
                            rightdown_check = corridor.bottom_right + new Vector2(1, 0);
                        }
                        else
                        {
                            // Calculate the spots to check by taking the up and down spots of the rect and going one up and one down
                            leftup_check = corridor.top_left + new Vector2(0, -1);
                            rightdown_check = corridor.bottom_right + new Vector2(0, 1);
                        }

                        // Checks to see if the left stop has an entity and if it is a wall
                        if (level[(int)leftup_check.Y, (int)leftup_check.X].entity != null)
                        {
                            Console.WriteLine($"The space {leftup_check.X}, {leftup_check.Y} has an entity, which is {level[(int)leftup_check.Y, (int)leftup_check.X].entity.Name}");
                            if (level[(int)leftup_check.Y, (int)leftup_check.X].entity.Name == "wall" || level[(int)leftup_check.Y, (int)leftup_check.X].entity.Name == "teleporter") { return false; }
                        }

                        // Does the same with the right space
                        if (level[(int)rightdown_check.Y, (int)rightdown_check.X].entity != null)
                        {
                            Console.WriteLine($"The space {rightdown_check.X}, {rightdown_check.Y} has an entity, which is {level[(int)rightdown_check.Y, (int)rightdown_check.X].entity.Name}");
                            if (level[(int)rightdown_check.Y, (int)rightdown_check.X].entity.Name == "wall" || level[(int)rightdown_check.Y, (int)rightdown_check.X].entity.Name == "teleporter") { return false; }
                        }

                        Console.WriteLine($"The corridor is good to go.");

                        // If the code made it here, it is safe to return true
                        return true;
                    }

                    // This function places the corridor within the level
                    void PlaceCorridorInLevel(Rect corridor, bool horizontal)
                    {
                        Console.WriteLine($"Placing corridor in the level.");

                        /*
                        // Determine if the corridor is vertical or horizontal
                        // Basically is the y level of the start and end point are the same, then the corridor moves horizontally,
                        // if they are subtracted, then they would be zero, so I can turn that into a boolean.
                        bool horizontal = (corridor.top_left - corridor.bottom_right).Y == 0;
                        */

                        Console.WriteLine(horizontal? "The corridor is horizontal" : "The corridor is Vertical");

                        if (horizontal)
                        {
                            // I is an additive variable, it starts at zero, until the left end of the corridor plus I is greator than the position 
                            // of the right end, turn that position into an empty space.
                            for (int i = 0; corridor.top_left.X + i <= corridor.bottom_right.X; i++)
                            {
                                Console.WriteLine($"Turning space at {(int)corridor.top_left.X}, {(int)corridor.top_left.Y} into a path");
                                level[(int)corridor.top_left.Y, (int)corridor.top_left.X + i].entity = null;
                            }
                        }
                        else
                        {
                            // I is an additive variable, it starts at zero, until the top end of the corridor plus I is greator than the position 
                            // of the bottom end, turn that position into an empty space.
                            for (int i = 0; corridor.top_left.Y + i <= corridor.bottom_right.Y; i++)
                            {
                                Console.WriteLine($"Turning space at {(int)corridor.top_left.X}, {(int)corridor.top_left.Y} into a path");
                                level[(int)corridor.top_left.Y + i, (int)corridor.top_left.X].entity = null;
                            }
                        }
                    }

                    Console.WriteLine($"{connecting_room.name}'s connected rooms");
                    foreach (Room ___r in connecting_room.connected_rooms)
                    {
                        Console.WriteLine(___r.name);
                    }

                    if (connecting_room.connected_rooms.Contains(r)) { Console.WriteLine($"These rooms are already connected"); continue; } // In order to prevent multiple corridors connecting the same room.

                    // In order to keep some sort of randomness included we will pick a spot to have as the base (leftmost or topmost),
                    // find how much you can add to that with it still being a valid spot, and put those values into an array in a random order

                    // To do this, we first need to split off the directions (nothing I can do about it)
                    // I Also needed to repeat a lot of calculations, I considered doing a coordinated array thing, but honestly it was more complicated than just calculating them again

                    //int leftupmost;
                    //int rightdownmost;

                    Vector2 test_room_center = connecting_room.room_rectangle.top_left + new Vector2(r.room_rectangle.width / 2, r.room_rectangle.height / 2);

                    Console.WriteLine($"The center of the connecting rectangle is {test_room_center}");

                    // Time for some new stuff

                    // The list to be filled with the possible numbers
                    List<int> possible_numbers;

                    // Fist, figure out if the rooms are further horizontally or vertically

                    if (Math.Abs(room_center.Y - test_room_center.Y) > Math.Abs(room_center.X - test_room_center.X)) // if rise is greater than run
                    {
                        Console.WriteLine($"Creating a vertical corridor");

                        // Find the leftmost and rightmost of the rooms shared border and sets the starting and ending num to them
                        int leftmost = r.room_rectangle.top_left.X > connecting_room.room_rectangle.top_left.X ? (int)r.room_rectangle.top_left.X : (int)connecting_room.room_rectangle.top_left.X;
                        int rightmost = r.room_rectangle.bottom_right.X < connecting_room.room_rectangle.bottom_right.X ? (int)r.room_rectangle.bottom_right.X : (int)connecting_room.room_rectangle.bottom_right.X;

                        Console.WriteLine($"Leftmost position is {leftmost} and the rightmost is {rightmost}");

                        // Finds the positions of the connecting walls based on which room is higher up
                        int top_wall_pos = r.room_rectangle.top_left.Y < connecting_room.room_rectangle.top_left.Y ? (int)r.room_rectangle.bottom_right.Y : (int)connecting_room.room_rectangle.bottom_right.Y;
                        int bottom_wall_pos = r.room_rectangle.bottom_right.Y > connecting_room.room_rectangle.bottom_right.Y ? (int)r.room_rectangle.top_left.Y : (int)connecting_room.room_rectangle.top_left.Y;

                        Console.WriteLine($"The position of the top wall is {top_wall_pos} and the bottom wall is {bottom_wall_pos}");

                        // Creates a sequential list of possible additives
                        possible_numbers = Util.GenerateSequentialList(rightmost - leftmost);

                        // Now that we have the list of numbers we need to place corridor colliders therre and check to see if they will work
                        while (possible_numbers.Count > 0)
                        {
                            // First we will randomly get a number from the list of possible numbers
                            int new_num = possible_numbers[rand.Next(possible_numbers.Count)]; // no need to +1 because of number of elements vs index :)

                            Console.WriteLine($"List of possible numbers:");
                            foreach (int num in possible_numbers) { Console.WriteLine(num); }
                            Console.WriteLine($"The number chosen was {new_num}");

                            // Then we generate a rectangle based on that value
                            // top_left = new random addition within range added to the left most, top wall pos + 1, width of 1, and height of the difference between the walls - 1 (to adjust for the change in position of the top left)
                            Rect corridor_rect = new(new Vector2(leftmost + new_num, top_wall_pos + 1), 1, bottom_wall_pos - top_wall_pos - 1);

                            Console.WriteLine($"A new rect was made with a top_left of {corridor_rect.top_left} and a bottom right of {corridor_rect.bottom_right}");

                            // Now we need to make sure this rectangle doesnt collide with any other rooms or corridors before adding it to the world
                            if (IsCorridorPlacementValid(corridor_rect, false))
                            {
                                // Time to place the corridor in the level.
                                PlaceCorridorInLevel(corridor_rect, false);

                                // add the new corridors collider to the list of corridor colliders for future use
                                corridor_colliders.Add(corridor_rect);

                                Console.WriteLine($"Adding room {connecting_room.name} to {r.name}'s list of connected rooms");

                                // adds the connected room to this rooms list of connected rooms to avoid double corridors
                                r.connected_rooms.Add(connecting_room);
                                connecting_room.connected_rooms.Add(r);

                                // Break out of the origional foreach room, so that we stop trying to make connections
                                goto CorridorPlaced;
                            }

                            Console.WriteLine($"That corridor cannot be placed, removing the number from the possible additives.");

                            // If the placement is not valid, remove this number from the possible numbers and move on
                            possible_numbers.Remove(new_num);
                        }

                        // Move on to the next room
                    }
                    else
                    {
                        Console.WriteLine($"The corridor is horizontal");

                        // Find the upmost and downmost of the rooms shared border
                        int upmost = r.room_rectangle.top_left.Y > connecting_room.room_rectangle.top_left.Y ? (int)r.room_rectangle.top_left.Y : (int)connecting_room.room_rectangle.top_left.Y;
                        int downmost = r.room_rectangle.bottom_right.Y < connecting_room.room_rectangle.bottom_right.Y ? (int)r.room_rectangle.bottom_right.Y : (int)connecting_room.room_rectangle.bottom_right.Y;

                        Console.WriteLine($"The upmost pos is {upmost} and the downmost pos is {downmost}");

                        // Finds the positions of the connecting walls based on which room is lefter
                        int left_wall_pos = r.room_rectangle.top_left.X < connecting_room.room_rectangle.top_left.X ? (int)r.room_rectangle.bottom_right.X : (int)connecting_room.room_rectangle.bottom_right.X;
                        int right_wall_pos = r.room_rectangle.bottom_right.X > connecting_room.room_rectangle.bottom_right.X ? (int)r.room_rectangle.top_left.X : (int)connecting_room.room_rectangle.top_left.X;

                        Console.WriteLine($"The pos of the left wall is {left_wall_pos} and the right wall is {right_wall_pos}");

                        // Creates a sequential list of possible additives
                        possible_numbers = Util.GenerateSequentialList(downmost - upmost);

                        while (possible_numbers.Count > 0)
                        {
                            // First we will randomly get a number from the list of possible numbers
                            int new_num = possible_numbers[rand.Next(possible_numbers.Count)]; // no need to +1 because of number of elements vs index :)

                            Console.WriteLine($"List of possible numbers:");
                            foreach (int num in possible_numbers) { Console.WriteLine(num); }
                            Console.WriteLine($"The number chosen was {new_num}");

                            // Then we generate a rectangle based on that value
                            // top_left = new random addition within range added to the up most, left wall pos + 1, height of 1, and width of the difference between the walls - 1 (to adjust for the change in position of the top left)
                            Rect corridor_rect = new(new Vector2(left_wall_pos + 1, upmost + new_num), right_wall_pos - left_wall_pos - 1, 1);

                            Console.WriteLine($"The top_left is {upmost} + {new_num}, {left_wall_pos +1} which is {corridor_rect.top_left}");
                            Console.WriteLine($"A new rect was made with a top_left of {corridor_rect.top_left} and a bottom right of {corridor_rect.bottom_right}");

                            // Now we need to make sure this rectangle doesnt collide with any other rooms or corridors before adding it to the world
                            if (IsCorridorPlacementValid(corridor_rect, true))
                            {
                                // Time to place the corridor in the level.
                                PlaceCorridorInLevel(corridor_rect, true);

                                // add the new corridors collider to the list of corridor colliders for future use
                                corridor_colliders.Add(corridor_rect);

                                Console.WriteLine($"Adding room {connecting_room.name} to {r.name}'s list of connected rooms");

                                // adds the connected room to this rooms list of connected rooms to avoid double corridors
                                r.connected_rooms.Add(connecting_room);
                                connecting_room.connected_rooms.Add(r);

                                // Break out of the origional foreach room, so that we stop trying to make connections
                                goto CorridorPlaced;
                            }

                            Console.WriteLine($"That corridor cannot be placed, removing the number from the possible additives.");

                            // If the placement is not valid, remove this number from the possible numbers and move on
                            possible_numbers.Remove(new_num);
                        }

                        // Move on to the next room
                    }
                }

                // At this point in the code, a room has no other room to connect to, and if it did, it would just jump ahead of this

                // We want to eliminate any rooms that have no possible connections, which can happen sadly enough.
                // to do this, we first need to make sure there are no possible new connection (which is why we are here)
                // Then we need to make sure there were no previous connections
                if (r.connected_rooms.Count == 0)
                {
                    // Once we've done that, we can delete the room, except for one thing...
                    // if the room is a utility room, then it CANT be deleted, so... we have to make a new level.
                    if (r.name == "utility_room")
                    {
                        GenerateRandomLevel();
                        return; // Exit the loop.
                    }

                    // But if it isnt a neccesary room, then away it goes.
                    // to do this, we make two for loops that loop through the height and width of the room
                    // Then we turn the space at the top right plus the w or h into an empty space.
                    for (int h = 0; h < r.room_rectangle.height; h++)
                    {
                        for (int w = 0; w < r.room_rectangle.width; w++)
                        {
                            level[(int)r.room_rectangle.top_left.Y + h, (int)r.room_rectangle.top_left.X + w].entity = new EmptySpace(level[h, w]);
                        }
                    }

                    // The we need to remove this room from all lists it might be in.
                    placed_rooms.Remove(r);
                }

                CorridorPlaced: // breaks from the top level foreach loop, can be called from within the while loop
                {
                    Console.WriteLine($"Corridor Placed");
                }
                Console.WriteLine("\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n");
                RedisplayLevel();

                // After the final room goes, we need to make sure that all the roooms are connected, we do this here
                if (i == placed_rooms.Count - 1)
                {
                    Console.WriteLine("making sure all the rooms are connected...");
                    //Console.ReadLine();

                    // OK final step now. 
                    // Sometimes the rooms will not connect, so I need to make sure that all the rooms connect to eachother 
                    // To do this, I first need to isolate the position of an empty space in every room

                    // The list of spaces that will serve as the space to check in each room.
                    List<GameSpace> checking_spaces = [];

                    // Now we check to see if all the rooms are connected, to do this, I will use the GetSpacesInRange() function
                    // to get all spaces within the range of the level size stemming from the starting room.
                    // Since the function will disallow going through walls, it will only get the spaces that are connected in some way
                    // Then I check to make sure all of the checking spaces are in that list.

                    List<Room> AreAllConnected()
                    {
                        // The list of rooms that are not connected to the starting room.
                        List<Room> disconneted_rooms = [];

                        // Gets all the connected spaces in the whole level
                        List<GameSpace> all_connected_spaces = GetSpacesInRange(checking_spaces[0], height > width?  height * 2: width * 2, new(0, 1), Constants.standard_circle_range, true);

                        /*
                        foreach(GameSpace _g in all_connected_spaces)
                        {
                            _g.ChangeBorder("<", ">");
                        }
                        */

                        Console.WriteLine("\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n");
                        RedisplayLevel();

                        // First we loop through all of the spaces we need to check for
                        foreach (GameSpace c in checking_spaces)
                        {
                            // Then we loop through all the spaces that are connected
                            foreach (GameSpace _c in all_connected_spaces)
                            {
                                // If the current checkin space ever equals the connected space, we can stop checking
                                // for this checking space, were good.
                                if (c == _c) { break; }

                                // But if we ever reach the end of the connected spaces and dont have the checking space,
                                // it means that all of the rooms are NOT connected
                                // We then add the rooms that the checking space belongs to the list of disconnected rooms.
                                if (_c == all_connected_spaces.Last()) { disconneted_rooms.Add(placed_rooms[checking_spaces.IndexOf(c)]); }
                            }
                        }

                        // By this point any disconnected room will have been added to the list, so we can return it,
                        return disconneted_rooms;
                    }

                    // Loops through each room and isolate a space to check.
                    foreach (Room _r in placed_rooms)
                    {
                        // Starting with the top left postion, check all of the top row spaces until a non wall space is found.
                        // I know there will be one, because overy row and column of a rooms has at least one non wall space
                        Vector2 pos_to_check = _r.room_rectangle.top_left;

                        // repeats until a valid space is added
                        while (true)
                        {
                            // Checks if the space has an entity, if so, test if its a wall
                            if (level[(int)pos_to_check.Y, (int)pos_to_check.X].entity != null)
                            {
                                // If not a wall, add it to the checking spaces and break from the while loop.
                                if (level[(int)pos_to_check.Y, (int)pos_to_check.X].entity.Name != "wall")
                                {
                                    checking_spaces.Add(level[(int)pos_to_check.Y, (int)pos_to_check.X]);
                                    break;
                                }
                                // Else just move on
                            }
                            else // If it is null, its good to be the checking space
                            {
                                checking_spaces.Add(level[(int)pos_to_check.Y, (int)pos_to_check.X]);
                                break;
                            }

                            // At the end of the while loop, at one to the x, so we check to next one to the right
                            pos_to_check += new Vector2(1, 0);
                        }
                    }

                    Console.WriteLine("Checking Spaces:");
                    foreach(GameSpace g in checking_spaces)
                    {
                        Console.WriteLine(g.position);
                    }
                    //Console.ReadLine();

                    // Checks to see if all of the rooms are connected or not, if they are all connected, we are good to 
                    // move on and finish up the for loop.
                    // But if they are not all connected, then we need to decrease one from i, remove the automatic
                    // assignment of r, and assign the r manually 
                    List<Room> disconnected_rooms = AreAllConnected();

                    // We need to edit the disconnected rooms to make sure there are no repeating rooms (trying to final connect more than once)
                    foreach (Room check_room in prev_tried_rooms)
                    {
                        // Checks to see if the room is still in the list (It might not becasue of multiple seperate disconnects)
                        // Removes it if it does.
                        if (disconnected_rooms.Contains(check_room))
                        {
                            disconnected_rooms.Remove(check_room);
                        }
                    }

                    if (disconnected_rooms.Count > 0)
                    {
                        Console.WriteLine("Disconnected rooms:");
                        foreach (Room __r in disconnected_rooms)
                        {
                            Console.WriteLine(__r.name);
                        }

                        final_connections = true;
                        i--;
                        r = disconnected_rooms[0];

                        // Sets this room as a previously tried room
                        prev_tried_rooms.Add(r);
                    }
                    // There is one more check to make, if there are no rooms in the "disconnected rooms" list, it make be because thise rooms cannot possibly connect to the rest of the level
                    // If this is the case, we need to regenerate the level.
                    else
                    {
                        // At this point we know that there are no rooms in the "disconnected rooms" array
                        List<Room> final_disconnect_check = AreAllConnected();
                        if (final_disconnect_check.Count != 0) // If it is not empty, redo the level
                        {
                            GenerateRandomLevel();
                        }
                    }

                }
                //Console.ReadLine();
           }


            foreach (GameSpace g in level)
            {
                g.is_visable = false;
            }
            for (int i = 0; i < 50; i++) { Console.WriteLine("\n");  }

        }

        // Redoing the display code to hopefully make it flicker less.
        // Stack Overflow gave me a lot of different solutions, but the most prevalent one was not clearing the console
        // but only replacing certain lines.

        /// <returns>an array consisting of all the lines of the output.</returns>
        public string[] LevelDisplay()
        {
            //Console.WriteLine("Starting Display, Height: " + height + " Width: " + width);
            //string display_string = "";

            // The array, consisting of the height of the level + 1 to account for the top text display 
            string[] output_array = new string[height + 1];

            // adds the top text to the array first
            output_array[0] = LevelManager.text_display;

            for (int h = 0; h < height; h++) // Row
            {
                // A string representing the row that is being looped through
                string display_string = "";

                for (int w = 0; w < width; w++) // Column
                {
                    //Console.WriteLine("Adding " + level[h, w].GetSpaceString());

                    // Adds this columns space to the display string
                    display_string += level[h, w].GetSpaceString();
                    //Console.WriteLine("New string: " + display_string);
                }

                // Sets the array's slot at the current height + 1 (because of the text) to the row's display string.
                output_array[h+1] = display_string;
            }

            //Console.WriteLine("Done with Display");
            
            // Returns the output array
            return output_array;
        }

        /// <summary>
        /// Repastes the new level over the old level 
        /// </summary>
        public void RedisplayLevel()
        {
            // The array that holds the string rows for the level
            string[] level_string_array = new string[height + 1];

            level_string_array = LevelDisplay(); // defines the array

            // Loops through the length of the array and repastes the accourding rows
            for (int i = 0; i < level_string_array.Length; i++)
            {
                // Sets the cursor position to the appropriate spot and pastes the accourding row of the string
                Console.SetCursorPosition(0, i);
                Console.Write("                                                                                                                                                            ");
                Console.SetCursorPosition(0, i);
                Console.Write(level_string_array[i]);
                Console.Write("\n");
            }
        }

        /// <summary>
        /// Fades the level in after 
        /// </summary>
        public void fadeLevelIn(bool displayName = false)
        {
            // The array that holds the string rows for the level
            string[] level_string_array = new string[height + 1];

            if (displayName)
            {
                // Displays the level number slowly
                UIManagement.GradualWrite("Level " + (LevelManager.current_level_number + 1), (int)level_string_array.Length / 2);

                Thread.Sleep(500);
            }

            level_string_array = LevelDisplay(); // defines the array

            // Loops through the length of the array and repastes the accourding rows
            for (int i = 0; i < level_string_array.Length; i++)
            {
                // Sets the cursor position to the appropriate spot and pastes the accourding row of the string
                Console.SetCursorPosition(0, i);
                Console.Write("                                                                                                                                                            ");
                Console.SetCursorPosition(0, i);
                Console.Write(level_string_array[i]);
                Console.Write("\n");

                // Delay for dramatic effect
                Thread.Sleep(15);
            }

        }

        /// <summary>
        /// Gets all game spaces within a givin "Radius" of the given starting space
        /// </summary>
        /// <param name="origin_space">That space from which to start the infection, the range draws from this space.</param>
        /// <param name = "base_range">The distance from the starting space that the space can be and still be included</param>
        /// <param name = "initial_direction">The main direction in which to get spaces</param>
        /// <param name = "range_instructions">The instructions for how to manage the range of the search / attack</param>
        /// <param name = "include_origin">Dictates if the starting space is included in the list, automatically set to false</param>
        /// <param name = "penetrate_walls">If the virus can infect and return spaces with walls in them, false by default</param>
        public List<GameSpace> GetSpacesInRange(GameSpace origin_space, float base_range, Vector2 initial_direction, RangeInstructions range_instructions, bool include_origin = false, bool penetrate_walls = false)
        {
            //Console.WriteLine("It at least got called");
            /*
             * Proposed new way to detect space:
             * currently I am running into a problem where ranges only check for 8 directions, 
             * so a range of three and some turns out like: (brackets)
             *       < >[ ]< >
             *    [ ]< >[ ]< >[ ] 
             * < >< >[ ][ ][ ]< >< >
             * [ ][ ][ ]   [ ][ ][ ]
             * < >< >[ ][ ][ ]< >< >
             *    [ ]< >[ ]< >[ ]
             *       < >[ ]< >
             * 
             * I need to include all areas in the range (parenthesis)
             * 
             * To do this I will create a recursive void that will check all adjacent squares, see if they are in range, check if they are already in the 
             * list, and then add them to the list, and start the process again on that square 
             * the squares will start at the origin square then check squares in this order: Left, Right, Down, up.
             * Start with the origin because thats the only space I truly know is always going to be there.
             * 
            */

            //Console.WriteLine($"Starting the infection with space {origin_space.position} and base range value {base_range}");

            // In order to keep track of the directions that are too the right and left of the initial direction
            // we need to store the place of the intial direction in the directions list
            int initial_direction_index = 0;
            for (int i = 0; i < 4; i++)
            {
                if (Constants.direction_cycle[i] == initial_direction) { initial_direction_index = i; }
                //Console.WriteLine($"Finding the index of the initial direction {initial_direction} which is {initial_direction_index}");
            }

            // Sets the range based on the weapon range instructions
            float range = (range_instructions.set_range == -1? range_instructions.range_multiplier * base_range : range_instructions.set_range);

            // The list of spaces in range
            // I choose to include the origin no matter what at first so that it is not added later.
            List<GameSpace> spaces_in_range = [level[(int)origin_space.position.Y, (int)origin_space.position.X]];

            // The recursive function that adds all adjacent squares
            void AddAdjacentSpaces(GameSpace space)
            {
                //Console.WriteLine($"Adding the adjacent squares of {space.position}");
                // The adjacent game space that will be tested
                GameSpace adjacent_space = null;

                // Repeats four times
                for (int i = 0; i < 4; i++)
                {
                    //Console.WriteLine($"interation number {i}");
                    // selects an adjacent space based on the pattern: Left, Right, Down, up
                    // each potential space is tested to make sure it is within the bounds of the array, if it is not, continue to the next space
                    // if it is, then put it as the adjacent space and test it.
                    switch (i)
                    {
                        case 0: // Main Direction

                            //Console.WriteLine($"Testing main direction {initial_direction}, is in bounds: {GetDirectionInBounds(space, new Vector2(-1, 0)) != new Vector2(0, 0)}");
                            if (GetDirectionInBounds(space, initial_direction) != new Vector2(0, 0))
                            {
                                adjacent_space = level[(int)(space.position.Y + initial_direction.Y), (int)(space.position.X + initial_direction.X)];
                                //Console.WriteLine($"setting adjacent space to space: {adjacent_space.position}");
                                break;
                            }
                            //Console.WriteLine($"moving on");
                            continue;
                        case 1: // left side 

                            // The direction to the left of the main
                            Vector2 direction_left = Constants.direction_cycle[(int)Util.ConfineArray(3, initial_direction_index + 1)];
                            //Console.WriteLine($"The direction to the left of the main is {direction_left}");

                            //Console.WriteLine($"Testing, is in bounds: {GetDirectionInBounds(space, new Vector2(1, 0)) != new Vector2(0, 0)}");
                            if ((GetDirectionInBounds(space, direction_left) != new Vector2(0, 0)))
                            {
                                adjacent_space = level[(int)(space.position.Y + direction_left.Y), (int)(space.position.X + direction_left.X)];
                                //Console.WriteLine($"setting adjacent space to space: {adjacent_space.position}");

                                break;
                            }
                            //Console.WriteLine($"moving on");
                            continue;
                        case 2: // Right Side.

                            // The direction to the right of the main
                            Vector2 direction_right = Constants.direction_cycle[(int)Util.ConfineArray(3, initial_direction_index + 3)];
                            //Console.WriteLine($"right side direction: {direction_right}");

                            //Console.WriteLine($"Testing, is in bounds: {GetDirectionInBounds(space, new Vector2(0, 1)) != new Vector2(0, 0)}");
                            if ((GetDirectionInBounds(space, direction_right) != new Vector2(0, 0)))
                            {
                                adjacent_space = level[(int)(space.position.Y + direction_right.Y), (int)(space.position.X + direction_right.X)];
                                ////Console.WriteLine($"setting adjacent space to space: {adjacent_space.position}");

                                break;
                            }
                            //Console.WriteLine($"moving on");
                            continue;
                        case 3: // Backwards

                            //Console.WriteLine("This one should have gone up");
                            // The direction on the opposite side of the main
                            Vector2 direction_back = Constants.direction_cycle[(int)Util.ConfineArray(3, initial_direction_index + 2)];
                            //Console.WriteLine($"direction back: {direction_back}");

                            //Console.WriteLine($"Testing, is in bounds: {GetDirectionInBounds(space, new Vector2(0, -1)) != new Vector2(0, 0)}");
                            if ((GetDirectionInBounds(space, direction_back) != new Vector2(0, 0)))
                            {
                                adjacent_space = level[(int)(space.position.Y + direction_back.Y), (int)(space.position.X + direction_back.X)];
                                //Console.WriteLine($"setting adjacent space to space: {adjacent_space.position}");

                                break;
                            }
                            //Console.WriteLine($"moving on");
                            continue;
                    }

                    //Console.WriteLine($"Testing if space should be added, is space in list: {spaces_in_range.Contains(adjacent_space)}, is space within range: {Vector2.Distance(origin_space.position, adjacent_space.position) <= range}");
                    // Test to see if the space should be included (NOT already in list, WITHIN range)
                    if (!spaces_in_range.Contains(adjacent_space) && (Vector2.Distance(origin_space.position, adjacent_space.position) <= range))
                    {
                        // Now its time to see if it fits the pattern.
                        // First check to see if there is a pattern 
                        if (range_instructions.use_pattern)
                        {
                            // The input space is put in reference to the pattern,
                            // if it comes back false, then we move on
                            if (!range_instructions.range_pattern.CheckSpaceAgainstPattern(initial_direction, adjacent_space.position - origin_space.position))
                            {
                                continue;
                            }
                        }

                        // If the list is not supposed to include or go past walls AND the space has an entity
                        if (penetrate_walls == false && adjacent_space.IsEntityPresent())
                        {
                            // Then check if that entity is an empty space, if so move on to the next adjacent space
                            if (adjacent_space.entity.Symbol == '_') { continue; }
                        }

                        //Console.WriteLine($"Adding and using space {adjacent_space.position}");
                        // Once I've confirmed that this is a valid space to continue on, I add it to the list and use it for the next basis
                        spaces_in_range.Add(adjacent_space);

                        //adjacent_space.ChangeBorder("<", ">");
                        //for (int g = 0; g < 50; g++)
                        //{
                        //Console.WriteLine("");
                        //}
                        //RedisplayLevel();
                        ////Console.ReadLine();
                        ///
                        AddAdjacentSpaces(adjacent_space);
                    }

                    //Console.WriteLine($"Moving on to next space adjacent to space {space}");
                    // Else, just continue on and get a new adjacent space
                }
            }

            // Starts the spread with the origin
            AddAdjacentSpaces(origin_space);
            // Since the origin in the first called, and therefore the last to finish, it finishing will signify all possible spaces 

            //Console.WriteLine($"Is the origin included? {include_origin}");
            // if applicable, remove the origin from the list.
            if (!include_origin)
            {
                //Console.WriteLine("Removing origin");
                spaces_in_range.RemoveAt(0);
            }

            //Console.WriteLine("returning list");
            //Console.ReadLine();
            //RedisplayLevel();
            // returns the list
            return spaces_in_range;
        }

        /// <summary>
        /// Takes an spaces position and a direction to move in and checks to see if that move would be within the bounds of the level
        /// if the space would be within bounds, return that direction, else return <0, 0> (AKA dont move).
        /// </summary>
        /// <param name="starting_space">That space to check from</param>
        /// <param name="direction">The direction the entity intends to move towards</param>
        /// <returns>A direction that would keep the entity in bounds</returns>
        public Vector2 GetDirectionInBounds(GameSpace starting_space, Vector2 direction)
        {
            // Gets what would be the new position of the entity
            Vector2 new_position = starting_space.position + direction;

            // Checks to see if that new position is within the bounds of the level, if so, return the direction, its good to go
            if ((new_position.X > -1 && new_position.X < width) && (new_position.Y > -1 && new_position.Y < height))
            {
                return direction;
            }

            // If the new move would move out of bounds, return 0,0
            return new Vector2(0, 0);
        }
    }

    internal class Player(GameSpace starting_space) : IAttackEntity, IHealthEntity, IMoveableEntity
    {
        // Sets the constants
        public char Symbol { get; } = '*';

        public string Name { get; } = "Player";
        public float Max_health { get; set; } = 20;
        public float Current_health
        { 
            get
            {
                return Math.Clamp(_current_health, 0, Max_health);
            }
            set
            {
                _current_health = Math.Clamp(value, 0, Max_health);
            }
        }
        private float _current_health = 20;
        public double Speed { get; set; } = 1;
        public int Strength { get; set; } = 5;
        public float Base_Range { get; set; } = 1;
        public Weapon Weapon { get; set; } = Weapons.fist;


        public bool Enabled { get; set; } = true;

        // The only standard thing that changes.
        public GameSpace Current_Space { get; set; } = starting_space;

        // The culmination of speed points built up over turns.
        private double built_up_speed;


        // Player specific variables.

        // The range of the area around the player that will be revealed from the fog of war
        public float fog_of_war_revealing_range = 3.2f;

        // The current buildup of EXP
        public int EXP = 0;
        
        // Whenever EXP is collected it is multiplied by the EXP_multiplier
        public float EXP_multiplier = 1;

        // The acummulation of Gold
        public int gold = 0;

        // Determines the chance of collecting higher amounts of gold and weapons.
        public int base_gold_increase = 0;
        public float weapon_drop_chance_increase = 0;

        /// <summary>
        /// When the player dies, I need to reset all its values, meaning that the health is refilled and all stats are returned to base.
        /// </summary>
        public void ResetCharacter()
        {
            Max_health = 20;
            Current_health = 20;
            Speed = 1;
            Strength = 5;
            Base_Range = 1;
            Weapon = Weapons.fist;
            StorageManagement.weapons_storage.Clear();
            StorageManagement.weapons_storage.Add(Weapon);
            built_up_speed = 0;
            EXP = 0;
            gold = 0;

            LevelUpResources.Index = 0;
            LevelUpResources.EXP_requirement = 175;
        }

        // Object instance of the standard functions (so it will work with "this.")
        private Vector2 Move(Vector2 input)
        {
            Vector2 new_pos = ((IMoveableEntity)this).Move(input);
            Level.RevealSquaresInRange(this, fog_of_war_revealing_range + (Base_Range - 1));
            return new_pos;
        }
        
        private void AttackEntitiesInRange(Vector2 attack_direction)
        {
            ((IAttackEntity)this).AttackEntitiesInRange(attack_direction);
        }
        
        /// <summary>
        /// Levels up the players stats based on the input key value pair.
        /// </summary>
        /// <param name="pair">The pair to manage the level up, consists of a string key and a floating point value to add to the key's stat</param>
        public void LevelUpCharacter(KeyValuePair<string, float> pair)
        {
            switch (pair.Key)
            {
                case ("health"):
                    Max_health += (int)pair.Value;
                    Current_health += (int)pair.Value;
                    break;
                case ("range"):
                    Base_Range += pair.Value;
                    break;
                case ("strength"):
                    Strength += (int)pair.Value;
                    break;
                case ("speed"):
                    Speed += pair.Value;
                    break;
            }

            // Updates the text display and redisplays the level to show it.
            LevelManager.text_display = $"Level Up! " + (pair.Value == 0 ? "No Change" : $"Your {pair.Key} increased by {pair.Value}");

            LevelManager.current_level.RedisplayLevel();
            Task.Delay(750);
        }

        /// <summary>
        /// Levels up the character based on the amount of provided level ups, or the amount of EXP the player has 
        /// </summary>
        /// <param name="base_level_up">The amount of definate Level Ups, provided by chests or what not</param>
        public void LevelUp(int base_level_up = 0)
        {
            int level_ups = base_level_up;
            do
            {
                while (level_ups > 0)
                {
                    LevelUpCharacter(LevelUpResources.level_up_array[LevelUpResources.Index]);
                    level_ups--;
                    LevelUpResources.Index++;
                }

                if (EXP >= LevelUpResources.EXP_requirement)
                {
                    level_ups++;
                    EXP -= LevelUpResources.EXP_requirement;
                }

            } while (level_ups > 0);
        }

        public void IncreaseEXP(int EXP_increase)
        {
            EXP += (int)(EXP_increase * EXP_multiplier);
            LevelUp();
        }

        // When the player dies, I dont actually want them to die, I will check that later, so I need to remove that part of the change health function
        public void ChangeHealth(IHealthEntity target, int health_change)
        {
            Current_health += health_change;
        }

        /// <summary>
        /// Waits for an input and then moves based on that input (w, a, s, d)
        /// </summary>
        public void Action()
        {
            // Adds the speed to the built up speed
            built_up_speed += Speed;
            int speed_subtractor = 0;

            // Loops for the amount of moves per turn, or speed
            // i starts at one so a decimal speed wont trigger it
            // and the loop uses <= so that a speed of 1 WILL trigger it, at which point 1 is subtrated from built up speed.
            for (int i = 1; i <= built_up_speed; i++, speed_subtractor++)
            {
                ConsoleKey input_key = Console.ReadKey().Key; // Reads the next key input

                // Clears the bottom display (done after the read key so that there is time to read it.)
                LevelManager.BottomTextDisplay("");

                try
                {
                    switch (input_key)
                    {
                        // Moves based on the key input using the built in move function.
                        case ConsoleKey.W: Move(new Vector2(0, -1)); break;
                        case ConsoleKey.A: Move(new Vector2(-1, 0)); break;
                        case ConsoleKey.S: Move(new Vector2(0, 1)); break;
                        case ConsoleKey.D: Move(new Vector2(1, 0)); break;
                        case ConsoleKey.UpArrow: AttackEntitiesInRange(new(0, -1)); break;
                        case ConsoleKey.LeftArrow: AttackEntitiesInRange(new(-1, 0)); break;
                        case ConsoleKey.RightArrow: AttackEntitiesInRange(new(1, 0)); break;
                        case ConsoleKey.DownArrow: AttackEntitiesInRange(new(0, 1)); break;
                        case ConsoleKey.Z: UIManagement.LoadWeaponMenu(StorageManagement.weapons_storage); i--; speed_subtractor--; break;
                        case ConsoleKey.X: Menus.StatsScreen(); i--; speed_subtractor--; break;

                        // Clears the fog of war (for testing reasons)
                        case ConsoleKey.F1: 
                            foreach(GameSpace g in LevelManager.current_level.level)
                            {
                                g.is_visable = true;
                            }
                            LevelManager.current_level.RedisplayLevel();
                            i--;
                            break;

                        // Gives me a weapon with REALLY long reach and does a LOT of damage, also for testing purposes
                        case ConsoleKey.P:
                            StorageManagement.weapons_storage.Add(Weapons.p_sword);
                            break;

                        // opens the commands menu.
                        case ConsoleKey.M:
                            Menus.CommandsLoop();
                            break;

                        // If one that is not defined is called, subtract one from I so that the code repeats once more, and then break;
                        default: LevelManager.BottomTextDisplay("Input \"" + input_key + "\"is not a valid input, please pick anouther"); i--; speed_subtractor--; break;
                    }

                }
                catch (Exception e)
                {
                    LevelManager.BottomTextDisplay("Invalid Action, pick again");
                    i--; speed_subtractor--;
                }

                // After every action redisplay the level (because of speed)
                LevelManager.current_level.RedisplayLevel();
            }

            built_up_speed -= speed_subtractor;
        }
    }

    /// <summary>
    /// A Basic enemy that will move towards the player and then attack when in range
    /// </summary>
    /// <param name="name">The Name of the enemy</param>
    /// <param name="max_health">The enemies starting health</param>
    /// <param name="speed">How many actions the entity can do per turn</param>
    /// <param name="strength">The base for calculating damage, it multiplied by a weapons damage multiplier</param>
    /// <param name="base_range">The range of this enemies attacks, can be multiplied by weapons</param>
    /// <param name="weapon">The weapon held by the enemy, has a chance of being dropped</param>
    /// <param name="EXP_reward">The reward in EXP for defeating this enemy</param>
    /// <param name="gold_reward">The range of gold to be awarded to the player for defeating this enemy</param>
    /// <param name="starting_space">The location the enemy starts on</param>
    internal class BasicEnemy(char symbol, string name, float max_health, double speed, int strength, float base_range, Weapon weapon, int EXP_reward, Vector2 gold_reward, GameSpace starting_space, float player_detection_range) : IEnemyEntity
    {
        // random class
        Random rand = new();

        // Sets the constants
        public char Symbol { get; } = symbol;
        public string Name { get; } = name;
        public float Max_health { get; set; } = max_health;
        public float Current_health
        {
            get
            {
                return Math.Clamp(_current_health, 0, Max_health);
            }
            set
            {
                _current_health = Math.Clamp(value, 0, Max_health);
            }
        }
        private float _current_health = max_health;
        public double Speed { get; set; } = speed;
        public int Strength { get; set; } = strength;
        public float Base_Range { get; set; } = base_range;
        public Weapon Weapon { get; set; } = weapon;

        public bool Enabled { get; set; } = true;

        public float Player_detection_range { get; } =  player_detection_range;
        public int EXP_reward { get; } = EXP_reward;

        private Vector2 gold_reward { get; } = gold_reward;


        // The space the enemt currently occupies
        public GameSpace Current_Space { get; set; } = starting_space;

        // The culmination of speed points built up over turns.
        private double built_up_speed;

        /// <summary>
        /// gives a copy of the enemy that this is being called from, mainly used for predefined enemies.
        /// </summary>
        /// <param name="starting_space">The space the clone occupies</param>
        /// <returns>A copy of the object</returns>
        public BasicEnemy Clone(GameSpace starting_space)
        {
            return new BasicEnemy(Symbol, Name, Max_health, Speed, Strength, Base_Range, Weapon, EXP_reward, gold_reward, starting_space, Player_detection_range);
        }

        // Redefines the destroy entity function so I can add removing it from the levels action entities list
        public void DestroyEntity()
        {
            bool include_weapon = false;

            LevelManager.current_level.action_entities.Remove(this);
            LevelManager.current_level.player.IncreaseEXP(EXP_reward);
            int gold_rewarded = rand.Next((int)gold_reward.X + LevelManager.player.base_gold_increase, (int)gold_reward.Y + LevelManager.player.base_gold_increase);
            LevelManager.current_level.player.gold += gold_rewarded;

            // one in four chance to get the enemies weapon ONLY if the player does not already have the weapon
            // This chance can be increased by the players weapon looting skill.
            if (rand.Next(21) <= (4 + LevelManager.player.weapon_drop_chance_increase) && !StorageManagement.weapons_storage.Contains(Weapon)) { StorageManagement.weapons_storage.Add(Weapon); include_weapon = true; }

            //Console.WriteLine("Removing entity from action entity list: " + Name);
            LevelManager.BottomTextDisplay($"You killed a {Name} and were awarded {EXP_reward} EXP, the {Name} had {gold_rewarded} gold on it" + (include_weapon? $". The {Name} dropped its {Weapon.Name}":""));
        }

        // Object instance of the standard functions (so it will work with "this.")
        private Vector2 Move(Vector2 input)
        {
            return ((IMoveableEntity)this).Move(input);
        }
        private void AttackEntitiesInRange(Vector2 attack_direction)
        {
            ((IAttackEntity)this).AttackEntitiesInRange(attack_direction);
        }
        private bool IsPlayerInRange(float range, RangeInstructions r_i)
        {
            return ((IEnemyEntity)this).IsPlayerInRange(range, r_i);
        }

        /// <summary>
        /// For the basic enemy, this is moving towards the player and attacking when in range
        /// </summary>
        public void Action()
        {
            // Adds the speed to the built up speed
            built_up_speed += Speed;
            int speed_subtractor = 0;

            // Loops for the amount of moves per turn, or speed
            // i starts at one so a decimal speed wont trigger it
            // and the loop uses <= so that a speed of 1 WILL trigger it, at which point 1 is subtrated from built up speed.
            for (int i = 1; i <= built_up_speed; i++, speed_subtractor++)
            {
                // Checks to see if the enemy can even detect the player, then continues if not
                if (!IsPlayerInRange(Player_detection_range, Constants.standard_circle_range)) { continue; }

                // Finds the direction towards the player
                Vector2 direction_towards_player = LevelManager.current_level.player.Current_Space.position - this.Current_Space.position;
                // Turn the vector into a simple directional vector
                if (Math.Abs(direction_towards_player.X) > Math.Abs(direction_towards_player.Y))
                {
                    // Reassigns a value to direction towards player
                    direction_towards_player = new(1 * (Math.Abs(direction_towards_player.X) / direction_towards_player.X), 0);
                }
                else
                {
                    // Reassigns a value to direction towards player
                    direction_towards_player = new(0, 1 * (Math.Abs(direction_towards_player.Y) / direction_towards_player.Y));
                }

                // Checks if the player is in range, and if so attacks
                // This will always be first priority, so check for this first, and continue if accomplished
                if (IsPlayerInRange(Base_Range, Weapon.range_instructions)) { AttackEntitiesInRange(direction_towards_player); continue; }

                // Finds the direction to travel by seeing if the width or height towards the player is longer,
                int width = (int)LevelManager.player.Current_Space.position.X - (int)Current_Space.position.X;
                int height = (int)LevelManager.player.Current_Space.position.Y - (int)Current_Space.position.Y;

                // For the whole direction logic, I dont use GetDirectionInBounds because I also need to check for wall and other entities.

                Vector2 direction;
                Vector2 other_direction = new(0, 0); // if still 0,0 by the time to be called, then there is no other direction.
                if (Math.Abs(width) > Math.Abs(height))
                {
                    direction = new Vector2(width / Math.Abs(width), 0);
                    if (height != 0) { other_direction = new Vector2(0, height / Math.Abs(height)); } // if the height is not 0, the other direction exists.
                }
                else
                {
                    direction = new Vector2(0, height / Math.Abs(height));
                    if (width != 0) { other_direction = new Vector2(width / Math.Abs(width), 0); } // diddo but with width

                }

                try
                {
                    Move(direction);
                    continue;
                }
                catch (InvalidMoveException) // If the inital move is invalid, try to move in the other direction if it exists
                {
                    if (other_direction != new Vector2(0,0)) // If the other direction stayed at (0, 0), then it doesnt exist.
                    {
                        try
                        {
                            Move(other_direction);
                            continue;
                        }
                        catch { };
                    }
                    continue;
                }
            }

            built_up_speed -= speed_subtractor;
        }
    }

    internal class Teleporter() : IPlayerInteractableEntity
    {
        public char Symbol { get; } = '@';
        public string Name { get; } = "teleporter";
        public GameSpace Current_Space { get; set; } = null;
        public float Max_health { get; set; } = 0;
        public float Current_health
        {
            get
            {
                return Math.Clamp(_current_health, 0, Max_health);
            }
            set
            {
                _current_health = Math.Clamp(value, 0, Max_health);
            }
        }
        private float _current_health = 0;
        public bool Enabled { get; set; } = true;
        public void DestroyEntity()
        {
            UIManagement.FadeOut();
            Thread.Sleep(1000);
            LevelManager.ChangeLevel(LevelManager.current_level_number + 1);
            LevelManager.current_level.fadeLevelIn(true);
        }
    }

    internal class ShopKeeper(List<IShopItem> shop_item_table) : IPlayerInteractableEntity
    {
        public char Symbol { get; } = 'S';
        public string Name { get; } = "shop-keeper";
        public GameSpace Current_Space { get; set; } = null;
        public float Max_health { get; set; } = 1;
        public float Current_health
        {
            get
            {
                return Math.Clamp(_current_health, 0, Max_health);
            }
            set
            {
                _current_health = Math.Clamp(value, 0, Max_health);
            }
        }
        private float _current_health = 1;
        public bool Enabled { get; set; } = true;

        // The table to draw shop items from (100 items).
        public List<IShopItem> shop_items_table = shop_item_table;

        // When this enemy is attacked, the player enters the shop.
        public void ChangeHealth(IHealthEntity target, int health_change)
        {
            Menus.ShopScreen();
        }
    }

    internal class Chest(List<KeyValuePair<string, int>> rewards, GameSpace starting_space) : IPlayerInteractableEntity
    {
        Random rand = new(); // Used for random rewards.
        public float Max_health { get; set; } = 0;
        public float Current_health { get; set; } = 0;
        public char Symbol { get; set; } = '?';
        public string Name { get; set; } = "Chest";
        public bool Enabled { get; set; } = true;
        public GameSpace Current_Space { get; set; } = starting_space;

        private List<KeyValuePair<string, int>> rewards = rewards;

        /// <summary>
        /// Gives a random result for opening the chest, based on the classes rewards list.
        /// </summary>
        public void GiveRandomReward()
        {
            // First we need to get a random item from the list
            KeyValuePair<string, int> reward = rewards[rand.Next(rewards.Count - 1)];

            switch (reward.Key)
            {
                case ("nothing"): // When the chest is empty, nothing returned.
                    LevelManager.BottomTextDisplay("The chest was empty");
                    break;
                case ("gold"):
                    LevelManager.BottomTextDisplay($"The chest was filled with {reward.Value} peices of gold");
                    LevelManager.player.gold += reward.Value;
                    break;
                case ("EXP"):
                    LevelManager.BottomTextDisplay($"The chest bestowed you with {reward.Value} EXP");
                    LevelManager.player.IncreaseEXP(reward.Value);
                    break;
                case ("level_up"):
                    LevelManager.BottomTextDisplay($"The chest bestowed you with enough EXP for {reward.Value} level ups");
                    LevelManager.player.LevelUp(reward.Value);
                    LevelManager.player.EXP = 0;
                    break;
                case ("health"):
                    LevelManager.BottomTextDisplay($"The chest contained a health potion that healed {reward.Value} health");
                    if (LevelManager.player is IHealthEntity entity) // It will be, I just dont know how to do this for some reason
                    {
                        entity.ChangeHealth(entity, reward.Value);
                    }
                    break;
            }
            LevelManager.current_level.RedisplayLevel();
        }

        // I need to change this here so that it gives a reward when destroyed.
        public void DestroyEntity()
        {
            GiveRandomReward();
        }

        /// <summary>
        /// Since I will use chests mutliple times to save their specific loot tables, I need to be able to clone them 
        /// </summary>
        /// <param name="starting_space">The space the clone occupies</param>
        /// <returns>A copy of the object</returns>
        public Chest Clone(GameSpace starting_space)
        {
            return new Chest(rewards, starting_space);
        }
    }
    class EmptySpace(GameSpace space) : IEntity
    {
        public char Symbol { get; } = '_';
        public string Name { get; } = "wall";
        public GameSpace Current_Space { get; set; } = space;
        public bool Enabled { get; set; } = true;
    }

    /// <summary>
    /// A class for each space in the game, each space must start with a position
    /// and can be filled later
    /// </summary>
    /// <param name="position">The position of the game space</param>
    /// <param name="start">The starting border character</param>
    /// <param name="end">The ending border character</param>
    internal class GameSpace(Vector2 position, IEntity? entity = null, string start = "[", string end = "]")
    {
        // Variables.
        public Vector2 position = position;

        public IEntity? entity = entity;

        // I AM STARTING FOG OF WAR IMPLIMENTATION!!!!!!! YAY
        // Bool for tracking is a space has been "revealed"

        // Until I can make sure that all bugs in the generation are ironed out, I am going to reveal the map during generation so that I can check irregulatrities when they happen
        public bool is_visable = true;

        // stores the characters to be used as the border of the game space
        private string space_border_start = start;
        private string space_border_end = end;

        public void ChangeBorder(string start = "[", string end = "]")
        {
            space_border_start = start;
            space_border_end = end;
        }

        /// <returns>True is the GameSpace contains an entity</returns>
        public bool IsEntityPresent()
        {
            return entity != null;
        }

        /// <returns>A string repersentation of the game space inlcuding the unique symbol (if an entity is present)</returns>
        public string GetSpaceString()
        {
            // Returns a blank space when the space isn't revealed,
            // checking this first prevents all later options from being called
            if (!is_visable) { return "   "; }

            // returns an empty space if there is no entity
            if (entity == null)
            {
                return space_border_start + " " + space_border_end;
            }

            // The symbol '_' returns a blank area, used for making more complicated maps.
            return entity.Symbol == '_' ? "   " : space_border_start + entity.Symbol + space_border_end;
        }
    }
}


