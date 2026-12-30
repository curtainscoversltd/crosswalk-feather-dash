using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app
/// root. Unity stores an asset reference as a GUID, so these bindings survive every renaming
/// pass - which is exactly why nothing in this project looks an image up by name or by path.
///
/// The ONLY serialized references here are ASSETS. A reference to another MonoBehaviour
/// would be stored as a scene fileID, and a pass that reshapes that class can orphan the
/// binding so the field silently resolves to null; every script that needs another script
/// reaches it through its Instance instead.
///
/// The art budget is the fixed drawing contract and nothing else exists: three backdrops,
/// one abstract mark, two navigation glyphs, five reel symbols and two drawn key faces.
/// Every plate, chip, rim, lamp, pay-line bar and close cross in the app is cut from the
/// ENGINE nine-slice instead - the one surface that takes this palette cleanly and the one
/// that can never go missing.
/// </summary>
public sealed class CfdArt : MonoBehaviour
{
    [SerializeField] private Sprite _bgSplash;

    [SerializeField] private Sprite _bgMain;

    [SerializeField] private Sprite _bgGame;

    [SerializeField] private Sprite _logo;

    [SerializeField] private Sprite _iconHome;

    [SerializeField] private Sprite _iconPause;

    [SerializeField] private Sprite _symbol1;

    [SerializeField] private Sprite _symbol2;

    [SerializeField] private Sprite _symbol3;

    [SerializeField] private Sprite _symbol4;

    [SerializeField] private Sprite _symbol5;

    [SerializeField] private Sprite _keyRect;

    [SerializeField] private Sprite _keyRound;

    [SerializeField] private Sprite _slice;

    [SerializeField] private TMP_FontAsset _font;

    public static CfdArt Instance { get; private set; }

    /// <summary>The crossing mark: a feather bent into a chevron inside a signal plate. It
    /// carries no letters, here or anywhere.</summary>
    public Sprite Logo { get { return this._logo; } }

    public Sprite IconHome { get { return this._iconHome; } }

    public Sprite IconPause { get { return this._iconPause; } }

    /// <summary>The drawn rectangular key face, laid through its own nine-slice border so
    /// its painted bevel keeps its size at any width.</summary>
    public Sprite KeyFace { get { return this._keyRect; } }

    /// <summary>The drawn disc behind the SPIN key.</summary>
    public Sprite RoundFace { get { return this._keyRound; } }

    /// <summary>The engine nine-slice every plate, chip and rim is cut from. A built-in
    /// sprite can never go missing, and its corner radius is a number rather than a drawing,
    /// which is what lets one kit carry the whole app.</summary>
    public Sprite Slice { get { return this._slice; } }

    public TMP_FontAsset Font { get { return this._font; } }

    /// <summary>
    /// The drawn face of a reel symbol.
    ///
    /// The five sprites and the five entries of CfdSymbols are ONE list seen from two sides:
    /// index 0 is the lane marker and index 4 is the golden feather, which is the wild. A
    /// board, a collection card and a paytable row therefore always show the same picture
    /// for the same face, because there is only one place that decides.
    /// </summary>
    public Sprite Symbol(int face)
    {
        if (face == 1)
        {
            return this._symbol2;
        }

        if (face == 2)
        {
            return this._symbol3;
        }

        if (face == 3)
        {
            return this._symbol4;
        }

        if (face == 4)
        {
            return this._symbol5;
        }

        return this._symbol1;
    }

    /// <summary>The road under the reels.</summary>
    public Sprite BgGame { get { return this.Backdrop(this._bgGame, this._bgMain); } }

    /// <summary>The road behind the hub and every sheet.</summary>
    public Sprite BgMain { get { return this.Backdrop(this._bgMain, this._bgGame); } }

    /// <summary>The road behind the brand card.</summary>
    public Sprite BgSplash { get { return this.Backdrop(this._bgSplash, this._bgMain); } }

    /// <summary>
    /// A picture is only worth stretching across a screen if it was really drawn as one.
    /// Only one backdrop is on the fixed art contract, so the other two can come back from
    /// the spare-art stage a couple of hundred pixels wide; spread over 2400 units that is a
    /// blurry smear, and no gate catches it. Below the floor the picture is refused here and
    /// a real backdrop is used instead, so the worst case is the same road three times under
    /// three different washes rather than a broken screen.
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

        return sprite.texture.width >= CfdConfig.BackdropFloorPx;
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
