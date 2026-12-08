namespace sem_1_lab_12_game_world;

public class Chest (int x, int y) : GameObject (x,y)
{
    public bool _isOpen { get; private set; }
    public override char MapSymbol { get; protected set; } = 'C';

    public override string Interact(Player player)
    {
        if (_isOpen)
        {
            return "Этот сундук уже открыт!";
        }
        
        _isOpen = true;
        MapSymbol = 'c';
        return $"Сундук ({X},{Y}) открыт";
    }
    
    public override string ToString()
    {
        return "Chest";
    }
}