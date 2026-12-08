namespace sem_1_lab_12_game_world;

public class Trap (int x, int y) : GameObject (x,y)
{
    public override char MapSymbol { get; protected set; } = 'T';
    private bool _isTriggered = false;

    public override string Interact(Player player)
    {
        if (_isTriggered)
        {
            return "Ловушка уже сработала";
        }

        MapSymbol = 't';
        player.TakeDamage(15);
        return "Получил 15 урона от ловушки";
    }
    
    public override string ToString()
    {
        return "Trap";
    }
}