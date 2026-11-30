using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of the sum of the frozen days: a player who skips them must end with the same hope as one who plays them.</summary>
public class FrozenDaysPlanTests
{
    private FrozenDaysPlan plan;

    [SetUp]
    public void CreatePlan()
    {
        plan = ScriptableObject.CreateInstance<FrozenDaysPlan>();
    }

    [TearDown]
    public void DestroyPlan()
    {
        Object.DestroyImmediate(plan);
    }

    [Test]
    public void AnEmptyPlanChangesNothing()
    {
        Assert.AreEqual(0, plan.TotalHopeChange());
    }

    [Test]
    public void TheTotalAddsWhatHappensByItselfAndWhatTheActionGives()
    {
        plan.days.Add(new FrozenDay { hopeChangeByItself = -5 });
        plan.days.Add(new FrozenDay { hopeChangeFromAction = 5 });
        plan.days.Add(new FrozenDay { hopeChangeByItself = -2, hopeChangeFromAction = 7 });

        Assert.AreEqual(5, plan.TotalHopeChange());
    }

    [Test]
    public void TheDaysOfTheDesignTakeTheHopeFrom15To30()
    {
        // The five days of the design document: laughter (-5), three trays (+5 each), and the bracelet (+5).
        plan.days.Add(new FrozenDay { hopeChangeByItself = -5 });
        for (int tray = 0; tray < 3; tray++)
        {
            plan.days.Add(new FrozenDay { hopeChangeFromAction = 5 });
        }
        plan.days.Add(new FrozenDay { hopeChangeFromAction = 5 });

        Assert.AreEqual(30, 15 + plan.TotalHopeChange());
    }
}
