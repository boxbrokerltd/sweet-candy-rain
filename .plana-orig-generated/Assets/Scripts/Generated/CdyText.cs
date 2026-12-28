using TMPro;
using UnityEngine;

/// <summary>
/// The one place every TMP label in this app is configured: word wrapping OFF so the engine
/// never decides where a line ends, breaks placed by hand inside the string, autosize ALWAYS
/// on, and the minimum held above the readability floor.
///
/// The minimum is the size that actually ships, because autosize shrinks a line that does not
/// fit down to exactly it - a low minimum turns "too long" into "unreadable in release". A
/// line that will not fit at the floor gets a hand-placed break instead.
///
/// Nothing here reads fontMaterial: on a label whose first frame has not run that THROWS
/// rather than returning null. The outline lives in the shared font material, themed to this
/// palette, so no label needs an instance of its own.
/// </summary>
public static class CdyText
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
        label.fontSizeMin = CdyConfig.FontMin;
        label.fontSizeMax = Mathf.Max(CdyConfig.FontMin, size);
        label.fontSize = Mathf.Max(CdyConfig.FontMin, size);
        label.color = colour;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.richText = false;
    }

    public static void SetText(TextMeshProUGUI label, string value)
    {
        if (label == null)
        {
            return;
        }

        label.text = value;
    }

    public static void SetColour(TextMeshProUGUI label, Color colour)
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
        return first + CdyConfig.Br + second;
    }
}
