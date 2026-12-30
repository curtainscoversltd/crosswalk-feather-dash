using UnityEngine;

/// <summary>
/// The colour table of a night crossing: brushed black asphalt, gold kerb light, and the
/// two colours a traffic signal speaks in - amber while it charges, green when the lane is
/// open.
///
/// The palette is DARK, and that one fact decides how text works here. The whole app shares
/// ONE font material carrying ONE outline, and that outline is the near-black base below -
/// so every word in this game is LIGHT and reads against it. There is deliberately no dark
/// text colour in this file: a graphite caption on a near-black outline is a smudge no
/// backing can rescue, and the way never to ship one is not to have the colour.
///
/// Measured against the outline (WCAG, computed from the sRGB values below):
/// Cream 17.1:1, LightGold 13.9:1, Gold 9.3:1, Amber 9.4:1, Green 8.4:1, Sand 9.2:1,
/// Muted 5.7:1. Base, Surface, Raised and Warm are FILLS and never sit under a glyph.
///
/// That also means the primary key is a DARK plate with a gold rim and a gold caption, not
/// a gold plate with a dark caption - the second one would put a dark glyph on a dark
/// outline, which the runtime contrast guard would then repaint white over gold.
/// </summary>
public static class CfdPalette
{
    /// <summary>Night asphalt. The base every screen is built on, and the font outline.</summary>
    public static Color Base { get; } = new Color(0.043137f, 0.043137f, 0.058824f, 1f);

    /// <summary>Card and sheet fill.</summary>
    public static Color Surface { get; } = new Color(0.078431f, 0.078431f, 0.094118f, 1f);

    /// <summary>A raised surface: a reel cell, a chip, the face of a key.</summary>
    public static Color Raised { get; } = new Color(0.109804f, 0.109804f, 0.141176f, 1f);

    /// <summary>Asphalt with the kerb light on it - the warm surface under anything the
    /// gold rim is meant to pick out.</summary>
    public static Color Warm { get; } = new Color(0.117647f, 0.101961f, 0.078431f, 1f);

    // -- the accents ----------------------------------------------------------

    /// <summary>Kerb gold. Rims, the pay-line bars, the primary caption.</summary>
    public static Color Gold { get; } = new Color(0.831373f, 0.686275f, 0.215686f, 1f);

    /// <summary>The lit edge of the same gold: a highlight, a top rule, a won cell.</summary>
    public static Color LightGold { get; } = new Color(0.960784f, 0.843137f, 0.478431f, 1f);

    /// <summary>Signal amber. Charging, near missing, waiting.</summary>
    public static Color Amber { get; } = new Color(0.949020f, 0.639216f, 0.235294f, 1f);

    /// <summary>Signal green. The lane is open: armed, unlocked, claimed, done.</summary>
    public static Color Green { get; } = new Color(0.286275f, 0.752941f, 0.419608f, 1f);

    // -- the colours a glyph may be -------------------------------------------

    /// <summary>Headlight cream. Headings, values, any caption with nowhere else to go.</summary>
    public static Color Cream { get; } = new Color(0.949020f, 0.937255f, 0.901961f, 1f);

    /// <summary>Body copy on a surface.</summary>
    public static Color Sand { get; } = new Color(0.725490f, 0.698039f, 0.635294f, 1f);

    /// <summary>The quietest line that still reads: disclaimers, captions, notes.</summary>
    public static Color Muted { get; } = new Color(0.541176f, 0.541176f, 0.576471f, 1f);

    public static Color WithAlpha(Color source, float alpha)
    {
        return new Color(source.r, source.g, source.b, alpha);
    }

    public static Color Blend(Color from, Color to, float amount)
    {
        return Color.Lerp(from, to, Mathf.Clamp01(amount));
    }

    /// <summary>The colour of a face on the reels. Each of the five symbols carries its own
    /// tint on its cell plate and on its collection card, so the board is readable at a
    /// glance even before the drawn symbol is recognised.</summary>
    public static Color Face(int face)
    {
        if (face == 1)
        {
            return Sand;
        }

        if (face == 2)
        {
            return Amber;
        }

        if (face == 3)
        {
            return Gold;
        }

        if (face == CfdSymbols.Wild)
        {
            return LightGold;
        }

        return Muted;
    }

    /// <summary>The signal lane: amber while it fills, green once it is armed.</summary>
    public static Color Signal(bool armed)
    {
        if (armed)
        {
            return Green;
        }

        return Amber;
    }
}
