using GameSystems;
using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Principal;

// Changes to the first level

        // Set buffer size (width, height)
        Console.SetBufferSize(200, 300);

        // Set window size (width, height)
        Console.SetWindowSize(120, 60);

Console.SetWindowPosition(0, 0);


Menus.MainMenu();

// game loop
while (true)
{
    MainLoop();
}

void MainLoop()
{
    // Checks for player deaths
    if (LevelManager.player.Current_health <= 0)
    {
        // hail mary lets see if this works, (it did)
        // This fixes the dying at different levels not leading right problem.
        LevelManager.ChangeLevel(0);

        foreach (Level l in LevelManager.levels)
        {
            // clears both of the entity arrays before resetting because of the weird bug where entities spwan in.
            l.action_entities.Clear();
            l.disabled_entites.Clear();

            // and clears the shop items so they dont stack
            l.shop_items.Clear();
        }

        LevelManager.player.ResetCharacter();
        Menus.DeathScreen();
    }

    LevelManager.text_display = $"Health: {LevelManager.player.Current_health} / {LevelManager.player.Max_health}  Strength: {LevelManager.player.Strength}  Base Range: {LevelManager.player.Base_Range}  Speed: {LevelManager.player.Speed}  Level: {LevelUpResources.Index + 1}  EXP: {LevelManager.player.EXP} / {LevelUpResources.EXP_requirement}  Gold: {LevelManager.player.gold}";
    LevelManager.current_level.RedisplayLevel();
    PlayerActionStage();
    ActionEntityStage();
}  


// The step of the game where the player moves.
void PlayerActionStage()
{
    LevelManager.player.Action();
}

// The step of the game where all non player action entities make their action.
void ActionEntityStage()
{
    foreach (IActionEntity e in LevelManager.current_level.action_entities)
    {
        if (e.Enabled) // Only preform the entities action if it is enabled
        {
            e.Action();
        }
    }

    // Destroys all disabled entites and removes them from the disabled entities list.
    int start_length = LevelManager.current_level.disabled_entites.Count; // The length of the list before removing stuff
    for (int i = 0; i < start_length; i++)
    {
        // creates a reference to the entity, before removing it from the disabled entities list.
        // There was an error for a long time where (if there were two diabled entities) it would remove the one at index 1, then try to access one at
        // index two, which now didn't exist. So by now removing the last one first them going down the list, that should be fixed.
        IEntity e = LevelManager.current_level.disabled_entites[start_length - 1 - i];
        LevelManager.current_level.disabled_entites.Remove(e);
        e.DestroyEntity();
    }

}
