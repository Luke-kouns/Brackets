using GameSystems;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace GameSystems
{
    /// <summary>
    /// The Basic interface for an object that can ocuppy a game space
    /// </summary>
    internal interface IEntity
    {
        public char Symbol { get; }
        public string Name { get; }
        public GameSpace Current_Space { get; set; }
        public bool Enabled { get; set; }

        /// <summary>
        /// Removes the entity from the level and disables it 
        /// </summary>
        public void DisableEntity()
        {
            Enabled = false;
            Current_Space.entity = null;
            Current_Space = null;

            LevelManager.current_level.disabled_entites.Add(this);
        }

        /// <summary>
        /// Does nothing in base, but can be edited to add effects
        /// </summary>
        public void DestroyEntity()
        {
            // Does nothing
        }
    }
    
    /// <summary>
    /// An interface for entities with health, and they must have a space to cling to
    /// </summary>
    internal interface IHealthEntity : IEntity
    {
        public float Max_health { get; set; }
        public float Current_health { get; set; }

        /// <summary>
        /// The basic function for changing health
        /// </summary>
        /// <param name="target">The entity to manipulate health for</param>
        /// <param name="health_change">The change in health (is added to current health)</param>
        public void ChangeHealth(IHealthEntity target, int health_change)
        {
            Current_health += health_change;

            if (Current_health <= 0)
            {
                target.DisableEntity();
            }
        }
    }

    /// <summary>
    /// An interface for interactables (IHealthEntities) that should only be effected by the player, no function other than sorting.
    /// </summary>
    internal interface IPlayerInteractableEntity : IHealthEntity {}

    /// <summary>
    /// The interface or entities that do an action, 
    /// The action is not movement or attacking
    /// EX: Enemy spawner (Cannot move, cannot attack, but still acts)
    /// </summary>
    internal interface IActionEntity : IEntity
    {
        /// <summary>
        /// The number of moves that can be made per turn.
        /// A decimal speed inticates is takes many turns to preform an action, as they must build up to a turn
        /// EX: .5 will take two turns to make an action/move
        /// </summary>
        public double Speed { get; set; }

        public void Action();
    }

    /// <summary>
    /// For entities that can move, they still have the action function,
    /// but this should include movement.
    /// </summary>
    internal interface IMoveableEntity : IActionEntity
    {
        /// <summary>
        /// The basic code for managing movement in the level, checks for movements out of bounds or into occupied spaces
        /// </summary>
        /// <param name="input">A basic directional vector that signals the move EX: <0, 1></param>
        /// <returns>The New Position of the entity</returns>
        /// <exception cref="InvalidMoveException">Thrown when a move would move out of bounds or into an occupied space</exception>
        public Vector2 Move(Vector2 input)
        {
            //Console.WriteLine($"Current position is {this.Current_Space.position}");

            // Sets a test new position 
            Vector2 new_pos = this.Current_Space.position + input;

            //Console.WriteLine("New Position: " + new_pos);
            //Console.WriteLine("Entity at the new position: " + LevelManager.current_level.level[(int)new_pos.Y, (int)new_pos.X].entity);

            // Checks to see if the new position is outside the bounds of the current level
            // if so, it throws an InvalidMoveException, which should have a catch statement for any movement code.
            if (LevelManager.current_level.GetDirectionInBounds(this.Current_Space, input) == new Vector2(0, 0))
            {
                throw new InvalidMoveException("That Move Moves Out of Bounds");
            }

            // Makes sure the new spot doesnt have an entity already there.
            if (LevelManager.current_level.level[(int)new_pos.Y, (int)new_pos.X].entity != null)
            {
                throw new InvalidMoveException("That space is already occupied");
            }

            // Moves the entity indicator
            LevelManager.current_level.level[(int)this.Current_Space.position.Y, (int)this.Current_Space.position.X].entity = null; // Removes the entity from the old space
            LevelManager.current_level.level[(int)new_pos.Y, (int)new_pos.X].entity = this; // Adds the entity to the new space

            //Console.WriteLine("Position on new space: " + LevelManager.current_level.level[(int)new_pos.Y, (int)new_pos.X].position);

            this.Current_Space = LevelManager.current_level.level[(int)new_pos.Y, (int)new_pos.X]; // Sets the entities current space to the new space.

            // Only concern with delaying and updating if the entity is visable.
            if (this.Current_Space.is_visable)
            {
                // Re - displays the level to dimonstrate the move
                LevelManager.current_level.RedisplayLevel();

                Thread.Sleep(200);
            }

            return new_pos; // Returns the new position.
        }
    }

    /// <summary>
    /// This interface is for enemies that can attack, since they dont neccesarily have to move
    /// </summary>
    internal interface IAttackEntity : IActionEntity
    {
        public int Strength { get; set; }
        public float Base_Range { get; set; }

        // The weapon used by the attacker
        public Weapon Weapon { get; set; }

        // Gets all Health Entities in a given list of game spaces.
        public List<IHealthEntity> GetAllEntitiesInSpaces(List<GameSpace> spaces)
        {
            // Gets all effected spaces
            List<GameSpace> affected_spaces = spaces;

            // sorts out all empty spaces 
            List<IHealthEntity> affected_entities = [];

            foreach (GameSpace g in affected_spaces)
            {
                if (g.entity != null)
                {
                    if (g.entity is IHealthEntity entity)
                    {
                        if (g.entity is IPlayerInteractableEntity interactable_entity && Name != "Player")
                        {
                            continue;
                        }
                        affected_entities.Add(entity);
                    }
                }
            }

            // And finally return the result.
            return affected_entities;
        }

        /// <summary>
        /// Takes health away from each effected entity based on the attackers damage
        /// </summary>
        public void AttackEntitiesInRange(Vector2 attack_direction)
        {
            // Checks to see if you can even attack with your weapon
            if (this.Weapon.strength_requirement > this.Strength) { LevelManager.BottomTextDisplay("you are not string enough to use this weapon"); return; }

            List<GameSpace> spaces = LevelManager.current_level.GetSpacesInRange(this.Current_Space, this.Base_Range, attack_direction, this.Weapon.range_instructions);

            // Signals the attack by changing those spaces borders
            foreach (GameSpace g in spaces)
            {
                g.ChangeBorder("<", ">");
            }

            List<IHealthEntity> targeted_entities = GetAllEntitiesInSpaces(spaces);

            string text_display = $"{this.Name} attacked ";

            // A variable used to track if there are any attacks entites.
            bool display_text = false;

            foreach (IHealthEntity e in targeted_entities)
            {
                e.ChangeHealth(e, -(int)(this.Strength * this.Weapon.damage_modifier));
                text_display += $"{e.Name}, ";

                display_text = true;
            }

            text_display = text_display.Remove(text_display.Length - 2, 2);
            text_display += $" for {(int)(this.Strength * this.Weapon.damage_modifier)} damage";
            text_display = display_text ? text_display : "";
            LevelManager.BottomTextDisplay(text_display);

            // Resets the level
            LevelManager.current_level.RedisplayLevel();

            // waits to let the graphic be shown
            Thread.Sleep(200);

            // Changes the borders back
            foreach (GameSpace g in spaces)
            {
                //Console.WriteLine($"Changing space {g.position}");
                g.ChangeBorder();
            }
        }
    }

    internal interface IEnemyEntity : IAttackEntity, IMoveableEntity, IHealthEntity 
    {

        // A float used to determine the range at which the enemy detetcs the player and starts moving.
        public float Player_detection_range { get; }

        // The amount fo EXP awarded to the player for defeating the enemy
        public int EXP_reward { get; }

        /// <summary>
        /// Will be used for the enemy AI to detect if the player is in range
        /// </summary>
        /// <returns>True if the player is in range</returns>
        public bool IsPlayerInRange(float range, RangeInstructions range_instructions)
        {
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

            // Gets all health entities in range
            List<IHealthEntity> entities_in_range = GetAllEntitiesInSpaces(LevelManager.current_level.GetSpacesInRange(this.Current_Space, range, direction_towards_player, range_instructions));

            foreach (IHealthEntity entity in entities_in_range)
            {
                if (entity.Name == "Player")
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>
    /// I needed every item to be able to be in the same list and then have these two pieces of info and a function to print stuff out. 
    /// </summary>
    internal interface IItem
    {
        public string Name { get; }
        public string Description { get; }
        public string GetInfo();
    }

    /// <summary>
    /// Shop items derive from the item interface, but they have a specialized function that is called when they are bought 
    /// </summary>
    internal interface IShopItem : IItem
    {
        // The cost of the item in gold
        public int Cost { get; set; }

        // The base cost of the items at level one
        public int Base_cost { get; set; }

        // The percentage of the price that is added to the base price each level_up
        public double Percentage_increase { get; set; }

        public void UpdateCost()
        {
            Cost = (int)(Base_cost + (Base_cost * Percentage_increase * LevelUpResources.Index));
        }

        /// <summary>
        /// Called when the item is bought, It removes the cost from the player gold stores and then activates the effects
        /// </summary>
        public void BuyItem()
        {
            LevelManager.player.gold -= Cost;
            ItemEffect();
        }

        /// <summary>
        /// What the item Actually does when it is bought.
        /// </summary>
        public void ItemEffect();
    }
}
