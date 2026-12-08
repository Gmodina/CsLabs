namespace sem_1_lab_12_game_world;

using System;
using GameReplay;

internal static class Program
{
    private static void Main()
    {
        ReplayScreen.Run(new GameSession("interactions.txt","world.txt"));
    }
}



