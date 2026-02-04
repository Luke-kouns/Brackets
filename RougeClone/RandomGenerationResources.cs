using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Utility;

namespace GameSystems
{
    /// <summary>
    /// The class for a room within a level 
    /// </summary>
    internal class Room
    {
        readonly Random rand = new();

        // The name of the rectangle, used for debug identification
        public string name;

        // The Rectangle that encompased the room itself
        public Rect _room_rectangle;
        public Rect room_rectangle;

        // The area around the rectangle where anouther rooms space cannot inhabit.
        public Rect border_rectangle;

        private IEntity[] entity_array = [];
        public int number_of_entities;

        // The rooms chance of spawning a chest per entity in the room.
        private int chance_of_chest;

        public int[,]? room_layout = null;

        public GameSpace[,] spaces;

        public List<Room> connected_rooms = [];

        public Room(int width, int height, string name, int chance_of_chest = 10)
        {
            this.name = name;
            this.chance_of_chest= chance_of_chest;

            room_rectangle = new Rect(new Vector2(0, 0), width, height); // Minus one because the first point is included in the width. (weird side effect of the square based coords)
            border_rectangle = new Rect(new Vector2(-1, -1), width + 2, height + 2);

            spaces = new GameSpace[height, width];

            for (int h = 0; h < height; h++)
            {
                for (int w = 0; w < width; w++)
                {
                    // Sets the space at the given location to a new space with a position equivalent to its index in the array
                    spaces[h, w] = new GameSpace(new Vector2(w, h));
                }
            }
        }

        // Generates the room with position (top_left) at 0,0 and complex layout determined by a 1 / 0 array
        public Room(int width, int height, int[,] room_layout, string name, int chance_of_chest = 15)
        {
            this.name = name;
            this.chance_of_chest = chance_of_chest;

            room_rectangle = new Rect(new Vector2(0, 0), width , height);    // Minus one because the first point is included in the width. (weird side effect of the square based coords)
            border_rectangle = new Rect(new Vector2(-1, -1), width + 2, height + 2);

            spaces = new GameSpace[height, width];
            this.room_layout = room_layout;

            for (int h = 0; h < height; h++)
            {
                for (int w = 0; w < width; w++)
                {
                    // Sets the space at the given location to a new space with a position equivalent to its index in the array
                    // Its position is then compaired to the room_layout, and filled with a wall if appropreate
                    spaces[h, w] = new GameSpace(new Vector2(w, h));
                    spaces[h, w].entity = room_layout[h, w] == 1 ? null : new EmptySpace(spaces[h, w]);
                }
            }
        }

        /// <summary>
        /// Populates a room based on the given list and number of entities
        /// </summary>
        public void PopulateRoom(GameSpace[,] level, List<IActionEntity> action_entities, List<Chest> chests)
        {
            // A function to check for valid placment
            bool IsValidPlacement(Vector2 pos)
            {
                Console.WriteLine($"Checking if the chosen position is filled, positions entity is {spaces[(int)pos.Y, (int)pos.X].entity}");

                if (spaces[(int)pos.Y, (int)pos.X].entity == null)
                {
                    Console.WriteLine($"That spot is empty, return true");

                    return true;
                }

                Console.WriteLine($"That spot is filled, return false");
                return false;
            }

            Console.WriteLine($"Looping for number of entities: {number_of_entities}");

            // The new way that I am doing chests is that all entities have a chance to spawn a chest with them, not that chests take the place of an entity
            // In order for this to work, we need a variable limit to the for loop that can increase if a chest is added.

            int iterations = number_of_entities; // It starts as the number of entities

            for (int i = 0; i < iterations; i++)
            {
                Console.WriteLine($"entity {i + 1}");

                // The position of the entity
                Vector2 pos;

                // if the entity came in a Utility room, then it should be in the center of the room
                if (name == "utility room")
                {
                    pos = new(1, 1);
                    goto pos_found;
                }

                // generates a random position until a valid one is determined
                while (true)
                {
                    Console.WriteLine($"Finding a valid position");

                    pos = new(rand.Next(0, room_rectangle.width), rand.Next(0, room_rectangle.height));

                    Console.WriteLine($"testing new postion in room: {pos}");

                    if (IsValidPlacement(pos))
                    {
                        break;
                    }
                }

                pos_found: // Used to skip the while loop when the room is a utility room.

                Console.WriteLine($"Room Rectangle top Left = {room_rectangle.top_left}");

                // Gets the level position
                Vector2 level_pos = pos + room_rectangle.top_left;

                Console.WriteLine($"Calculate corresponding position on the level, which is {level_pos}");

                // In order to use the same entity for later checking (mainly because I am too lazy to rework the system) we put it here
                IEntity entity;

                // Now we check to see if we should spawn from the entity list or the chest list
                if (i < number_of_entities) // If I is less than the number of entites, then we know it should be an entity
                {
                    // Randomly gets the entity
                    entity = entity_array[rand.Next(0, entity_array.Length)];

                    Console.WriteLine($"Generating Random entity, which is {entity.Name}");
                }
                else // If it is higher, it was one of the added iterations, and should be a chest.
                {
                    // Randomly get a chest
                    entity = chests[rand.Next(0, chests.Count)];
                }

                //Places the entity in the level

                Console.WriteLine($"Placing entity in level");

                // Im not super happy about how this is working out, but basically its going to end up being a long if else chain to check for each
                // instance of an object that needs to be cloned, or if it can but be the referenced instance

                if (entity is BasicEnemy _entity) // If the entity is a basic enemy, cast it as a basic enemy and call the clone function, placing the enemy in its new location
                {
                    Console.WriteLine($"The entity \"{_entity}\"is a basic enemy, clone it at position {(int)level_pos.X}, {(int)level_pos.Y}");

                    entity = _entity.Clone(level[(int)level_pos.Y, (int)level_pos.X]);
                    level[(int)level_pos.Y, (int)level_pos.X].entity = entity;

                    // Chance to spawn a chest
                    int rand_num = rand.Next(1, 101);
                    // If chets should be spawned, increase the iterations, any iteration over the base entity amount is a chest.
                    if (rand_num <= chance_of_chest) { iterations++; } 
                }
                else if (entity is Chest chest_entity)
                {
                    Console.WriteLine($"The entity \"{chest_entity}\"is a chest, clone it at position {(int)level_pos.X}, {(int)level_pos.Y}");

                    entity = chest_entity.Clone(level[(int)level_pos.Y, (int)level_pos.X]);
                    level[(int)level_pos.Y, (int)level_pos.X].entity = entity;
                }
                else // If the entity is not a saved instance with specific values (so only one will be in the level or its a plain class not a instance), place it manually
                {
                    Console.WriteLine($"The entity \"{entity}\" is not an instance, placing it at position {(int)level_pos.X}, {(int)level_pos.Y}");
                    level[(int)level_pos.Y, (int)level_pos.X].entity = entity;
                    entity.Current_Space = level[(int)level_pos.Y, (int)level_pos.X];
                }

                Console.WriteLine($"Placing the entity in the room spaces at position {pos.X}, {pos.Y}");

                // places the entity in the room, so that anouther entity wont go there
                spaces[(int)pos.Y, (int)pos.X].entity = entity;

                // Adds the action entities to the levels action entity list
                if (entity is IActionEntity action_entity) 
                { 
                    Console.WriteLine($"Adding the entity to the Action Entities array");
                    if (action_entity.Name != "Player") { action_entities.Add(action_entity); } // Makes sure the player isnt added to the list, this causes problems. I forgot to do this before.
                }
            }
        }

        /// <summary>
        /// Clones a room with modified characteristics
        /// </summary>
        /// <param name="top_left">The new top-left position of the room</param>
        /// <param name="entity_array">The new entity array of the room </param>
        /// <param name="number_of_entities">The new amount of entities in the room</param>
        public Room Clone(Vector2 top_left, IEntity[] entity_array, int number_of_entities)
        {
            // Defines the room to return
            Room return_room;

            // Sets the room to return to be the same as the current room
            if (room_layout == null) 
            { 
                return_room = new(room_rectangle.width, room_rectangle.height, name); 
            } 
            else 
            {
                return_room = new(room_rectangle.width, room_rectangle.height, room_layout, name);
            }

            Console.WriteLine($"Return Room Starter settings: top left is {return_room.room_rectangle.top_left}, top right is {return_room.room_rectangle.bottom_right}");

            // Changes the locations of the rectangle points by using the new top_left as the change vector 
            return_room.room_rectangle.MoveRect(top_left);
            return_room.border_rectangle.MoveRect(top_left);

            // Updates the positions of all the gamespaces within the room
            foreach (GameSpace g in spaces)
            {
                g.position += top_left;
            }

            // Changes the entity array and number of entities
            return_room.entity_array = entity_array;
            return_room.number_of_entities = number_of_entities;

            Console.WriteLine($"Return room ending TL {return_room.room_rectangle.top_left}, BR {return_room.room_rectangle.bottom_right}, EA {entity_array}, NOE {number_of_entities}");

            return return_room;
        }
    }


    static class Rooms
    {
        public static Room utility_room = new(3, 3, "utility room");

        /// <summary>
        /// Rooms of size 5 x 5 or less
        /// </summary>
        public static Room[] small_rooms = [
            new Room(5, 5, "5x5 standard"), // 5 x 5 standard square
            new Room(4, 4, new int[4, 4]
            {
                {0, 1, 1, 0},
                {1, 1, 1, 1},
                {1, 1, 1, 1},
                {0, 1, 1, 0}
            }, "4x4 cross"), // 4 x 4 cross shaped
            new Room(4, 4, "4x4 standard"), // 4 x 4 standard square
            new Room(3, 5, "3x5 standard"), // 3 x 5 standard rectangle
            new Room(5, 3, "5x3 standard"),

            new Room(5, 5, new int[5, 5]
                {
                    {1, 1, 1, 1, 1},
                    {1, 1, 1, 1, 1},
                    {1, 1, 0, 1, 1},
                    {1, 1, 0, 1, 1},
                    {1, 1, 0, 1, 1}
                }, "5x5 Arch 1"),
            new Room(5, 5, new int[5, 5]
                {
                    {0, 1, 1, 1, 0},
                    {1, 1, 1, 1, 1},
                    {1, 1, 1, 1, 1},
                    {1, 1, 1, 1, 1},
                    {0, 1, 1, 1, 0}
                }, "5x5 cross"),
            new Room(5, 3, new int[3, 5]
                {
                    {0, 0, 1, 0, 0},
                    {0, 1, 1, 1, 0},
                    {1, 1, 1, 1, 1}
                }, "5x3 Triangle"),
            new Room(5, 5, new int[5, 5]
                {
                    {0, 1, 1, 1, 0},
                    {1, 1, 0, 1, 1},
                    {1, 0, 0, 0, 1},
                    {1, 1, 0, 1, 1},
                    {0, 1, 1, 1, 0}
                }, "5x5 Doughnut"),
            new Room(4, 4, new int[4, 4]
                {
                    {1, 0, 1, 1},
                    {1, 0, 1, 1},
                    {1, 1, 1, 0},
                    {1, 1, 1, 0}
                }, "4x4 Duck"),
            new Room(3, 3, new int[3, 3]
                {
                    {1, 1, 1},
                    {1, 0, 1},
                    {1, 1, 1}
                }, "3x3 Loop"),
            new Room(4, 4, new int[4, 4]
                {
                    {1, 1, 1, 1},
                    {1, 0, 0, 1},
                    {1, 0, 0, 1},
                    {1, 1, 1, 1}
                }, "4x4 loop"),
            new Room(4, 4, new int[4, 4]
                {
                    {1, 1, 1, 1},
                    {1, 1, 1, 1},
                    {0, 1, 1, 0},
                    {0, 1, 1, 0}
                }, "4x4 T-Shaped"),
            new Room(4, 4, new int[4, 4]
                {
                    {0, 1, 1, 0},
                    {0, 1, 1, 0},
                    {1, 1, 1, 1},
                    {1, 1, 1, 1}
                }, "4x4 T-Shaped inverted"),
            new Room(5, 5, new int[5, 5]
                {
                    {1, 1, 0, 1, 1},
                    {1, 1, 1, 1, 1},
                    {0, 1, 1, 1, 0},
                    {1, 1, 1, 1, 1},
                    {1, 1, 0, 1, 1}
                }, "5x5 X - shaped"),
            new Room(5, 5, new int[5, 5]
                {
                    {1, 1, 0, 1, 1},
                    {1, 1, 0, 1, 1},
                    {1, 1, 1, 1, 1},
                    {1, 1, 0, 1, 1},
                    {1, 1, 0, 1, 1},
                }, "5x5 H-shaped")
            ];

        /// <summary>
        /// Rooms of size 7 x 7 to 9 x 9
        /// </summary>
        public static Room[] medium_rooms = [
            new Room(7, 7, "7x7 standard"),
            new Room(8, 8, "8x8 standard"),
            new Room(9, 9, "9x9 standard"),

            new Room(7, 7, new int[7, 7]
                {
                    {1, 1, 1, 0, 1, 1, 1},
                    {1, 1, 1, 1, 1, 1, 1},
                    {1, 1, 1, 0, 1, 1, 1},
                    {0, 1, 0, 0, 0, 1, 0},
                    {1, 1, 1, 0, 1, 1, 1},
                    {1, 1, 1, 1, 1, 1, 1},
                    {1, 1, 1, 0, 1, 1, 1}
                }, "7x7 treasure room", 40),

            new Room(8, 8, new int[8, 8]
                {
                    {1, 1, 1, 1, 1, 1, 1, 1},
                    {1, 1, 1, 1, 1, 1, 1, 1},
                    {1, 1, 0, 0, 0, 0, 0, 0},
                    {1, 1, 1, 1, 1, 1, 1, 1},
                    {1, 1, 1, 1, 1, 1, 1, 1},
                    {0, 0, 0, 0, 0, 0, 1, 1},
                    {1, 1, 1, 1, 1, 1, 1, 1},
                    {1, 1, 1, 1, 1, 1, 1, 1}
                }, "8x8 S - shaped"),
            new Room(7, 7, new int[7, 7]
                {
                    {0, 0, 1, 1, 1, 0, 0},
                    {0, 0, 1, 0, 1, 0, 0},
                    {1, 1, 1, 1, 1, 1, 1},
                    {1, 0, 1, 0, 1, 0, 1},
                    {1, 1, 1, 1, 1, 1, 1},
                    {0, 0, 1, 0, 1, 0, 0},
                    {0, 0, 1, 1, 1, 0, 0}
                }, "7x7 Checkerboard Cross"),
            new Room(9, 9, new int[9, 9]
                {
                    {1, 1, 1, 0, 0, 0, 0, 0, 0},
                    {1, 1, 1, 1, 0, 0, 0, 0, 0},
                    {1, 1, 1, 1, 1, 1, 1, 1, 0},
                    {1, 1, 1, 1, 1, 1, 1, 0, 0},
                    {1, 0, 1, 1, 1, 1, 1, 0, 0},
                    {1, 1, 0, 1, 1, 1, 1, 1, 0},
                    {1, 1, 0, 0, 1, 1, 1, 1, 1},
                    {0, 0, 0, 0, 1, 1, 1, 1, 1},
                    {0, 0, 0, 0, 1, 1, 1, 1, 1}
                }, "9x9 Random"),
            ];

        /// <summary>
        /// Rooms of size 11 x 11 to 13 x 13
        /// </summary>
        public static Room[] large_rooms = [
            new Room(11, 11, "11x11 standard"),
            new Room(12, 12, "12x12 standard"),
            new Room(13, 13, "13x13 standard"),

            new Room(11, 11, new int[11, 11]
                {
                    { 0,  1,  1,  1,  1,  1,  1,  1,  1,  1,  0, },
                    { 1,  1,  0,  0,  1,  1,  1,  0,  0,  1,  1, },
                    { 1,  0,  0,  1,  1,  1,  1,  1,  0,  0,  1, },
                    { 1,  0,  1,  1,  1,  1,  1,  1,  1,  0,  1, },
                    { 1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1, },
                    { 1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1, },
                    { 1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1, },
                    { 1,  0,  1,  1,  1,  1,  1,  1,  1,  0,  1, },
                    { 1,  0,  0,  1,  1,  1,  1,  1,  0,  0,  1, },
                    { 1,  1,  0,  0,  1,  1,  1,  0,  0,  1,  1, },
                    { 0,  1,  1,  1,  1,  1,  1,  1,  1,  1,  0, }
                }, "11x11 Treasure Room", 33),

            new Room(11, 11, new int[11,11] 
            {
                {1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
                {1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1},
                {1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1},
                {1, 0, 0, 1, 1, 1, 1, 1, 0, 0, 1},
                {1, 0, 0, 1, 1, 1, 1, 1, 0, 0, 1},
                {1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
                {1, 0, 0, 1, 1, 1, 1, 1, 0, 0, 1},
                {1, 0, 0, 1, 1, 1, 1, 1, 0, 0, 1},
                {1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1},
                {1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1},
                {1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
            }, "12x12 Colloseam"),

            new Room(13, 13, new int[13, 13]
                {
                    {0, 0, 0, 0, 1, 1, 1, 1, 1, 0, 0, 0, 0},
                    {0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0},
                    {0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0},
                    {0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0},
                    {1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
                    {1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
                    {1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
                    {1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
                    {1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1},
                    {0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0},
                    {0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0},
                    {0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0},
                    {0, 0, 0, 0, 1, 1, 1, 1, 1, 0, 0, 0, 0}
                }, "13x13 Circle"),
            new Room(13, 13, new int[13, 13]
                {
                    {0, 0, 0, 0, 1, 1, 1, 1, 1, 0, 0, 0, 0},
                    {0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0},
                    {0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0},
                    {0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0},
                    {1, 1, 1, 1, 1, 0, 0, 0, 1, 1, 1, 1, 1},
                    {1, 1, 1, 1, 0, 0, 0, 0, 0, 1, 1, 1, 1},
                    {1, 1, 1, 1, 0, 0, 0, 0, 0, 1, 1, 1, 1},
                    {1, 1, 1, 1, 0, 0, 0, 0, 0, 1, 1, 1, 1},
                    {1, 1, 1, 1, 1, 0, 0, 0, 1, 1, 1, 1, 1},
                    {0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0},
                    {0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0},
                    {0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0},
                    {0, 0, 0, 0, 1, 1, 1, 1, 1, 0, 0, 0, 0}
                }, "13x13 Doughnut")
            ];
    }
}
