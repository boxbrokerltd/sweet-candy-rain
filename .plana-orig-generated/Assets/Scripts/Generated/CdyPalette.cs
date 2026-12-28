using UnityEngine;

/// <summary>
/// Pastel confectionery: cream and blush surfaces, a blossom pink that carries every call to
/// action, and five drop hues that are told apart by SHAPE as much as by colour.
///
/// Every colour meant for TEXT here is DARK, and that is a constraint rather than a taste.
/// The whole app shares ONE font material carrying ONE outline, and this project's outline is
/// CREAM - so a light glyph is painted over by its own outline and collapses into a smudge.
/// Plates are therefore pale and captions are plum, never the other way round. The five bright
/// drop hues fill tiles and pips; the five DEEP variants beside them are the only versions of
/// those colours that are ever allowed to become words.
/// </summary>
public static class CdyPalette
{
    /// <summary>The page ground, under every backdrop.</summary>
    public static Color Cream { get; } = new Color(1f, 0.941176f, 0.960784f, 1f);

    /// <summary>A card or sheet body.</summary>
    public static Color Surface { get; } = new Color(1f, 1f, 1f, 1f);

    /// <summary>A strip, a row, a recessed band.</summary>
    public static Color SurfaceAlt { get; } = new Color(0.972549f, 0.909804f, 0.941176f, 1f);

    /// <summary>A well, a pressed face, a gutter.</summary>
    public static Color SurfaceDeep { get; } = new Color(1f, 0.878431f, 0.921569f, 1f);

    /// <summary>Blossom pink: the primary plate, the meter fill, the live rim.</summary>
    public static Color Blossom { get; } = new Color(1f, 0.411765f, 0.705882f, 1f);

    /// <summary>A lighter blossom for the top of a primary plate.</summary>
    public static Color BlossomLight { get; } = new Color(1f, 0.560784f, 0.752941f, 1f);

    /// <summary>The deep end of the call-to-action gradient and the rim around it.</summary>
    public static Color BlossomDeep { get; } = new Color(1f, 0.301961f, 0.552941f, 1f);

    /// <summary>Orchid: the second accent - map vines, the meter tail, the daily badge.</summary>
    public static Color Orchid { get; } = new Color(0.607843f, 0.349020f, 0.713726f, 1f);

    /// <summary>Syrup amber: the sticky overlay and everything that explains it.</summary>
    public static Color Syrup { get; } = new Color(1f, 0.690196f, 0.227451f, 1f);

    /// <summary>Dark plum: headings, captions, numbers - the default for every word.</summary>
    public static Color Ink { get; } = new Color(0.231373f, 0.121569f, 0.227451f, 1f);

    /// <summary>A quieter plum for labels and sub-captions.</summary>
    public static Color Muted { get; } = new Color(0.478431f, 0.360784f, 0.470588f, 1f);

    /// <summary>The caption of a control that cannot be used yet. Still dark enough to read
    /// against the shared cream outline - a pale grey would vanish into it.</summary>
    public static Color Spent { get; } = new Color(0.478431f, 0.392157f, 0.470588f, 1f);

    /// <summary>The face of a control that cannot be used yet.</summary>
    public static Color SpentFill { get; } = new Color(0.905882f, 0.854902f, 0.886275f, 1f);

    /// <summary>The dim wall the brand card stands on, far darker than the hub.</summary>
    public static Color Night { get; } = new Color(0.290196f, 0.141176f, 0.250980f, 1f);

    public static Color NightLift { get; } = new Color(0.541176f, 0.164706f, 0.388235f, 1f);

    /// <summary>The five drop hues, in the order of the five drawn sprites.</summary>
    public static Color[] Drops { get; } = new Color[]
    {
        new Color(0.909804f, 0.196078f, 0.356863f, 1f),
        new Color(0.949020f, 0.717647f, 0.019608f, 1f),
        new Color(0.556863f, 0.356863f, 0.815686f, 1f),
        new Color(0.298039f, 0.686275f, 0.427451f, 1f),
        new Color(0.243137f, 0.470588f, 0.850980f, 1f),
    };

    /// <summary>The same five, deep enough to be WORDS under a cream outline.</summary>
    public static Color[] DropInk { get; } = new Color[]
    {
        new Color(0.658824f, 0.094118f, 0.235294f, 1f),
        new Color(0.541176f, 0.352941f, 0.019608f, 1f),
        new Color(0.356863f, 0.180392f, 0.549020f, 1f),
        new Color(0.121569f, 0.419608f, 0.235294f, 1f),
        new Color(0.117647f, 0.298039f, 0.588235f, 1f),
    };

    public static Color Drop(int kind)
    {
        return Drops[Wrap(kind, Drops.Length)];
    }

    public static Color DropWords(int kind)
    {
        return DropInk[Wrap(kind, DropInk.Length)];
    }

    private static int Wrap(int index, int length)
    {
        int at = index % length;
        if (at < 0)
        {
            at = at + length;
        }

        return at;
    }

    public static Color WithAlpha(Color source, float alpha)
    {
        return new Color(source.r, source.g, source.b, alpha);
    }

    /// <summary>Pull a colour toward the cream ground. A finished chip is the same plate as a
    /// live one with the light taken out of it, so the two read as one object in two states.</summary>
    public static Color Drained(Color source, float amount)
    {
        float keep = Mathf.Clamp01(1f - amount);
        return new Color(source.r * keep + Cream.r * amount,
                         source.g * keep + Cream.g * amount,
                         source.b * keep + Cream.b * amount,
                         source.a);
    }

    /// <summary>Pull a colour toward plum, for the rim of a plate cut from its own fill.</summary>
    public static Color Deepened(Color source, float amount)
    {
        float keep = Mathf.Clamp01(1f - amount);
        return new Color(source.r * keep + Ink.r * amount,
                         source.g * keep + Ink.g * amount,
                         source.b * keep + Ink.b * amount,
                         source.a);
    }
}
