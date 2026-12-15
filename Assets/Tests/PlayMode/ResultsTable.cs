using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// The results of one experiment: a row for every run. It writes them as a table to a text file in the folder
/// "PlaytestResults" next to Assets (not inside it, so Unity does not import it), and also to the test log.
/// </summary>
public class ResultsTable
{
    private const string FolderName = "PlaytestResults";
    private const string FileEnding = ".md";

    // The battery is a part from 0 to 1, so it is written with two digits after the point.
    private const string BatteryFormat = "0.00";

    private const string Header =
        "| level | bot | numbers | run | won | day lost | seconds | catches | lowest hope | hope at end | hope ran out | prayers | tasks | meters dug | power cuts | cell warnings | lamp seconds | battery left | dark dig seconds |";

    private const string HeaderLine =
        "|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|";

    private readonly string name;
    private readonly List<RunResult> rows = new List<RunResult>();

    /// <summary>The name is the name of the file, without the ending.</summary>
    public ResultsTable(string name)
    {
        this.name = name;
    }

    public IReadOnlyList<RunResult> Rows => rows;

    public void Add(RunResult row)
    {
        rows.Add(row);
    }

    /// <summary>Writes the table to the file and to the log. Returns the path of the file.</summary>
    public string Write()
    {
        string text = Text();
        string folder = Path.Combine(Path.GetDirectoryName(Application.dataPath), FolderName);
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, name + FileEnding);
        File.WriteAllText(path, text);
        Debug.Log("Results of " + name + " (also in " + path + ")\n" + text);
        return path;
    }

    private string Text()
    {
        var text = new StringBuilder();
        text.AppendLine(Header);
        text.AppendLine(HeaderLine);
        foreach (RunResult row in rows)
        {
            text.AppendLine(Line(row));
        }
        return text.ToString();
    }

    private static string Line(RunResult row)
    {
        string[] cells =
        {
            row.Level,
            row.Bot,
            row.Tuning,
            Whole(row.Seed),
            YesNo(row.Won),
            YesNo(row.DayLost),
            Rounded(row.Seconds),
            Whole(row.Catches),
            Whole(row.LowestHope),
            Whole(row.HopeAtEnd),
            Whole(row.TimesHopeRanOut),
            Whole(row.Prayers),
            Whole(row.TasksDone),
            Whole(row.MetersDug),
            Whole(row.PowerCuts),
            Whole(row.CellCheckWarnings),
            Rounded(row.LampSeconds),
            row.BatteryLeft.ToString(BatteryFormat, CultureInfo.InvariantCulture),
            Rounded(row.DarkDigSeconds),
        };
        return "| " + string.Join(" | ", cells) + " |";
    }

    private static string YesNo(bool value)
    {
        return value ? "yes" : "no";
    }

    private static string Whole(int value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }

    private static string Rounded(float value)
    {
        return Mathf.RoundToInt(value).ToString(CultureInfo.InvariantCulture);
    }
}
