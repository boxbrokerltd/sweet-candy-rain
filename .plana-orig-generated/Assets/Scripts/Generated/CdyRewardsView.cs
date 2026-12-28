using TMPro;
using UnityEngine;

/// <summary>
/// The garden shop: stars in hand at the top, then the six decorative pieces they buy.
///
/// Buying one is confirmed where a screenshot can see it - the piece blooms, its card
/// re-reads PLACED, the ledger drops and a card says so. A purchase that only changed a
/// number somewhere would read as a key that did nothing.
/// </summary>
public sealed class CdyRewardsView : MonoBehaviour
{
    private const float LedgerY = 350f;
    private const float LedgerHeight = 150f;
    private const float FirstRowY = 620f;
    private const float RowPitch = 280f;
    private const float CardWidth = 480f;
    private const float CardHeight = 240f;
    private const float NoteY = 1620f;

    private bool _built;
    private RectTransform _frame;
    private CdyModal _card;
    private TextMeshProUGUI _ledger;
    private TextMeshProUGUI _note;
    private readonly RectTransform[] _pieces = new RectTransform[CdyConfig.DecorCount];

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.Refresh();
        this.PlayIntro();
    }

    private void OnDisable()
    {
        this.ClearHook();
    }

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShop();
    }

    private void BuildShop()
    {
        RectTransform root = this.transform as RectTransform;
        CdyArt art = CdyArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        this._frame = CdyWidgets.Sheet(root, CdyConfig.Rewards, () => this.HandleMenu());
        TMP_FontAsset font = art.Font;

        RectTransform ledger = CdyUi.At(this._frame, "Ledger", CdyConfig.CanvasHalf, LedgerY,
            CdyConfig.StripWidth, LedgerHeight);
        RectTransform body = CdyWidgets.Card(ledger, CdyPalette.SurfaceAlt);
        RectTransform value = CdyUi.Local(body, "LedgerValue", 0f, 0f, 900f, 80f);
        this._ledger = CdyUi.Label(value, font, "", CdyConfig.TitleSize, CdyPalette.DropWords(1));

        float[] columns = new float[] { 285f, 795f };
        for (int i = 0; i < CdyConfig.DecorCount; i++)
        {
            int captured = i;
            float x = columns[i % 2];
            float y = FirstRowY + RowPitch * (i / 2);
            RectTransform card = CdyUi.At(this._frame, "Decor" + i.ToString(), x, y, CardWidth, CardHeight);
            this._pieces[i] = card;
            CdyWidgets.HitArea(card, 0, () => this.HandleBuy(captured));
        }

        RectTransform note = CdyUi.At(this._frame, "ShopNote", CdyConfig.CanvasHalf, NoteY, 980f, 56f);
        this._note = CdyUi.Label(note, font, "", CdyConfig.BodySize, CdyPalette.Muted);
        this._card = new CdyModal().Init(root);
    }

    // -- state --------------------------------------------------------------

    private void Refresh()
    {
        CdyArt art = CdyArt.Instance;
        CdyText.SetText(this._ledger, CdyStore.StarsLeft().ToString() + " STARS IN HAND");
        for (int i = 0; i < CdyConfig.DecorCount; i++)
        {
            this.PaintPiece(art, i);
        }

        this.RefreshNote();
    }

    private void PaintPiece(CdyArt art, int index)
    {
        RectTransform card = this._pieces[index];
        if (card == null)
        {
            return;
        }

        CdyUi.Clear(card);
        bool owned = CdyStore.DecorOwned(index);
        bool afford = CdyStore.CanAfford(index);
        Color hue = CdyPalette.Drop(index % CdyConfig.Kinds);
        RectTransform body = CdyWidgets.Card(card, owned ? CdyPalette.SurfaceAlt : CdyPalette.Surface);
        if (afford)
        {
            CdyUi.Plate(CdyUi.Stretch(body, "Glow", 0f, 0f, 0f, 4f), CdyWidgets.PlateSprite(),
                CdyPalette.WithAlpha(hue, 0.2f), CdyWidgets.CardRadius);
        }

        RectTransform mark = CdyUi.Local(body, "Mark", 0f, -52f, 86f, 86f);
        CdyWidgets.DrawShape(mark, index % CdyConfig.Kinds, 86f, owned ? hue : CdyPalette.Spent);

        RectTransform name = CdyUi.Local(body, "Name", 0f, 20f, CardWidth - 50f, 48f);
        CdyUi.Label(name, art == null ? null : art.Font, CdyConfig.DecorNames[index],
            CdyConfig.CaptionSize + 2f, owned ? CdyPalette.Muted : CdyPalette.Ink);

        RectTransform price = CdyUi.Local(body, "Price", 0f, 74f, CardWidth - 60f, 46f);
        CdyUi.Label(price, art == null ? null : art.Font,
            owned ? CdyConfig.Placed : CdyConfig.DecorPrices[index].ToString() + " STARS",
            CdyConfig.BodySize, owned ? CdyPalette.DropWords(3) : (afford ? CdyPalette.DropWords(1) : CdyPalette.Spent));
    }

    private void RefreshNote()
    {
        int placed = CdyStore.DecorPlaced();
        if (placed <= 0 && CdyStore.StarsLeft() <= 0)
        {
            CdyText.SetText(this._note, CdyConfig.RewardsEmpty);
            return;
        }

        CdyText.SetText(this._note,
            CdyConfig.Decor + " " + CdyConfig.OutOf(placed, CdyConfig.DecorCount)
            + " - EARNED STARS BUY THE GARDEN'S TRIM");
    }

    private void PlayIntro()
    {
        // A card the player walked away from must not still be up when the screen returns.
        this.CloseCard();
        this.StartCoroutine(CdyUi.FadeIn(CdyUi.Group(this.gameObject), CdyStore.Motion(CdyConfig.FadeSeconds)));
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.BackHook = () => this.HandleBack();
        }
    }

    private void ClearHook()
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.BackHook = null;
        }
    }

    // -- handlers -----------------------------------------------------------

    private void HandleBuy(int index)
    {
        if (this._card != null && this._card.Open)
        {
            return;
        }

        if (CdyStore.DecorOwned(index))
        {
            this.Tell(CdyConfig.DecorNames[index], "ALREADY STANDING IN THE GARDEN");
            return;
        }

        if (!CdyStore.CanAfford(index))
        {
            this.Refuse(index);
            return;
        }

        CdyStore.BuyDecor(index);
        this.Refresh();
        this.Bloom(index);
        this.Tell(CdyConfig.PlacedHeader, CdyConfig.DecorNames[index]);
    }

    private void Bloom(int index)
    {
        RectTransform card = this._pieces[index];
        if (card == null)
        {
            return;
        }

        this.StartCoroutine(CdyUi.Punch(card, 0.12f, CdyStore.Motion(CdyConfig.PunchSeconds)));
    }

    private void Refuse(int index)
    {
        RectTransform card = this._pieces[index];
        if (card != null)
        {
            this.StartCoroutine(CdyUi.Shake(card, 16f, CdyStore.Motion(CdyConfig.ShakeSeconds)));
        }

        int missing = CdyConfig.DecorPrices[index] - CdyStore.StarsLeft();
        this.Tell(CdyConfig.DecorNames[index], missing.ToString() + " MORE STARS NEEDED");
    }

    private void Tell(string header, string body)
    {
        if (this._card == null)
        {
            return;
        }

        this._card.Show(header, body, new string[] { CdyConfig.Close }, choice => this.CloseCard());
    }

    private void CloseCard()
    {
        if (this._card != null)
        {
            this._card.Hide();
        }
    }

    private void HandleBack()
    {
        if (this._card != null && this._card.Open)
        {
            this.CloseCard();
            return;
        }

        this.HandleMenu();
    }

    private void HandleMenu()
    {
        CdyApp app = CdyApp.Instance;
        if (app != null)
        {
            app.OpenMenu();
        }
    }
}
