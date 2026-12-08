namespace sem_1_lab_12_game_world;

public class Wall (int x, int y) : GameObject (x, y)
{
    public override char MapSymbol { get; protected set; } = '#';

    public override string Interact(Player player)
    {
        return "Упёрся в стену!";
    }
    
    public override string ToString()
    {
        return "Wall";
    }
}