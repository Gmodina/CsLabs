namespace sem_1_lab_11_inventory_stacks;

public static class Program
{
    public static void Main()
    {
        var lines = File.ReadAllLines("stacks.txt");
        var itemsFromFile = new ItemStack[lines.Length];
        int i = 0;
        foreach (var line in lines)
        {
            var properties = line.Split('|');
            var type = new Item(properties[0], 999);
            var amount = Convert.ToInt32(properties[1]);
            var stack = new ItemStack(type, amount);
            itemsFromFile[i] = stack;
            i++;
        }

        foreach (var itemStack in itemsFromFile)
        {
            Console.WriteLine(itemStack.ToString());
        }
    }
}

public struct ItemStack
{
    public Item Type { get; }
    public int Amount { get; }

    public ItemStack(Item type, int amount)
    {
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
        int remainder = item.Amount % numberOfSplits;
        
        for (int i = 0; i < numberOfSplits; i++)
        {
            ItemStack splittedItem;
            if (i < remainder)
            {
                splittedItem = new ItemStack(item.Type, item.Amount / numberOfSplits + 1);
            }
            else
            {
                splittedItem = new ItemStack(item.Type, item.Amount / numberOfSplits);
            }

            items[i] = splittedItem;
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

    public static bool operator <(ItemStack a, ItemStack b)
    {
        return a.Type==b.Type ?
            a.Amount < b.Amount : throw new ArgumentException("The items must be of the same type.");
    }

    public static bool operator >(ItemStack a, ItemStack b)
    {
        return a.Type==b.Type ?
            a.Amount > b.Amount : throw new ArgumentException("The items must be of the same type.");
    }
    
    public static bool operator ==(ItemStack a, ItemStack b)
    {
        return a.Type==b.Type ?
            a.Amount == b.Amount : throw new ArgumentException("The items must be of the same type.");
    }
    
    public static bool operator !=(ItemStack a, ItemStack b)
    {
        return a.Type==b.Type ?
            a.Amount != b.Amount : throw new ArgumentException("The items must be of the same type.");
    }
    
    public static bool operator <=(ItemStack a, ItemStack b)
    {
        return a.Type==b.Type ?
            a.Amount <= b.Amount : throw new ArgumentException("The items must be of the same type.");
    }
    
    public static bool operator >=(ItemStack a, ItemStack b)
    {
        return a.Type==b.Type ?
            a.Amount >= b.Amount : throw new ArgumentException("The items must be of the same type.");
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
        return a.Type != b.Type;
    }
}