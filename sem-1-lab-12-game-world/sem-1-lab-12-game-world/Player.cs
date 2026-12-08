namespace sem_1_lab_12_game_world;

public class Player(int x, int y)
{
    public int X { get; protected set; } = x;
    public int Y { get; protected set; } = y;
    public int Health { get; private set; } = 30;
    public readonly char MapSymbol = 'P';

    public void TakeDamage(int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "amount must be greater than or equal to 0");
        Health = Math.Max(Health - amount, 0);
    }

    public void Heal(int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "amount must be greater than 0");
        Health = Math.Min(Health + amount, 30);
    }
    
    public override string ToString()
    {
        return "Player";
    }
}