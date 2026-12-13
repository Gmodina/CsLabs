using sem_1_lab_09_rpg_character;

namespace Project.Tests;

[TestFixture]
public class PlayerTests
{
    // ---------- Конструкторы ----------

    [Test]
    public void Constructor_ValidArguments_SetsProperties()
    {
        var player = new Player("Seryoga", 1000f);

        Assert.That(player.Name, Is.EqualTo("Seryoga"));
        Assert.That(player.MaxHealth, Is.EqualTo(1000f));
        Assert.That(player.Health, Is.EqualTo(1000f));
        Assert.That(player.Gold, Is.EqualTo(100f));
        Assert.That(player.Power, Is.EqualTo(1));
        Assert.That(player.Defense, Is.EqualTo(1));
        Assert.That(player.Mana, Is.EqualTo(100f));
        Assert.That(player.MaxMana, Is.EqualTo(100f));
        Assert.That(player.Level, Is.EqualTo(1u));
        Assert.That(player.Xp, Is.EqualTo(0u));
        Assert.That(player.Class, Is.EqualTo(CharacterClass.Warrior));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    public void Constructor_InvalidName_ThrowsArgumentException(string? name)
    {
        Assert.Throws<ArgumentException>(() => new Player(name!, 100f));
    }

    [Test]
    public void Constructor_NegativeMaxHealth_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Player("Test", -1f));
    }

    [Test]
    public void FullConstructor_SetsAllProperties()
    {
        var player = new Player("Aria", CharacterClass.Mage, 500f, 3u, 250f, 42u, 10, 5, 75);

        Assert.That(player.Name, Is.EqualTo("Aria"));
        Assert.That(player.Class, Is.EqualTo(CharacterClass.Mage));
        Assert.That(player.MaxHealth, Is.EqualTo(500f));
        Assert.That(player.Health, Is.EqualTo(500f));
        Assert.That(player.Level, Is.EqualTo(3u));
        Assert.That(player.Gold, Is.EqualTo(250f));
        Assert.That(player.Xp, Is.EqualTo(42u));
        Assert.That(player.Power, Is.EqualTo(10));
        Assert.That(player.Defense, Is.EqualTo(5));
        Assert.That(player.Mana, Is.EqualTo(75f));
        // MaxMana в этом конструкторе не задаётся — остаётся дефолтным
        Assert.That(player.MaxMana, Is.EqualTo(100f));
    }

    [Test]
    public void FullConstructor_NegativeMaxHealth_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Player("Aria", CharacterClass.Mage, -1f, 1u, 10f, 0u, 1, 1, 100));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    public void FullConstructor_InvalidName_ThrowsArgumentException(string? name)
    {
        Assert.Throws<ArgumentException>(() =>
            new Player(name!, CharacterClass.Mage, 100f, 1u, 10f, 0u, 1, 1, 100));
    }

    // ---------- TakeDamage / RestoreHealth ----------

    [Test]
    public void TakeDamage_ReducesHealthByDamageMinusDefense()
    {
        var player = new Player("Test", 1000f);

        player.TakeDamage(100f);

        Assert.That(player.Health, Is.EqualTo(901f)); // 1000 - (100 - 1)
    }

    [Test]
    public void TakeDamage_ClampsHealthToZero()
    {
        var player = new Player("Test", 1000f);

        player.TakeDamage(2000f);

        Assert.That(player.Health, Is.EqualTo(0f));
    }

    [Test]
    public void TakeDamage_NegativeDamage_ThrowsArgumentException()
    {
        var player = new Player("Test", 100f);
        Assert.Throws<ArgumentException>(() => player.TakeDamage(-1f));
    }

    [Test]
    public void RestoreHealth_IncreasesHealth()
    {
        var player = new Player("Test", 1000f);
        player.TakeDamage(500f); // 1000 - 499 = 501

        player.RestoreHealth(250f);

        Assert.That(player.Health, Is.EqualTo(751f));
    }

    [Test]
    public void RestoreHealth_ClampsToMaxHealth()
    {
        var player = new Player("Test", 1000f);
        player.TakeDamage(500f);

        player.RestoreHealth(2000f);

        Assert.That(player.Health, Is.EqualTo(1000f));
    }

    [Test]
    public void RestoreHealth_NegativeHealth_ThrowsArgumentException()
    {
        var player = new Player("Test", 100f);
        Assert.Throws<ArgumentException>(() => player.RestoreHealth(-1f));
    }

    // ---------- AddXp ----------

    [Test]
    public void AddXp_IncreasesXpWithoutLevelUp()
    {
        var player = new Player("Test", 100f);

        player.AddXp(50);

        Assert.That(player.Xp, Is.EqualTo(50u));
        Assert.That(player.Level, Is.EqualTo(1u));
    }

    [Test]
    public void AddXp_EnoughForLevelUp_IncreasesLevelAndResetsXp()
    {
        var player = new Player("Test", 100f);
        // levelCap для Level=1: 4^1 + 100 = 104

        player.AddXp(104);

        Assert.That(player.Level, Is.EqualTo(2u));
        Assert.That(player.Xp, Is.EqualTo(0u));
    }

    [Test]
    public void AddXp_MoreThanLevelCap_LevelsUpOnlyOnce()
    {
        var player = new Player("Test", 100f);

        player.AddXp(500);

        Assert.That(player.Level, Is.EqualTo(2u));
        Assert.That(player.Xp, Is.EqualTo(396u)); // 500 - 104
    }

    [Test]
    public void AddXp_FromFullConstructor_AccumulatesFromExistingXp()
    {
        // Проверяем, что используется поле Xp, а не параметр
        var player = new Player("Test", CharacterClass.Warrior, 100f, 1u, 10f, 100u, 1, 1, 100);

        player.AddXp(10); // 100 + 10 = 110 >= 104 → level up

        Assert.That(player.Level, Is.EqualTo(2u));
        Assert.That(player.Xp, Is.EqualTo(6u)); // 110 - 104
    }

    // ---------- Gold ----------

    [Test]
    public void AddGold_IncreasesGold()
    {
        var player = new Player("Test", 100f);

        player.AddGold(50);

        Assert.That(player.Gold, Is.EqualTo(150f));
    }

    [Test]
    public void AddGold_NegativeGold_ThrowsArgumentException()
    {
        var player = new Player("Test", 100f);
        Assert.Throws<ArgumentException>(() => player.AddGold(-1));
    }

    [Test]
    public void SpendGold_ReducesGold()
    {
        var player = new Player("Test", 100f);

        player.SpendGold(40);

        Assert.That(player.Gold, Is.EqualTo(60f));
    }

    [Test]
    public void SpendGold_ExactAmount_ZeroesGold()
    {
        var player = new Player("Test", 100f);

        player.SpendGold(100);

        Assert.That(player.Gold, Is.EqualTo(0f));
    }

    [Test]
    public void SpendGold_MoreThanHave_ThrowsInvalidOperationException()
    {
        var player = new Player("Test", 100f);

        Assert.Throws<InvalidOperationException>(() => player.SpendGold(1000));
        Assert.That(player.Gold, Is.EqualTo(100f)); // состояние не изменилось
    }

    [Test]
    public void SpendGold_NegativeGold_ThrowsArgumentException()
    {
        var player = new Player("Test", 100f);
        Assert.Throws<ArgumentException>(() => player.SpendGold(-1));
    }

    // ---------- Power / Defense / Class ----------

    [Test]
    public void ChangePower_IncreasesPower()
    {
        var player = new Player("Test", 100f);

        player.ChangePower(10);

        Assert.That(player.Power, Is.EqualTo(11));
    }

    [Test]
    public void ChangePower_ClampsToMinus100()
    {
        var player = new Player("Test", 100f);

        player.ChangePower(-200);

        Assert.That(player.Power, Is.EqualTo(-100));
    }

    [Test]
    public void ChangeDefense_IncreasesDefense()
    {
        var player = new Player("Test", 100f);

        player.ChangeDefense(5);

        Assert.That(player.Defense, Is.EqualTo(6));
    }

    [Test]
    public void ChangeDefense_ClampsToMinusMaxHealth()
    {
        var player = new Player("Test", 100f);

        player.ChangeDefense(-200);

        Assert.That(player.Defense, Is.EqualTo(-100));
    }

    [Test]
    public void ChangeClass_SetsNewClass()
    {
        var player = new Player("Test", 100f);

        player.ChangeClass(CharacterClass.Mage);

        Assert.That(player.Class, Is.EqualTo(CharacterClass.Mage));
    }

    // ---------- Mana ----------

    [Test]
    public void SpendMana_ReducesMana()
    {
        var player = new Player("Test", 100f);

        player.SpendMana(30f);

        Assert.That(player.Mana, Is.EqualTo(70f));
    }

    [Test]
    public void SpendMana_ClampsToZero()
    {
        var player = new Player("Test", 100f);

        player.SpendMana(1000f);

        Assert.That(player.Mana, Is.EqualTo(0f));
    }

    [Test]
    public void SpendMana_NegativeMana_ThrowsArgumentException()
    {
        var player = new Player("Test", 100f);
        Assert.Throws<ArgumentException>(() => player.SpendMana(-1f));
    }

    [Test]
    public void RestoreMana_IncreasesMana()
    {
        var player = new Player("Test", 100f);
        player.SpendMana(50f);

        player.RestoreMana(30f);

        Assert.That(player.Mana, Is.EqualTo(80f));
    }

    [Test]
    public void RestoreMana_ClampsToMaxMana()
    {
        var player = new Player("Test", 100f);
        player.SpendMana(50f);

        player.RestoreMana(1000f);

        Assert.That(player.Mana, Is.EqualTo(100f));
    }

    [Test]
    public void RestoreMana_NegativeMana_ThrowsArgumentException()
    {
        var player = new Player("Test", 100f);
        Assert.Throws<ArgumentException>(() => player.RestoreMana(-1f));
    }

    [Test]
    public void ChangeMaxMana_SetsMaxMana()
    {
        var player = new Player("Test", 100f);

        player.ChangeMaxMana(50f);

        Assert.That(player.MaxMana, Is.EqualTo(50f));
    }

    [Test]
    public void ChangeMaxMana_NegativeValue_ClampsToZero()
    {
        var player = new Player("Test", 100f);

        player.ChangeMaxMana(-10f);

        Assert.That(player.MaxMana, Is.EqualTo(0f));
    }

    // ---------- Inventory (проверяем через StatsToString) ----------

    [Test]
    public void AddItem_AddsItemToInventory()
    {
        var player = new Player("Test", 100f);

        player.AddItem("Sword");

        Assert.That(player.StatsToString(), Does.Contain("Sword"));
    }

    [Test]
    public void AddItem_MultipleTimes_KeepsDuplicates()
    {
        var player = new Player("Test", 100f);
        player.AddItem("Sword");
        player.AddItem("Sword");

        var stats = player.StatsToString();
        var count = stats.Split("Sword").Length - 1;
        Assert.That(count, Is.EqualTo(2));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    public void AddItem_InvalidItem_ThrowsInvalidOperationException(string? item)
    {
        var player = new Player("Test", 100f);
        Assert.Throws<InvalidOperationException>(() => player.AddItem(item!));
    }

    [Test]
    public void RemoveItem_RemovesExistingItem()
    {
        var player = new Player("Test", 100f);
        player.AddItem("Sword");

        player.RemoveItem("Sword");

        Assert.That(player.StatsToString(), Does.Not.Contain("Sword"));
    }

    [Test]
    public void RemoveItem_NotExistingItem_ThrowsInvalidOperationException()
    {
        var player = new Player("Test", 100f);

        Assert.Throws<InvalidOperationException>(() => player.RemoveItem("Axe"));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    public void RemoveItem_InvalidItem_ThrowsInvalidOperationException(string? item)
    {
        var player = new Player("Test", 100f);
        Assert.Throws<InvalidOperationException>(() => player.RemoveItem(item!));
    }

    // ---------- StatsToString ----------

    [Test]
    public void StatsToString_ReturnsAllStats()
    {
        var player = new Player("Seryoga", 1000f);
        player.AddItem("Sword");

        var output = player.StatsToString();

        Assert.That(output, Does.Contain("Name: Seryoga"));
        Assert.That(output, Does.Contain("Class: Warrior"));
        Assert.That(output, Does.Contain("Health: 1000"));
        Assert.That(output, Does.Contain("MaxHealth: 1000"));
        Assert.That(output, Does.Contain("Gold: 100"));
        Assert.That(output, Does.Contain("Mana: 100"));
        Assert.That(output, Does.Contain("Max Mana: 100"));
        Assert.That(output, Does.Contain("Xp: 0"));
        Assert.That(output, Does.Contain("Level: 1"));
        Assert.That(output, Does.Contain("Power: 1"));
        Assert.That(output, Does.Contain("Defense: 1"));
        Assert.That(output, Does.Contain("Inventory:"));
        Assert.That(output, Does.Contain("Sword"));
    }

    [Test]
    public void StatsToString_WithFullConstructorPlayer_FormatsCorrectly()
    {
        var player = new Player("Aria", CharacterClass.Mage, 500f, 3u, 250f, 42u, 10, 5, 75);

        var output = player.StatsToString();

        Assert.That(output, Does.Contain("Name: Aria"));
        Assert.That(output, Does.Contain("Class: Mage"));
        Assert.That(output, Does.Contain("Health: 500"));
        Assert.That(output, Does.Contain("MaxHealth: 500"));
        Assert.That(output, Does.Contain("Gold: 250"));
        Assert.That(output, Does.Contain("Level: 3"));
        Assert.That(output, Does.Contain("Xp: 42"));
        Assert.That(output, Does.Contain("Power: 10"));
        Assert.That(output, Does.Contain("Defense: 5"));
        Assert.That(output, Does.Contain("Mana: 75"));
    }
    
    // ── Новые проверки ──

    [Test]
    public void Constructor_NaNMaxHealth_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Player("Test", float.NaN));
    }

    [Test]
    public void RestoreHealth_NaN_ThrowsArgumentException()
    {
        var player = new Player("Test", 100f);
        Assert.Throws<ArgumentException>(() => player.RestoreHealth(float.NaN));
    }

    [Test]
    public void FullConstructor_NegativeGold_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Player("Aria", CharacterClass.Mage, 500f, 1u, -3f, 0u, 1, 1, 100));
    }

    [TestCase("  ")]
    [TestCase("\t")]
    public void AddItem_WhitespaceOnly_Throws(string item)
    {
        var player = new Player("Test", 100f);
        Assert.Throws<InvalidOperationException>(() => player.AddItem(item));
    }

    [Test]
    public void AddXp_AtMaxLevel_LevelIsPreserved()
    {
        var player = new Player("Test", CharacterClass.Warrior,
            maxHealth: 100f, level: uint.MaxValue, gold: 0f, xp: 0u,
            power: 1, defense: 1, mana: 100);

        player.AddXp(1000);

        Assert.That(player.Level, Is.EqualTo(uint.MaxValue));
    }

    [Test]
    public void AddXp_XpOverflow_ThrowsAndPreservesState()
    {
        var player = new Player("Test", CharacterClass.Warrior,
            maxHealth: 100f, level: 1u, gold: 0f, xp: uint.MaxValue,
            power: 1, defense: 1, mana: 100);

        Assert.Throws<InvalidOperationException>(() => player.AddXp(uint.MaxValue));
        Assert.That(player.Xp, Is.EqualTo(uint.MaxValue));
        Assert.That(player.Level, Is.EqualTo(1u));
    }
}