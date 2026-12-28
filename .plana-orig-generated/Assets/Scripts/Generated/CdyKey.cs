using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One built control, handed back whole: its rect, its Button, the plate behind it and the
/// caption on it.
///
/// Whole rather than a bare Button because a disabled state has to be VISIBLE. The SUGAR
/// BURST key that drains its plate and its caption while the meter is filling tells the
/// player why nothing happened; a key that only stops responding reads as a broken app.
/// </summary>
public sealed class CdyKey
{
    public RectTransform Rect { get; private set; }

    public Button Button { get; private set; }

    public Image Fill { get; private set; }

    public TextMeshProUGUI Caption { get; private set; }

    private Color _fillOn;
    private Color _textOn;
    private Color _fillOff;
    private Color _textOff;

    public CdyKey Init(RectTransform rect, Button button, Image fill, TextMeshProUGUI caption,
                       Color fillOn, Color textOn, Color fillOff, Color textOff)
    {
        this.Rect = rect;
        this.Button = button;
        this.Fill = fill;
        this.Caption = caption;
        this._fillOn = fillOn;
        this._textOn = textOn;
        this._fillOff = fillOff;
        this._textOff = textOff;
        return this;
    }

    public void SetUsable(bool usable)
    {
        if (this.Button != null)
        {
            this.Button.interactable = usable;
        }

        if (this.Fill != null)
        {
            this.Fill.color = usable ? this._fillOn : this._fillOff;
        }

        if (this.Caption != null)
        {
            this.Caption.color = usable ? this._textOn : this._textOff;
        }
    }

    public void SetText(string value)
    {
        CdyText.SetText(this.Caption, value);
    }

    public void SetActive(bool active)
    {
        if (this.Rect == null)
        {
            return;
        }

        if (this.Rect.gameObject.activeSelf != active)
        {
            this.Rect.gameObject.SetActive(active);
        }
    }
}
