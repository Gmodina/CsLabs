namespace sem_1_lab_12_game_world;

public class Monster (int x, int y) : GameObject (x,y)
{
    public override char MapSymbol { get; protected set; } = 'M';
    
    public override string Interact(Player player)
    {
        player.TakeDamage(10);
        return "Получено 10 урона от монстра!";
    }
    
    public override string ToString()
    {
        return "Monster";
    }
}