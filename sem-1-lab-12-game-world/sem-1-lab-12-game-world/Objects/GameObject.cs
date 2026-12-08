namespace sem_1_lab_12_game_world;

public abstract class GameObject(int x, int y)
{
    public int X { get; protected set; } = x;
    public int Y { get; protected set; } = y;
    public abstract char MapSymbol { get; protected set; } 
    
    
    public abstract string Interact(Player player);
}