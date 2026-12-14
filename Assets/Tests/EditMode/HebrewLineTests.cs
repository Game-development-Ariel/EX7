using NUnit.Framework;

/// <summary>
/// Tests of the Hebrew lines for the old Text: every Hebrew line comes out backwards, numbers and English words
/// inside it keep their order, and a text with no Hebrew is not changed.
/// The expected texts here look backwards on purpose. That is how the Text has to get them.
/// </summary>
public class HebrewLineTests
{
    [Test]
    public void AWordIsWrittenBackwards()
    {
        Assert.AreEqual("םולש", HebrewLine.ForScreen("שלום"));
    }

    [Test]
    public void ASentenceIsWrittenBackwardsWithItsSpaces()
    {
        Assert.AreEqual("לארשי עמש", HebrewLine.ForScreen("שמע ישראל"));
    }

    [Test]
    public void EveryLineIsTurnedByItselfAndTheLinesKeepTheirOrder()
    {
        Assert.AreEqual("גבא\nוהד", HebrewLine.ForScreen("אבג\nדהו"));
    }

    [Test]
    public void NumbersInsideHebrewKeepTheirDigitsInOrder()
    {
        Assert.AreEqual("14 קוספ 27 קרפ", HebrewLine.ForScreen("פרק 27 פסוק 14"));
    }

    [Test]
    public void AChapterAndVerseNumberStaysWhole()
    {
        Assert.AreEqual("27:14 םילהת", HebrewLine.ForScreen("תהלים 27:14"));
    }

    [Test]
    public void EnglishWordsInsideHebrewStayTogether()
    {
        Assert.AreEqual("ףוס ,Day 23 םוי", HebrewLine.ForScreen("יום Day 23, סוף"));
    }

    [Test]
    public void TheDotAtTheEndOfASentenceComesOutAtTheLeft()
    {
        Assert.AreEqual(".םולש", HebrewLine.ForScreen("שלום."));
    }

    [Test]
    public void QuoteMarksStayAroundTheWords()
    {
        Assert.AreEqual("\"םולש\"", HebrewLine.ForScreen("\"שלום\""));
    }

    [Test]
    public void AnApostropheStaysAfterItsLetter()
    {
        Assert.AreEqual("דחא 'ה", HebrewLine.ForScreen("ה' אחד"));
    }

    [Test]
    public void BracketsAreMirroredSoTheyStillCloseAroundTheWords()
    {
        Assert.AreEqual("(בא) ג", HebrewLine.ForScreen("ג (אב)"));
    }

    [Test]
    public void AnEmptyTextStaysEmpty()
    {
        Assert.AreEqual("", HebrewLine.ForScreen(""));
        Assert.AreEqual(null, HebrewLine.ForScreen(null));
    }

    [TestCase("Day 23.")]
    [TestCase("Not now. Someone is close.")]
    [TestCase("One (1) line.\nAnd a second line: 27:14")]
    public void ATextWithNoHebrewIsNotChanged(string english)
    {
        Assert.AreEqual(english, HebrewLine.ForScreen(english));
    }

    [Test]
    public void AnEnglishLineNextToAHebrewLineIsNotChanged()
    {
        Assert.AreEqual("The first meter.\nבא", HebrewLine.ForScreen("The first meter.\nאב"));
    }

    [TestCase("שלום", true)]
    [TestCase("Day 23 א", true)]
    [TestCase("Day 23.", false)]
    [TestCase("", false)]
    [TestCase(null, false)]
    public void OnlyATextWithHebrewLettersIsHebrew(string text, bool expected)
    {
        Assert.AreEqual(expected, HebrewLine.HasHebrew(text));
    }
}
