namespace sem_1_lab_12_game_world;

public class Campfire (int x, int y) : GameObject (x,y)
{
    public override char MapSymbol { get; protected set; } = 'F';

    public override string Interact(Player player)
    {
        player.Heal(5);
        return "Получил исцеление на костре: 5";
    }

    public override string ToString()
    {
        return "Campfire";
    }
}