namespace sem_1_lab_11_inventory_stacks;

public static class Program
{
    public static void Main()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "stacks.txt");
        var lines = File.ReadAllLines(path);
        var stacks = new List<ItemStack>();
        foreach (var line in lines)
        {
            var properties = line.Split('|');
            var type = new Item(properties[0], 999);
            var amount = Convert.ToInt32(properties[1]);
            stacks.Add(new ItemStack(type, amount));
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Стопки:");
            for (int j = 0; j < stacks.Count; j++) Console.WriteLine($"  [{j}] {stacks[j]}");
            Console.WriteLine("add | combine i j | split i n | compare i j | exit");
            Console.Write("> ");
            var parts = (Console.ReadLine() ?? "").Split(' ');

            try
            {
                switch (parts[0])
                {
                    case "exit":
                        return;
                    case "add":
                    {
                        Console.Write("Type|amount: ");
                        var p = (Console.ReadLine() ?? "").Split('|');
                        stacks.Add(new ItemStack(new Item(p[0], 999), int.Parse(p[1])));
                        break;
                    }
                    case "combine":
                    {
                        var i = int.Parse(parts[1]);
                        var j = int.Parse(parts[2]);
                        var result = stacks[i] + stacks[j];
                        stacks.RemoveAt(Math.Max(i, j));
                        stacks.RemoveAt(Math.Min(i, j));
                        stacks.Insert(Math.Min(i, j), result);
                        break;
                    }
                    case "split":
                    {
                        var i = int.Parse(parts[1]);
                        var n = int.Parse(parts[2]);
                        var split = stacks[i].SplitBy(n);
                        stacks.RemoveAt(i);
                        stacks.InsertRange(i, split);
                        break;
                    }
                    case "compare":
                    {
                        var i = int.Parse(parts[1]);
                        var j = int.Parse(parts[2]);
                        Console.WriteLine($"{stacks[i]} vs {stacks[j]}: " +
                                          (stacks[i] == stacks[j] ? "equal" :
                                              stacks[i] < stacks[j] ? "less" : "greater"));
                        break;
                    }
                    default:
                        Console.WriteLine("Unknown command.");
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }
    }
}

public struct ItemStack
{
    public Item Type { get; }
    public int Amount { get; }

    public ItemStack(Item type, int amount)
    {
        if (amount < 0 || amount > type.MaxAmount)
            throw new ArgumentOutOfRangeException(nameof(amount), $"Amount must be between 0 and {type.MaxAmount}.");
        
        Type = type;
        Amount = amount;
    }

    public static ItemStack operator +(ItemStack a, ItemStack b)
    {
        if (a.Type!=b.Type) throw new ArgumentException("The items must be of the same type.");

        var type = a.Type;
        var maxAmount = type.MaxAmount;
        var summedAmount = a.Amount + b.Amount;
        
        return summedAmount > maxAmount ?
            throw new OverflowException($"Too big stack. Max is {maxAmount}.") : new ItemStack(type, summedAmount);
    }

    public ItemStack[] SplitBy(int numberOfSplits)
    {
        if (numberOfSplits <= 0)
            throw new ArgumentOutOfRangeException(nameof(numberOfSplits), "numberOfSplits must be greater than zero.");
        
        var item = this;
        var items = new ItemStack[numberOfSplits];
        var baseAmount = item.Amount / numberOfSplits;
        int remainder = item.Amount % numberOfSplits;
        
        for (int i = 0; i < numberOfSplits; i++)
        {
            var amount = baseAmount + (i == 0 ? remainder : 0);
            items[i] = new ItemStack(item.Type, amount);
        }

        return items;
    }

    public static ItemStack[] SplitWithOverflow(ItemStack a, ItemStack b, int maxAmount)
    {
        var stacks = new ItemStack[2];
        
        int secondStackAmount = a.Amount + b.Amount - maxAmount;
        stacks[0] = new ItemStack(a.Type, maxAmount);
        stacks[1] = new ItemStack(a.Type, secondStackAmount);
       
        return stacks;
    }

    public static bool operator <(ItemStack a, ItemStack b)  => CompareAmounts(a, b) < 0;
    public static bool operator >(ItemStack a, ItemStack b)  => CompareAmounts(a, b) > 0;
    public static bool operator ==(ItemStack a, ItemStack b) => CompareAmounts(a, b) == 0;
    public static bool operator !=(ItemStack a, ItemStack b) => CompareAmounts(a, b) != 0;
    public static bool operator <=(ItemStack a, ItemStack b) => CompareAmounts(a, b) <= 0;
    public static bool operator >=(ItemStack a, ItemStack b) => CompareAmounts(a, b) >= 0;
    
    private static int CompareAmounts(ItemStack a, ItemStack b)
    {
        if (a.Type != b.Type) throw new ArgumentException("The items must be of the same type.");
        return a.Amount.CompareTo(b.Amount);
    }

    public override string ToString()
    {
        return $"{Type.Type}: {Amount}";
    }
}

public class Item(string type, int maxAmount)
{
    public readonly string Type = type;
    public readonly int MaxAmount = maxAmount;
    
    public static bool operator ==(Item a, Item b)
    {
        return a.Type == b.Type;
    }
    
    public static bool operator !=(Item a, Item b)
    {
        return !(a==b);
    }
}