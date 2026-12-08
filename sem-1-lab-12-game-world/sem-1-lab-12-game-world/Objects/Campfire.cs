namespace sem_1_lab_12_game_world;

public class Campfire (int x, int y) : GameObject (x,y)
{
    public override char MapSymbol { get; protected set; } = 'F';

    public override string Interact(Player player)
    {
        var oldHealth = player.Health;
        player.Heal(5);
        var newHealth = player.Health;
        return $"Получил исцеление на костре: {newHealth - oldHealth}";
    }
}