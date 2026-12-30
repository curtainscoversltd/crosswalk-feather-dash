using TMPro;
using UnityEngine;

/// <summary>
/// The one place a label in this game is configured: word wrap OFF so the engine never
/// decides where a line ends, breaks placed by hand in the string, autosize ALWAYS on, and
/// the minimum held at the readability floor.
///
/// The minimum is the size that actually ships, because autosize shrinks a line that does
/// not fit down to exactly it - a low minimum turns "too long" into "unreadable in
/// release". A line that will not fit at the floor gets a hand-placed break instead. This
/// holds for the credit counter and the session clock too: predictable layout is worth more
/// than the handful of frames an always-on autosize costs.
///
/// Nothing here reads fontMaterial. On a label whose first frame has not run that throws
/// rather than returning null, and it is not needed: the shared material carries a
/// near-black outline and every text colour in this project is light, so each one reads
/// against it without an instance of its own.
///
/// Every string the game shows is ASCII. The generated atlas carries nothing else, so a
/// middle dot, an arrow or a typographic star would arrive as an empty box.
/// </summary>
public static class CfdText
{
    public static void Apply(TextMeshProUGUI label, TMP_FontAsset font, float size, Color colour)
    {
        if (label == null)
        {
            return;
        }

        if (font != null)
        {
            label.font = font;
        }

        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.overflowMode = TextOverflowModes.Overflow;
        label.enableAutoSizing = true;
        label.fontSizeMin = CfdConfig.FontMin;
        label.fontSizeMax = Mathf.Max(CfdConfig.FontMin, size);
        label.fontSize = Mathf.Max(CfdConfig.FontMin, size);
        label.color = colour;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.richText = false;
    }

    public static void Set(TextMeshProUGUI label, string value)
    {
        if (label == null)
        {
            return;
        }

        label.text = value;
    }

    public static void Tint(TextMeshProUGUI label, Color colour)
    {
        if (label == null)
        {
            return;
        }

        label.color = colour;
    }

    public static void Align(TextMeshProUGUI label, TextAlignmentOptions alignment)
    {
        if (label == null)
        {
            return;
        }

        label.alignment = alignment;
    }

    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string Lines(string first, string second)
    {
        return first + CfdConfig.Br + second;
    }

    /// <summary>Parts of one line, joined by the single separator this app uses.</summary>
    public static string Join(string first, string second)
    {
        return first + CfdConfig.Sep + second;
    }

    public static string Join(string first, string second, string third)
    {
        return first + CfdConfig.Sep + second + CfdConfig.Sep + third;
    }

    /// <summary>A count against a total, the way every meter and ladder says it.</summary>
    public static string OutOf(int value, int total)
    {
        return value.ToString() + " / " + total.ToString();
    }

    /// <summary>
    /// Credits, in the format the player chose.
    ///
    /// FULL groups the thousands with a comma; COMPACT writes anything over nine hundred
    /// and ninety-nine as thousands with one decimal. Both are built by hand rather than by
    /// a culture-aware format call: a device whose locale uses a comma for the decimal
    /// point would otherwise print 1,2 where the paytable says 1.2.
    /// </summary>
    public static string Credits(int value, bool compact)
    {
        if (compact && value >= 1000)
        {
            int whole = value / 1000;
            int tenth = (value % 1000) / 100;
            return whole.ToString() + "." + tenth.ToString() + "K";
        }

        return Grouped(value);
    }

    private static string Grouped(int value)
    {
        bool negative = value < 0;
        int left = negative ? -value : value;
        string digits = left.ToString();
        string grouped = "";
        int counted = 0;
        for (int i = digits.Length - 1; i >= 0; i--)
        {
            grouped = digits[i] + grouped;
            counted = counted + 1;
            if (counted % 3 == 0 && i > 0)
            {
                grouped = "," + grouped;
            }
        }

        if (negative)
        {
            return "-" + grouped;
        }

        return grouped;
    }

    /// <summary>A payout row of the paytable, as the collection sheet prints it.</summary>
    public static string Pays(int multiplier)
    {
        return "x" + multiplier.ToString();
    }

    /// <summary>A win, written the way the last-win strip and the cards say it.</summary>
    public static string Plus(int credits, bool compact)
    {
        return "+" + Credits(credits, compact);
    }

    /// <summary>A clock in minutes and seconds, zero padded by hand.</summary>
    public static string Clock(int seconds)
    {
        int minutes = seconds / 60;
        int rest = seconds % 60;
        return Pad(minutes) + ":" + Pad(rest);
    }

    private static string Pad(int value)
    {
        if (value < 10)
        {
            return "0" + value.ToString();
        }

        return value.ToString();
    }
}
