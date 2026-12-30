using UnityEngine;

/// <summary>
/// The cards that open over a screen: the big-win card, the dash report, the out-of-credits
/// card, the paused card, the break reminder and the confirmation before progress is erased.
///
/// A card is built, shown and thrown away - there is no pooled, pre-dressed popup whose old
/// text could survive into the next one. Its keys register on the card LAYER of the pointer
/// router, which makes everything beneath it unreachable without a blocking backdrop anyone
/// has to remember to add.
///
/// Every card says what happened IN THIS MACHINE'S WORDS - a lane cleared, a dash banked,
/// the crossing closed - and every key on it is captioned by meaning and wired to something.
/// A card with a key that does nothing is worse than a card with one fewer key.
/// </summary>
public sealed class CfdModal : MonoBehaviour
{
    private RectTransform _host;

    private RectTransform _frame;

    private bool _open;

    public static CfdModal Instance { get; private set; }

    public bool IsOpen { get { return this._open; } }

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

        this.Close();
    }

    /// <summary>The card is built under whichever panel raised it, so leaving that panel
    /// takes the card with it and no card can outlive its screen.</summary>
    public void Attach(RectTransform host)
    {
        this._host = host;
    }

    public void Close()
    {
        this._open = false;
        if (this._frame == null)
        {
            return;
        }

        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._frame);
        }

        GameObject dead = this._frame.gameObject;
        this._frame = null;
        dead.SetActive(false);
        Destroy(dead);
    }

    /// <summary>
    /// Raise a card. headline / line / detail are this machine's own words; the keys are
    /// given in order and the first one is drawn as the primary.
    /// </summary>
    public void Raise(string headline, string line, string detail, Color rim,
                      string[] captions, System.Action[] actions)
    {
        if (this._host == null)
        {
            return;
        }

        this.Close();
        CfdArt art = CfdArt.Instance;
        if (art == null)
        {
            return;
        }

        this._open = true;
        RectTransform layer = CfdUi.Stretch(this._host, "CardLayer", 0f);
        this._frame = layer;
        RectTransform frame = CfdWidgets.Scrim(layer);

        int keys = 0;
        if (captions != null)
        {
            keys = captions.Length;
        }

        // The card is sized to its content rather than given a round number: the ribbon, the
        // line and the detail take a fixed 460 units from the top, each key adds its own 168,
        // and 60 is left under the last one. A card with a hand-picked height either clips
        // its last key or trails a band of empty asphalt under it.
        float height = 424f + keys * 168f;
        RectTransform body = CfdWidgets.Sheet(frame, "Card", CfdConfig.CanvasHalf, CfdConfig.CardY,
                                              CfdConfig.CardWidth, height, CfdConfig.SheetRadius);
        RectTransform ribbon = CfdUi.Local(body, "Ribbon", 0f, -height * 0.5f + 70f,
                                           CfdConfig.CardWidth - 90f, 112f);
        CfdUi.Plate(ribbon, art.Slice, CfdPalette.WithAlpha(rim, 0.22f), CfdConfig.ChipRadius);
        CfdUi.TopRule(ribbon, CfdPalette.WithAlpha(rim, 0.85f), 4f);
        CfdUi.Caption(ribbon, art.Font, headline, CfdConfig.TitleSize, rim,
                      CfdConfig.CardWidth - 130f, 86f);

        RectTransform main = CfdUi.Local(body, "Line", 0f, -height * 0.5f + 228f,
                                         CfdConfig.CardWidth - 110f, 90f);
        CfdUi.Label(main, art.Font, line, CfdConfig.HeadSize, CfdPalette.Cream);

        RectTransform note = CfdUi.Local(body, "Detail", 0f, -height * 0.5f + 326f,
                                         CfdConfig.CardWidth - 110f, 74f);
        CfdUi.Label(note, art.Font, detail, CfdConfig.BodySize, CfdPalette.Sand);

        this.BuildKeys(body, height, keys, captions, actions);
        this.StartCoroutine(CfdUi.SlideIn(body, CfdUi.Group(body.gameObject), 70f, 0.26f));
    }

    private void BuildKeys(RectTransform body, float height, int keys, string[] captions, System.Action[] actions)
    {
        float first = -height * 0.5f + 460f;
        for (int i = 0; i < keys; i++)
        {
            System.Action action = actions[i];
            Color face = CfdPalette.WithAlpha(CfdPalette.Raised, 0.95f);
            Color ink = CfdPalette.Cream;
            if (i == 0)
            {
                face = CfdPalette.WithAlpha(CfdPalette.Gold, 0.18f);
                ink = CfdPalette.LightGold;
            }

            CfdWidgets.LocalKey(body, "CardKey" + i.ToString(), 0f, first + i * 168f,
                                CfdConfig.CardWidth - 180f, 144f, captions[i], face,
                                ink, CfdWidgets.LayerCard, () => action());
        }
    }
}
