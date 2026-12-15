using System.Text;

/// <summary>
/// Turns a Hebrew text into the order of letters that Unity's old Text needs.
/// Hebrew is read from right to left, but the old Text always draws the letters from left to right.
/// So every Hebrew line is written here backwards: its first letter becomes the last one, at the right end.
/// Numbers and English words inside a Hebrew line keep their own order, because they are read from left to right.
/// A line with no Hebrew letters is not changed at all.
/// The texts must have their own line breaks, and no vowel points (niqqud): the Text can't wrap or place them.
/// </summary>
public static class HebrewLine
{
    private const char FirstHebrewLetter = 'א'; // Alef.
    private const char LastHebrewLetter = 'ת'; // Tav.
    private const char LineBreak = '\n';

    // A bracket that opens in a Hebrew line has to be drawn as the one that closes, and the other way around.
    private const string Brackets = "()[]{}";
    private const string MirroredBrackets = ")(][}{";

    /// <summary>True when the text has at least one Hebrew letter.</summary>
    public static bool HasHebrew(string text)
    {
        if (text == null)
        {
            return false;
        }
        foreach (char letter in text)
        {
            if (IsHebrew(letter))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>The text as it has to be given to the Text component. Every line is turned by itself.</summary>
    public static string ForScreen(string text)
    {
        if (!HasHebrew(text))
        {
            return text;
        }
        string[] lines = text.Split(LineBreak);
        for (int i = 0; i < lines.Length; i++)
        {
            if (HasHebrew(lines[i]))
            {
                lines[i] = Backwards(lines[i]);
            }
        }
        return string.Join(LineBreak.ToString(), lines);
    }

    /// <summary>
    /// Writes one Hebrew line backwards. It walks over the line from its start, and puts every piece in front of
    /// what was already written. A piece is one character, or a whole number or English phrase that stays as it is.
    /// </summary>
    private static string Backwards(string line)
    {
        var screen = new StringBuilder(line.Length);
        int i = 0;
        while (i < line.Length)
        {
            if (IsLeftToRight(line[i]))
            {
                int end = EndOfLeftToRightPart(line, i);
                screen.Insert(0, line.Substring(i, end - i));
                i = end;
            }
            else
            {
                screen.Insert(0, Mirrored(line[i]));
                i++;
            }
        }
        return screen.ToString();
    }

    /// <summary>
    /// A left-to-right part starts at an English letter or a digit, and goes on until the last English letter or digit
    /// before the next Hebrew letter. So "27:14" and "Day 23" stay whole, with the signs and spaces inside them.
    /// Returns the place right after the part.
    /// </summary>
    private static int EndOfLeftToRightPart(string line, int start)
    {
        int last = start;
        for (int i = start + 1; i < line.Length && !IsHebrew(line[i]); i++)
        {
            if (IsLeftToRight(line[i]))
            {
                last = i;
            }
        }
        return last + 1;
    }

    private static bool IsHebrew(char letter)
    {
        return letter >= FirstHebrewLetter && letter <= LastHebrewLetter;
    }

    /// <summary>Digits and letters that are not Hebrew are read from left to right.</summary>
    private static bool IsLeftToRight(char letter)
    {
        return char.IsDigit(letter) || (char.IsLetter(letter) && !IsHebrew(letter));
    }

    private static char Mirrored(char sign)
    {
        int place = Brackets.IndexOf(sign);
        return place < 0 ? sign : MirroredBrackets[place];
    }
}
