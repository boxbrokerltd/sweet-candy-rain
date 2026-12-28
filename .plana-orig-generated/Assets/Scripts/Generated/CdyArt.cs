using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app root.
/// Unity serializes an asset by GUID, so these bindings survive every renaming pass - which is
/// exactly why nothing in this project ever looks an image up by name or path.
///
/// The ONLY serialized references here are ASSETS (Sprite, TMP_FontAsset). A reference to
/// another MonoBehaviour would be stored as a scene fileID, and a pass that reshapes that
/// class can orphan the binding so the field silently resolves to null; every script that
/// needs another script therefore reaches it through its Instance instead.
///
/// The five drop sprites are the five pieces the bed is made of. The two button plates are
/// drawn PICTURES with their own painted bodies and borders, not transparent-centred
/// 9-slices, so no control is cut from them - chrome comes from the engine plate, which is
/// the only surface guaranteed to take this palette cleanly.
/// </summary>
public sealed class CdyArt : MonoBehaviour
{
    [SerializeField] private Sprite _bgSplash;
    [SerializeField] private Sprite _bgMain;
    [SerializeField] private Sprite _bgGame;
    [SerializeField] private Sprite _logo;
    [SerializeField] private Sprite _iconHome;
    [SerializeField] private Sprite _iconPause;
    [SerializeField] private Sprite _drop1;
    [SerializeField] private Sprite _drop2;
    [SerializeField] private Sprite _drop3;
    [SerializeField] private Sprite _drop4;
    [SerializeField] private Sprite _drop5;
    [SerializeField] private Sprite _buttonRect;
    [SerializeField] private Sprite _buttonRound;
    [SerializeField] private Sprite _plate;
    [SerializeField] private TMP_FontAsset _font;

    private Sprite[] _drops;

    public static CdyArt Instance { get; private set; }

    /// <summary>The abstract mark. It carries no letters, here or anywhere.</summary>
    public Sprite Logo { get { return this._logo; } }

    public Sprite IconHome { get { return this._iconHome; } }

    public Sprite IconPause { get { return this._iconPause; } }

    /// <summary>The engine 9-slice every plate, card, bar and chip is cut from. A project
    /// where it fails to resolve still draws crisp rectangles.</summary>
    public Sprite Plate { get { return this._plate; } }

    /// <summary>Held so the drawn button plates stay referenced by the scene and cannot be
    /// pruned or left dangling. The rectangular one is laid INSIDE the primary key at a low
    /// alpha as a sugar texture; the round one is the face of the burst key, which is the one
    /// place a painted centre is what the design wants.</summary>
    public Sprite ButtonRect { get { return this._buttonRect; } }

    public Sprite ButtonRound { get { return this._buttonRound; } }

    public TMP_FontAsset Font { get { return this._font; } }

    /// <summary>The garden bed behind the board.</summary>
    public Sprite BgGame { get { return this.Backdrop(this._bgGame, this._bgMain); } }

    /// <summary>The terrace behind the hub and every sheet.</summary>
    public Sprite BgMain { get { return this.Backdrop(this._bgMain, this._bgGame); } }

    /// <summary>The dim kitchen the brand card stands on.</summary>
    public Sprite BgSplash { get { return this.Backdrop(this._bgSplash, this._bgGame); } }

    /// <summary>One of the five drops, by kind, wrapped so a caller never has to range-check
    /// what the forge handed it.</summary>
    public Sprite Drop(int kind)
    {
        Sprite[] drops = this.Drops();
        if (drops.Length == 0)
        {
            return null;
        }

        int at = kind % drops.Length;
        if (at < 0)
        {
            at = at + drops.Length;
        }

        return drops[at];
    }

    /// <summary>
    /// A backdrop is only worth stretching across a screen if it was really drawn as one. The
    /// art contract promises one background and the extra-art stage draws the rest at sprite
    /// size, so a splash or terrace picture can come back small - and stretched over 2400
    /// units that is a blurry semi-transparent smear no gate catches. Anything under the
    /// floor is refused here and the drawn bed is used instead.
    /// </summary>
    private Sprite Backdrop(Sprite wanted, Sprite spare)
    {
        if (this.WideEnough(wanted))
        {
            return wanted;
        }

        if (this.WideEnough(spare))
        {
            return spare;
        }

        return null;
    }

    private bool WideEnough(Sprite sprite)
    {
        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= CdyConfig.BackdropFloorPx;
    }

    private Sprite[] Drops()
    {
        if (this._drops == null)
        {
            this._drops = new Sprite[] { this._drop1, this._drop2, this._drop3, this._drop4, this._drop5 };
        }

        return this._drops;
    }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void BindInstance()
    {
        Instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }
}
