using TMPro;
using UnityEngine;

/// <summary>
/// A card raised over the screen that owns it: the pause card, the question the reset asks,
/// the confirmation for walking away from an unfinished patch, and the note a placed decor
/// piece pays out.
///
/// Modality is bought with a touch LAYER rather than with a flag: the card registers its keys
/// one layer above everything under it, and CdyRouter only ever picks from the highest live
/// layer, so the screen beneath becomes unreachable the moment the card opens and reachable
/// again the moment it closes. There is no state for a path to forget to clear.
///
/// The veil is a graphic like any other and does NOT block anything by itself - it is there
/// so the card reads as being in front, which a screenshot has to show.
///
/// The geometry is exposed as static properties because the review scenario is solved out of
/// these very numbers: a tap on a card key is read from the same formula that places it, so
/// a later resize moves the tap with the control instead of leaving it beside it.
/// </summary>
public sealed class CdyModal
{
    /// <summary>Keys on a card register here; everything behind a card is on layer 0.</summary>
    public static int Layer { get; } = 10;

    public static float CardWidth { get; } = 880f;

    public static float Rim { get; } = 4f;

    public static float Pad { get; } = 46f;

    public static float HeaderHeight { get; } = 104f;

    public static float BodyHeight { get; } = 110f;

    public static float KeyHeight { get; } = 136f;

    public static float KeyGap { get; } = 22f;

    public static float CardHeight(int keys)
    {
        return Pad * 2f + HeaderHeight + BodyHeight + (KeyHeight + KeyGap) * keys;
    }

    /// <summary>The centre x of a row inside the card body, measured from the body's own left
    /// edge. The body is the card minus its rim on both sides, so a row centred on the CARD
    /// half width would sit a rim's worth off centre.</summary>
    public static float RowCentreX()
    {
        return (CardWidth - Rim * 2f) * 0.5f;
    }

    /// <summary>Centre y of a key, measured DOWN from the top of the canvas. The card is
    /// centred in a full-screen panel, so this is an absolute screen position.</summary>
    public static float KeyCanvasY(int keys, int index)
    {
        float top = (CdyConfig.CanvasHeight - CardHeight(keys)) * 0.5f;
        float inBody = Pad + HeaderHeight + BodyHeight + KeyGap + KeyHeight * 0.5f
            + index * (KeyHeight + KeyGap);
        return top + Rim + inBody;
    }

    private RectTransform _root;

    public bool Open
    {
        get { return this._root != null && this._root.gameObject.activeSelf; }
    }

    /// <summary>Build the veil, hidden, as the last child of <paramref name="host"/> so it is
    /// drawn over everything already on that screen.</summary>
    public CdyModal Init(RectTransform host)
    {
        this._root = CdyUi.Stretch(host, "Modal", 0f, 0f, 0f, 0f);
        CdyUi.Fill(this._root, CdyPalette.WithAlpha(CdyPalette.Night, 0.62f));
        this._root.gameObject.SetActive(false);
        return this;
    }

    public void Hide()
    {
        if (this._root == null)
        {
            return;
        }

        this.ClearKeys();
        this._root.gameObject.SetActive(false);
    }

    /// <summary>
    /// Raise a card with a header, a body line and up to three keys. It is rebuilt each time
    /// rather than reused: a pause card and a reset question are different questions, and a
    /// reused card is how one of them ends up wearing the other one's caption.
    /// </summary>
    public void Show(string header, string body, string[] captions, System.Action<int> handler)
    {
        if (this._root == null)
        {
            return;
        }

        this.ClearKeys();
        CdyArt art = CdyArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        int keys = captions == null ? 0 : captions.Length;
        float height = CardHeight(keys);
        RectTransform card = CdyUi.Local(this._root, "Card", 0f, 0f, CardWidth, height);
        RectTransform cardBody = CdyWidgets.Card(card, CdyPalette.Surface);

        float centre = RowCentreX();
        float row = Pad + HeaderHeight * 0.5f;
        RectTransform headerRect = CdyUi.At(cardBody, "Header", centre, row, CardWidth - Pad * 2f, HeaderHeight);
        CdyUi.Label(headerRect, font, header, CdyConfig.TitleSize, CdyPalette.Ink);

        row = row + HeaderHeight * 0.5f + BodyHeight * 0.5f;
        RectTransform bodyRect = CdyUi.At(cardBody, "Body", centre, row, CardWidth - Pad * 2f, BodyHeight);
        CdyUi.Label(bodyRect, font, body, CdyConfig.BodySize, CdyPalette.Muted);

        for (int i = 0; i < keys; i++)
        {
            int captured = i;
            row = row + (i == 0 ? BodyHeight * 0.5f : KeyHeight * 0.5f) + KeyGap + KeyHeight * 0.5f;
            RectTransform key = CdyUi.At(cardBody, "Key" + i.ToString(), centre, row, CardWidth - Pad * 2.6f, KeyHeight);
            if (i == 0)
            {
                CdyWidgets.Blossom(key, captions[i], CdyConfig.CtaSize - 6f, Layer, () => handler(captured));
            }
            else
            {
                CdyWidgets.Sugar(key, captions[i], CdyConfig.CtaSize - 12f, Layer, () => handler(captured));
            }
        }

        this._root.gameObject.SetActive(true);
        this._root.SetAsLastSibling();
    }

    private void ClearKeys()
    {
        if (this._root == null)
        {
            return;
        }

        CdyRouter router = CdyRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._root);
        }

        CdyUi.Clear(this._root);
    }
}
