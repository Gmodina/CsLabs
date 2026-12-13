using System.Text;

namespace sem_1_lab_09_rpg_character;

public class Program
{
    public static void Main()
    {
        var sergey = new Player("Seryoga", 1000.0f);
        
        var line = File.ReadAllLines("character.txt")[0].Split('|');
        var aria = new Player(line[0], Enum.Parse<CharacterClass>(line[1]),
            (float)Convert.ToDouble(line[2]),
            Convert.ToUInt32(line[3]),
            (float)Convert.ToDouble(line[5]),
            Convert.ToUInt32(line[4]),
            Convert.ToInt32(line[6]),
            Convert.ToInt32(line[7]), 100);
        
        sergey.SpendGold(100);
        sergey.AddItem("Sword");
        sergey.AddItem("Sword");
        sergey.AddItem("Sword");
        sergey.AddItem("Sword");
        Console.WriteLine(sergey.StatsToString());
        
        Console.WriteLine(aria.StatsToString());
    }
}

public class Player
{
    public string Name { get; }
    public CharacterClass Class { get; private set; } = 0;
    public uint Level { get; private set; } = 1;
    public uint Xp { get; private set; }
    public float Health { get; private set; }
    public float MaxHealth { get; }
    public float Gold { get; private set; } = 100.0f;
    public int Power { get; private set; } = 1;
    public int Defense { get; private set; } = 1;
    public float Mana { get; private set; } = 100.0f;
    public float MaxMana { get; private set; } = 100.0f;
    private readonly List<string> _inventory = [];

    public Player(string name, float maxHealth)
    {
        if (name is " " or "" or null)
        {
            throw new ArgumentException("Value name can't be null");
        }
        if (maxHealth is < 0 or float.NaN)
        {
            throw new ArgumentException("Value maxHealth can't be negative or NaN");
        }
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
    }
    
    public Player(string name, CharacterClass cClass, float maxHealth, uint level, float gold,
        uint xp, int power, int defense, int mana): this(name, maxHealth)
    {
        if (gold is < 0 or float.NaN)
            throw new ArgumentException("Value gold can't be negative or NaN");
        
        Class = cClass;
        Health = maxHealth;
        Level = level;
        Gold = gold;
        Xp = xp;
        Power = power;
        Defense = defense;
        Mana = mana;
    }

    public void TakeDamage(float damage)
    {
        if (damage is < 0 or float.NaN)
        {
            throw new ArgumentException("Value can't be negative");
        }
        if (damage < Defense)
        {
            damage = Defense;
        }
        Health = Math.Clamp(Health - (damage - Defense), 0, MaxHealth);
    }

    public void RestoreHealth(float health)
    {
        if (health is < 0 or float.NaN)
        {
            throw new ArgumentException("Value can't be negative");
        }
        Health = Math.Clamp(health+Health, 0, MaxHealth);
    }

    public void AddXp(uint xp)
    {
        var newXp = (ulong)Xp + xp;
        
        double capDouble = Math.Pow(4, Level) + 100;
        ulong levelCap = double.IsInfinity(capDouble) || capDouble >= ulong.MaxValue
            ? ulong.MaxValue : (ulong)capDouble;

        var newLevel = (ulong)Level;
        var xpAfter = newXp;

        if (xpAfter >= levelCap)
        {
            xpAfter -= levelCap;
            if (newLevel == uint.MaxValue) throw new InvalidOperationException("Level overflow");
            newLevel++;
        }

        if (xpAfter > uint.MaxValue) throw new InvalidOperationException("Xp overflow");

        Xp = (uint)xpAfter;
        Level = (uint)newLevel;
    }

    public void AddGold(int gold)
    {
        if (gold < 0)
        {
            throw new ArgumentException("Value can't be negative");
        }
        Gold += gold;
    }

    public void SpendGold(int gold)
    {
        if (gold < 0)
        {
            throw new ArgumentException("Value can't be negative");
        }
        var newGold = Gold - gold;
        if (newGold < 0)
        {
            throw new InvalidOperationException("You can't spend gold more than you have");
        }
        Gold = newGold;
    }

    public void ChangePower(int power)
    {
        Power = Math.Max(Power + power, -100);
    }
    
    public void ChangeDefense(int defense)
    {
        Defense = Math.Max(Defense + defense, Convert.ToInt32(-MaxHealth));
    }

    public void ChangeClass(CharacterClass newClass) => Class = newClass;
    
    public void SpendMana(float mana)
    {
        if (mana is < 0 or float.NaN)
        {
            throw new ArgumentException("Value can't be negative");
        }
        Mana = Math.Max(Mana - mana, 0);
    }

    public void RestoreMana(float mana)
    {
        if (mana is < 0 or float.NaN)
        {
            throw new ArgumentException("Value can't be negative");
        }
        Mana = Math.Min(mana+Mana, MaxMana);
    }

    public void ChangeMaxMana(float maxMana)
    {
        MaxMana = Math.Max(maxMana, 0);
    }

    public void AddItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new InvalidOperationException("Value item can't be null");
        }
        _inventory.Add(item);
    }

    public void RemoveItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new InvalidOperationException("Value item can't be null");
        }

        if (!_inventory.Remove(item))
        {
            throw new InvalidOperationException($"Item {item} doesn't exist");
        }
    }
    
    public string StatsToString()
    {
        StringBuilder sb = new ();
        sb.AppendLine($"Name: {Name}");
        sb.AppendLine($"Class: {Class}");
        sb.AppendLine($"Health: {Health}");
        sb.AppendLine($"MaxHealth: {MaxHealth}");
        sb.AppendLine($"Gold: {Gold}");
        sb.AppendLine($"Mana: {Mana}");
        sb.AppendLine($"Max Mana: {MaxMana}");
        sb.AppendLine($"Xp: {Xp}");
        sb.AppendLine($"Level: {Level}");
        sb.AppendLine($"Power: {Power}");
        sb.AppendLine($"Defense: {Defense}");
        sb.AppendLine($"Inventory: ");
        _inventory.ForEach(x => sb.AppendLine(x));
        return sb.ToString();
    }
}

public enum CharacterClass
{
    Warrior,
    Ranger,
    Mage,
    Summoner
}