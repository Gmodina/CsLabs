namespace Project.Tests;

using System;
using System.IO;
using System.Text;
using GameReplay;
using NUnit.Framework;
using sem_1_lab_12_game_world;


[TestFixture]
[NonParallelizable]
public sealed class GameWorldTests
{
    private string _oldCwd = null!;
    private string _tempDir = null!;

    [SetUp]
    public void SetUp()
    {
        _oldCwd = Directory.GetCurrentDirectory();
        _tempDir = Path.Combine(Path.GetTempPath(), "sem12-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
        Directory.SetCurrentDirectory(_tempDir);
    }

    [TearDown]
    public void TearDown()
    {
        Directory.SetCurrentDirectory(_oldCwd);

        try
        {
            Directory.Delete(_tempDir, recursive: true);
        }
        catch
        {
            // ignore cleanup errors
        }
    }

    private static GameSession CreateSession(string worldText, string scenarioText)
    {
        File.WriteAllText("world.txt", worldText);
        File.WriteAllText("interactions.txt", scenarioText);
        return new GameSession("interactions.txt", "world.txt");
    }

    [Test]
    public void Player_StartsAtThirty_AndClampsDamageAndHealing()
    {
        var player = new Player(0, 0);

        Assert.That(player.Health, Is.EqualTo(30));

        player.TakeDamage(10);
        Assert.That(player.Health, Is.EqualTo(20));

        player.TakeDamage(100);
        Assert.That(player.Health, Is.EqualTo(0));

        player.Heal(5);
        Assert.That(player.Health, Is.EqualTo(5));

        player.Heal(100);
        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void GameObject_Api_IsAbstract()
    {
        Type type = typeof(GameObject);

        Assert.That(type.IsAbstract, Is.True);

        var interact = type.GetMethod("Interact");
        Assert.That(interact, Is.Not.Null);
        Assert.That(interact!.IsAbstract, Is.True);

        var mapSymbol = type.GetProperty("MapSymbol");
        Assert.That(mapSymbol, Is.Not.Null);
        Assert.That(mapSymbol!.GetMethod, Is.Not.Null);
    }

    [Test]
    public void Monster_DamagesThroughBaseGameObject()
    {
        var player = new Player(0, 0);
        GameObject monster = new Monster(1, 0);

        string result = monster.Interact(player);

        Assert.That(player.Health, Is.EqualTo(20));
        Assert.That(result, Is.Not.Empty);
    }

    [Test]
    public void Campfire_HealsUpToFive_AndClampsToThirty()
    {
        var player = new Player(0, 0);
        player.TakeDamage(25); // 5 HP

        GameObject campfire = new Campfire(0, 0);

        campfire.Interact(player);
        Assert.That(player.Health, Is.EqualTo(10));

        player.Heal(100); // 30 HP

        campfire.Interact(player);
        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Chest_OpensOnce_AndChangesMapSymbol()
    {
        var player = new Player(0, 0);
        var chest = new Chest(1, 1);
        GameObject obj = chest;

        string first = obj.Interact(player);

        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
        Assert.That(first, Does.Contain("открыт"));

        string second = obj.Interact(player);

        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
        Assert.That(second, Does.Contain("уже"));
    }

    [Test]
    public void Chest_State_IsIndependentPerInstance()
    {
        var player = new Player(0, 0);

        var firstChest = new Chest(0, 0);
        var secondChest = new Chest(1, 0);

        firstChest.Interact(player);

        Assert.That(firstChest.MapSymbol, Is.EqualTo('c'));
        Assert.That(secondChest.MapSymbol, Is.EqualTo('C'));
    }

    [Test]
    public void Trap_DamagesOnlyOnce()
    {
        var player = new Player(0, 0);
        var trap = new Trap(1, 1);
        GameObject obj = trap;

        string first = obj.Interact(player);

        Assert.That(player.Health, Is.EqualTo(15));
        Assert.That(trap.MapSymbol, Is.EqualTo('t'));

        string second = obj.Interact(player);

        Assert.That(player.Health, Is.EqualTo(15));
        Assert.That(second, Does.Contain("уже"));
    }

    [Test]
    public void AppendGameEvent_Extension_FormatsEntry()
    {
        var sb = new StringBuilder();

        sb.AppendGameEvent(3, 4, 5, "результат", 17);

        string text = sb.ToString();

        Assert.That(text, Does.Contain("Ход 3"));
        Assert.That(text, Does.Contain("(4,5)"));
        Assert.That(text, Does.Contain("результат"));
        Assert.That(text, Does.Contain("Здоровье: 17"));
    }

    [Test]
    public void World_Load_FillsMapAndPlayer()
    {
        File.WriteAllText("world.txt", "4|2\nP.M.\n..C.\n");

        World.Load("world.txt");

        Assert.Multiple(() =>
        {
            Assert.That(World.Width, Is.EqualTo(4));
            Assert.That(World.Height, Is.EqualTo(2));
            Assert.That(World.Player.X, Is.EqualTo(0));
            Assert.That(World.Player.Y, Is.EqualTo(0));

            Assert.That(World.FindAt(2, 0), Is.InstanceOf<Monster>());
            Assert.That(World.FindAt(2, 1), Is.InstanceOf<Chest>());

            Assert.That(World.FindAt(1, 0), Is.Null); // пустая клетка
            Assert.That(World.FindAt(0, 0), Is.Null); // клетка игрока
            Assert.That(World.FindAt(99, 99), Is.Null);
            Assert.That(World.FindAt(-1, 0), Is.Null);
        });
    }

    [Test]
    public void World_Load_RegistersTrapSymbol()
    {
        File.WriteAllText("world.txt", "2|1\nPT\n");

        World.Load("world.txt");

        Assert.That(World.FindAt(1, 0), Is.InstanceOf<Trap>());
    }

    [Test]
    public void GameSession_Implements_IReplaySession()
    {
        var session = CreateSession("3|1\nP..\n", "1|0\n");

        Assert.That(session, Is.InstanceOf<IReplaySession>());
    }

    [Test]
    public void GameSession_InitialFrame_HasZeroSteps_NullTarget_EmptyLog()
    {
        var session = CreateSession("3|1\nP..\n", "1|0\n2|0\n");

        ReplayFrame frame = session.GetFrame();

        Assert.Multiple(() =>
        {
            Assert.That(frame.CompletedSteps, Is.EqualTo(0));
            Assert.That(frame.TotalSteps, Is.EqualTo(2));
            Assert.That(frame.Health, Is.EqualTo(30));
            Assert.That(frame.LastTarget, Is.Null); // ВАЖНО: сейчас падает
            Assert.That(frame.LogText, Is.Empty);
            Assert.That(frame.MapRows, Is.EqualTo(new[] { "P.." }));
        });
    }

    [Test]
    public void GetFrame_CanBeCalledRepeatedly_BetweenSteps()
    {
        var session = CreateSession("3|1\nP..\n", "1|0\n");

        ReplayFrame first = session.GetFrame();
        ReplayFrame second = session.GetFrame();

        Assert.That(second.CompletedSteps, Is.EqualTo(first.CompletedSteps));
        Assert.That(second.Health, Is.EqualTo(first.Health));
        Assert.That(second.LastTarget, Is.EqualTo(first.LastTarget));
        Assert.That(second.LogText, Is.EqualTo(first.LogText));
        Assert.That(second.MapRows, Is.EqualTo(first.MapRows));

        session.Step();

        ReplayFrame afterStep = session.GetFrame();

        Assert.That(afterStep.CompletedSteps, Is.EqualTo(1));
        Assert.That(afterStep.LastTarget, Is.EqualTo(new ReplayCell(1, 0)));
    }

    [Test]
    public void Step_OnEmptyCell_IncrementsStep_SetsLastTarget_AndLogs()
    {
        var session = CreateSession("3|1\nP..\n", "1|0\n2|0\n");

        session.Step();

        ReplayFrame frame = session.GetFrame();

        Assert.Multiple(() =>
        {
            Assert.That(frame.CompletedSteps, Is.EqualTo(1));
            Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(1, 0)));
            Assert.That(frame.Health, Is.EqualTo(30));
            Assert.That(frame.LogText, Does.Contain("Ход 1"));
            Assert.That(frame.LogText, Does.Contain("(1,0)"));
            Assert.That(frame.LogText, Does.Contain("Здоровье: 30"));
        });
    }

    [Test]
    public void Step_OutOfBounds_DoesNotThrow_SetsLastTarget_AndLogsNoObject()
    {
        var session = CreateSession("3|1\nP..\n", "99|99\n");

        Assert.DoesNotThrow(() => session.Step());

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.CompletedSteps, Is.EqualTo(1));
        Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(99, 99)));
        Assert.That(frame.Health, Is.EqualTo(30));
        Assert.That(frame.LogText, Does.Contain("(99,99)"));
    }

    [Test]
    public void Step_OnWall_DoesNotDamage()
    {
        var session = CreateSession("3|1\nP#.\n", "1|0\n");

        session.Step();

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.Health, Is.EqualTo(30));
        Assert.That(frame.CompletedSteps, Is.EqualTo(1));
        Assert.That(frame.LogText, Does.Contain("Объект для взаимодействия отсутствует"));
    }

    [Test]
    public void Step_OnPlayerCell_LogsNoObject()
    {
        var session = CreateSession("3|1\nP..\n", "0|0\n");

        session.Step();

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.Health, Is.EqualTo(30));
        Assert.That(frame.CompletedSteps, Is.EqualTo(1));
        Assert.That(frame.LogText, Does.Contain("(0,0)"));
        Assert.That(frame.LogText, Does.Contain("Объект для взаимодействия отсутствует"));
    }

    [Test]
    public void Step_OnMonster_DamagesAndLogsNewHealth()
    {
        var session = CreateSession("3|1\nPM.\n", "1|0\n");

        session.Step();

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.Health, Is.EqualTo(20));
        Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(1, 0)));
        Assert.That(frame.LogText, Does.Contain("Здоровье: 20"));
    }

    [Test]
    public void Step_OnCampfire_HealsAndClamps()
    {
        var session = CreateSession("4|1\nPMF.\n", "1|0\n2|0\n2|0\n");

        session.Step(); // monster: 20
        session.Step(); // campfire: 25

        Assert.That(session.GetFrame().Health, Is.EqualTo(25));

        session.Step(); // campfire: 30

        Assert.That(session.GetFrame().Health, Is.EqualTo(30));
    }

    [Test]
    public void Scenario_ContinuesAtZeroHealth_AndCampfireCanHeal()
    {
        var session = CreateSession(
            "4|1\nPMF.\n",
            "1|0\n1|0\n1|0\n1|0\n2|0\n");

        for (int i = 0; i < 4; i++)
        {
            session.Step();
        }

        Assert.That(session.GetFrame().Health, Is.EqualTo(0));

        session.Step(); // campfire

        Assert.That(session.GetFrame().Health, Is.EqualTo(5));
    }

    [Test]
    public void Step_OnChest_OpensOnce_AndMapRowsReflectSymbol()
    {
        var session = CreateSession("4|1\nP..C\n", "3|0\n3|0\n");

        session.Step();

        ReplayFrame first = session.GetFrame();

        Assert.That(first.MapRows[0], Is.EqualTo("P..c"));
        Assert.That(first.LogText, Does.Contain("открыт"));

        session.Step();

        ReplayFrame second = session.GetFrame();

        Assert.That(second.MapRows[0], Is.EqualTo("P..c"));
        Assert.That(second.LogText, Does.Contain("уже"));
    }

    [Test]
    public void LastStep_AppendsFinalHealthLine()
    {
        var session = CreateSession("3|1\nPM.\n", "1|0\n");

        session.Step();

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.LogText, Does.Contain("Итоговое здоровье (20)"));
    }

    [Test]
    public void Step_AfterCompletion_DoesNotChangeState_AndSavesLog()
    {
        var session = CreateSession("3|1\nP..\n", "1|0\n2|0\n");

        session.Step();
        session.Step();

        ReplayFrame frame = session.GetFrame();
        string log = frame.LogText;

        Assert.That(frame.CompletedSteps, Is.EqualTo(2));
        Assert.That(File.Exists("game.log"), Is.True);
        Assert.That(File.ReadAllText("game.log"), Is.EqualTo(log));
        Assert.That(log, Does.Contain("Итоговое здоровье"));

        session.Step(); // повторный вызов после завершения

        ReplayFrame afterRepeat = session.GetFrame();

        Assert.That(afterRepeat.CompletedSteps, Is.EqualTo(2));
        Assert.That(afterRepeat.LogText, Is.EqualTo(log));
        Assert.That(File.ReadAllText("game.log"), Is.EqualTo(log));
    }

    [Test]
    public void AfterCompletion_LastTargetRemainsLastStepTarget()
    {
        var session = CreateSession("3|1\nP..\n", "1|0\n2|0\n");

        session.Step();
        session.Step();

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.CompletedSteps, Is.EqualTo(2));
        Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(2, 0)));
    }
}