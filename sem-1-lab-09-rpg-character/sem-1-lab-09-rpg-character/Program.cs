using System.Text;

namespace sem_1_lab_09_rpg_character;

public class Program
{
    public static void Main()
    {
        var sergey = new Player("Seryoga", 1000.0f);
        
        var line = File.ReadAllLines("character.txt")[0].Split('|');
        var aria = new Player(line[0], CharacterClass.Mage, (float)Convert.ToDouble(line[2]),
            Convert.ToUInt32(line[3]), (float)Convert.ToDouble(line[4]), Convert.ToUInt32(line[5]),
            Convert.ToInt32(line[6]), Convert.ToInt32(line[7]), 100);
        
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
        if (maxHealth < 0)
        {
            throw new ArgumentException("Value maxHealth can't be negative");
        }
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
    }
    
    public Player(string name, CharacterClass cClass, float maxHealth, uint level, float gold, uint xp, int power, int defense, int mana)
    {
        if (name is " " or "" or null)
        {
            throw new ArgumentException("Value name can't be null");
        }
        if (maxHealth < 0)
        {
            throw new ArgumentException("Value maxHealth can't be negative");
        }
        Name = name;
        Class = cClass;
        MaxHealth = maxHealth;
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
        if (health < 0)
        {
            throw new ArgumentException("Value can't be negative");
        }
        Health = Math.Clamp(health+Health, 0, MaxHealth);
    }

    public void AddXp(uint xp)
    {
        Xp += xp;
        uint levelCap = (uint)Math.Pow(4, Level) + 100;
        if (Xp >= levelCap)
        {
            Xp -= levelCap;
            Level++;
        }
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

    public void ChangeClass(CharacterClass newClass)
    {
        Class = newClass;
    }
    
    public void SpendMana(float mana)
    {
        if (mana < 0)
        {
            throw new ArgumentException("Value can't be negative");
        }
        Mana = Math.Max(Mana - mana, 0);
    }

    public void RestoreMana(float mana)
    {
        if (mana < 0)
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
        if (item is " " or "" or null)
        {
            throw new InvalidOperationException("Value item can't be null");
        }
        _inventory.Add(item);
    }

    public void RemoveItem(string item)
    {
        if (item is " " or "" or null)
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