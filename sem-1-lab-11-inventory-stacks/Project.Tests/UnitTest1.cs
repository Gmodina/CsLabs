namespace Project.Tests;

using NUnit.Framework;
using sem_1_lab_11_inventory_stacks;

// ═══════════════════════════════════════════════════════════════════
// Item
// ═══════════════════════════════════════════════════════════════════

[TestFixture]
public class ItemTests
{
    [Test]
    public void Item_StoresTypeAndMaxAmount()
    {
        var item = new Item("Stone", 999);

        Assert.Multiple(() =>
        {
            Assert.That(item.Type, Is.EqualTo("Stone"));
            Assert.That(item.MaxAmount, Is.EqualTo(999));
        });
    }

    [Test]
    public void Equality_SameTypeDifferentInstances_ReturnsTrue()
    {
        var a = new Item("Stone", 999);
        var b = new Item("Stone", 999);

        Assert.That(a == b, Is.True);
    }

    [Test]
    public void Equality_SameTypeButDifferentMaxAmount_ReturnsTrue()
    {
        // Текущая реализация сравнивает только Type, MaxAmount игнорируется.
        var a = new Item("Stone", 999);
        var b = new Item("Stone", 500);

        Assert.That(a == b, Is.True);
    }

    [Test]
    public void Inequality_DifferentTypes_ReturnsTrue()
    {
        var a = new Item("Stone", 999);
        var b = new Item("Torch", 99);

        Assert.Multiple(() =>
        {
            Assert.That(a != b, Is.True);
            Assert.That(a == b, Is.False);
        });
    }

    [Test]
    public void Equality_IsReflexive()
    {
        var item = new Item("Stone", 999);
        Assert.That(item == item, Is.True);
    }
}

// ═══════════════════════════════════════════════════════════════════
// ItemStack
// ═══════════════════════════════════════════════════════════════════

[TestFixture]
public class ItemStackTests
{
    private static readonly Item Stone     = new("Stone", 999);
    private static readonly Item Torch     = new("Torch", 99);
    private static readonly Item IronIngot = new("Iron Ingot", 999);

    // ─────────── Конструктор и ToString ───────────

    [Test]
    public void Constructor_SetsTypeAndAmount()
    {
        var stack = new ItemStack(Stone, 25);

        Assert.Multiple(() =>
        {
            Assert.That(stack.Type, Is.SameAs(Stone));
            Assert.That(stack.Amount, Is.EqualTo(25));
        });
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(42)]
    [TestCase(999)]
    public void Constructor_AcceptsVariousAmounts(int amount)
    {
        Assert.That(new ItemStack(Stone, amount).Amount, Is.EqualTo(amount));
    }

    [Test]
    public void ToString_ReturnsFormattedString()
    {
        Assert.That(new ItemStack(Stone, 25).ToString(), Is.EqualTo("Stone: 25"));
    }

    // ─────────── operator + (возвращает ОДНУ стопку) ───────────

    [Test]
    public void Addition_NoOverflow_ReturnsSingleStack()
    {
        ItemStack result = new ItemStack(Stone, 25) + new ItemStack(Stone, 40);

        Assert.Multiple(() =>
        {
            Assert.That(result.Type.Type, Is.EqualTo("Stone"));
            Assert.That(result.Amount, Is.EqualTo(65));
        });
    }

    [Test]
    public void Addition_ExactlyMaxAmount_IsAllowed()
    {
        var result = new ItemStack(Stone, 500) + new ItemStack(Stone, 499);
        Assert.That(result.Amount, Is.EqualTo(Stone.MaxAmount));
    }

    [Test]
    public void Addition_ZeroAmounts_ReturnsZeroStack()
    {
        var result = new ItemStack(Stone, 0) + new ItemStack(Stone, 0);
        Assert.That(result.Amount, Is.EqualTo(0));
    }

    [Test]
    public void Addition_DifferentInstancesOfSameType_Succeeds()
    {
        // value-equality на Item.== объединяет разные экземпляры с одинаковым Type.
        var a = new ItemStack(new Item("Stone", 999), 10);
        var b = new ItemStack(new Item("Stone", 999), 20);

        var result = a + b;
        Assert.That(result.Amount, Is.EqualTo(30));
    }

    [Test]
    public void Addition_Overflow_Throws()
    {
        var a = new ItemStack(Stone, 700);
        var b = new ItemStack(Stone, 500);

        var ex = Assert.Throws<OverflowException>(() => { _ = a + b; });
        Assert.That(ex!.Message, Does.Contain("999"));
    }

    [Test]
    public void Addition_SmallMaxAmount_Overflow_Throws()
    {
        // Torch: max 99
        var a = new ItemStack(Torch, 60);
        var b = new ItemStack(Torch, 60);

        Assert.Throws<OverflowException>(() => { _ = a + b; });
    }

    [Test]
    public void Addition_DifferentTypes_Throws()
    {
        var a = new ItemStack(Stone, 10);
        var b = new ItemStack(Torch, 10);

        var ex = Assert.Throws<ArgumentException>(() => { _ = a + b; });
        Assert.That(ex!.Message, Does.Contain("same type"));
    }

    // ─────────── SplitWithOverflow (public) ───────────

    [Test]
    public void SplitWithOverflow_ReturnsFullAndRemainderStacks()
    {
        var a = new ItemStack(Stone, 700);
        var b = new ItemStack(Stone, 500);

        var result = ItemStack.SplitWithOverflow(a, b, Stone.MaxAmount);

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Length.EqualTo(2));
            Assert.That(result[0].Amount, Is.EqualTo(999));
            Assert.That(result[1].Amount, Is.EqualTo(201));
            Assert.That(result[0].Type.Type, Is.EqualTo("Stone"));
            Assert.That(result[1].Type.Type, Is.EqualTo("Stone"));
        });
    }

    [Test]
    public void SplitWithOverflow_SmallMaxAmount_UsesTorchMax()
    {
        var a = new ItemStack(Torch, 60);
        var b = new ItemStack(Torch, 60);

        var result = ItemStack.SplitWithOverflow(a, b, Torch.MaxAmount);

        Assert.Multiple(() =>
        {
            Assert.That(result[0].Amount, Is.EqualTo(99));
            Assert.That(result[1].Amount, Is.EqualTo(21));
        });
    }

    [Test]
    public void SplitWithOverflow_ExcessEqualsOneFullStack_LeavesFullPlusFull()
    {
        // a=999, b=999, max=999 → [999, 999]
        var a = new ItemStack(Stone, 999);
        var b = new ItemStack(Stone, 999);

        var result = ItemStack.SplitWithOverflow(a, b, Stone.MaxAmount);

        Assert.Multiple(() =>
        {
            Assert.That(result[0].Amount, Is.EqualTo(999));
            Assert.That(result[1].Amount, Is.EqualTo(999));
        });
    }

    [Test]
    public void SplitWithOverflow_TotalIsPreserved()
    {
        var a = new ItemStack(Stone, 700);
        var b = new ItemStack(Stone, 500);

        var result = ItemStack.SplitWithOverflow(a, b, Stone.MaxAmount);

        Assert.That(result.Sum(s => s.Amount), Is.EqualTo(a.Amount + b.Amount));
    }

    // ─────────── SplitBy ───────────

    [Test]
    public void SplitBy_EvenSplit_ReturnsEqualStacks()
    {
        var parts = new ItemStack(Stone, 100).SplitBy(4);
        Assert.That(parts, Has.Length.EqualTo(4));
        Assert.That(parts, Has.All.Matches<ItemStack>(p => p.Amount == 25));
    }

    [Test]
    public void SplitBy_UnevenSplit_DistributesRemainderToFirstStacks()
    {
        // 10 / 3 → 4, 3, 3
        var parts = new ItemStack(Torch, 10).SplitBy(3);

        Assert.That(parts.Select(p => p.Amount), Is.EqualTo(new[] { 4, 3, 3 }));
    }

    [Test]
    public void SplitBy_RemainderTwoOfFour_PutsRemainderInFirstStack()
    {
        var parts = new ItemStack(Stone, 10).SplitBy(4);
        Assert.That(parts.Select(p => p.Amount), Is.EqualTo(new[] { 4, 2, 2, 2 }));
    }

    [Test]
    public void SplitBy_SingleSplit_ReturnsSameAmount()
    {
        var parts = new ItemStack(Stone, 42).SplitBy(1);

        Assert.That(parts, Has.Length.EqualTo(1));
        Assert.That(parts[0].Amount, Is.EqualTo(42));
    }

    // 2 / 5 → 2, 0, 0, 0, 0
    [Test]
    public void SplitBy_MorePartsThanItems_PutsEverythingInFirstStack()
    {
        var parts = new ItemStack(Stone, 2).SplitBy(5);
        Assert.That(parts.Select(p => p.Amount), Is.EqualTo(new[] { 2, 0, 0, 0, 0 }));
    }

    [Test]
    public void SplitBy_PreservesTypeInEachPart()
    {
        var parts = new ItemStack(IronIngot, 90).SplitBy(3);

        Assert.That(parts, Has.All.Matches<ItemStack>(p => p.Type.Type == "Iron Ingot"));
    }

    [Test]
    public void SplitBy_TotalAmountIsPreserved()
    {
        var parts = new ItemStack(Stone, 137).SplitBy(7);
        Assert.That(parts.Sum(p => p.Amount), Is.EqualTo(137));
    }

    [Test]
    public void SplitBy_ZeroSplits_Throws()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new ItemStack(Stone, 10).SplitBy(0));
        Assert.That(ex!.ParamName, Is.EqualTo("numberOfSplits"));
    }

    [Test]
    public void SplitBy_NegativeSplits_Throws()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new ItemStack(Stone, 10).SplitBy(-1));
        Assert.That(ex!.ParamName, Is.EqualTo("numberOfSplits"));
    }

    // ─────────── Операторы сравнения ───────────

    [Test]
    public void LessThan_SameType_ComparesAmount()
    {
        var a = new ItemStack(Stone, 10);
        var b = new ItemStack(Stone, 20);

        Assert.Multiple(() =>
        {
            Assert.That(a < b, Is.True);
            Assert.That(b < a, Is.False);
            Assert.That(a < a, Is.False);
        });
    }

    [Test]
    public void GreaterThan_SameType_ComparesAmount()
    {
        var a = new ItemStack(Stone, 30);
        var b = new ItemStack(Stone, 20);

        Assert.Multiple(() =>
        {
            Assert.That(a > b, Is.True);
            Assert.That(b > a, Is.False);
            Assert.That(a > a, Is.False);
        });
    }

    [Test]
    public void LessOrEqualAndGreaterOrEqual_Work()
    {
        var a = new ItemStack(Stone, 10);
        var b = new ItemStack(Stone, 10);
        var c = new ItemStack(Stone, 20);

        Assert.Multiple(() =>
        {
            Assert.That(a <= b, Is.True);
            Assert.That(a >= b, Is.True);
            Assert.That(a <= c, Is.True);
            Assert.That(c >= a, Is.True);
            Assert.That(c <= a, Is.False);
            Assert.That(a >= c, Is.False);
        });
    }

    [Test]
    public void Equality_SameTypeSameAmount_ReturnsTrue()
    {
        var a = new ItemStack(Stone, 10);
        var b = new ItemStack(Stone, 10);

        Assert.Multiple(() =>
        {
            Assert.That(a == b, Is.True);
            Assert.That(a != b, Is.False);
        });
    }

    [Test]
    public void Equality_SameTypeDifferentAmount_ReturnsFalse()
    {
        var a = new ItemStack(Stone, 10);
        var b = new ItemStack(Stone, 11);

        Assert.Multiple(() =>
        {
            Assert.That(a == b, Is.False);
            Assert.That(a != b, Is.True);
        });
    }

    [Test]
    public void Comparison_WithDistinctItemInstances_SameType_Works()
    {
        var a = new ItemStack(new Item("Stone", 999), 10);
        var b = new ItemStack(new Item("Stone", 999), 10);

        Assert.Multiple(() =>
        {
            Assert.That(a == b, Is.True);
            Assert.That(a <= b, Is.True);
            Assert.That(a >= b, Is.True);
        });
    }

    [Test]
    public void Comparison_DifferentTypes_Throws()
    {
        var a = new ItemStack(Stone, 10);
        var b = new ItemStack(Torch, 10);

        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentException>(() => { _ = a <  b; });
            Assert.Throws<ArgumentException>(() => { _ = a >  b; });
            Assert.Throws<ArgumentException>(() => { _ = a <= b; });
            Assert.Throws<ArgumentException>(() => { _ = a >= b; });
            Assert.Throws<ArgumentException>(() => { _ = a == b; });
            Assert.Throws<ArgumentException>(() => { _ = a != b; });
        });
    }
}