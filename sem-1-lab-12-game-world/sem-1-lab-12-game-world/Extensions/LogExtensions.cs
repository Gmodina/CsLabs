using System.Text;

namespace sem_1_lab_12_game_world;

public static class LogExtensions
{
    extension(StringBuilder builder)
    {
        public StringBuilder AppendGameEvent(int currentStep, int x, int y, string interactResult, int health)
        {
            return builder.AppendLine($"Ход {currentStep} | ({x},{y}) | {interactResult}. Здоровье: {health}");
        }
    }
}