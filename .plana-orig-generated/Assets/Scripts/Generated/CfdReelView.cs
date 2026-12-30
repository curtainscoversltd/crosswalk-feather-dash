using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One reel column: a masked window three cells tall with a strip of cells scrolling
/// through it.
///
/// It is a plain object rather than a MonoBehaviour. The board ticks it from its own Update,
/// so there is no second component whose lifetime has to be kept in step with the panel -
/// and no cross-script serialized reference, which is the binding that does not survive a
/// renaming pass.
///
/// HOW THE SCROLL WORKS. The column holds five cells, one above the window, three inside it
/// and one below. A single float, measured in CELLS, is the whole animation state: its
/// integer part says which strip entries the five cells show, and its fraction is how far
/// the strip has slid down between two entries. When the fraction rolls past one, the cells
/// take their faces one entry lower and the slide snaps back to zero on the SAME frame -
/// which is invisible, and which is what makes the loop seamless without a pool of cells
/// marching off the bottom of the screen.
///
/// Stopping is the same float eased to a chosen INTEGER, picked so the window lands on the
/// stop the engine already decided. The reel is never what decides an outcome; it is what
/// shows one.
/// </summary>
public sealed class CfdReelView
{
    private static int Above { get; } = 1;

    private static int CellCount { get; } = 5;

    /// <summary>How far the reel overshoots its stop before settling back, in cells. The
    /// bounce is what makes a reel read as a physical thing rather than a list that
    /// stopped.</summary>
    private static float Overshoot { get; } = 0.22f;

    private static float BouncePart { get; } = 0.16f;

    private RectTransform _strip;

    private RectTransform[] _cells;

    private Image[] _plates;

    private Image[] _icons;

    private Image[] _halos;

    private Image[] _rings;

    private int _reel;

    private float _pitch;

    private float _scroll;

    private float _speed;

    private int _state;

    private float _clock;

    private float _span;

    private float _from;

    private float _target;

    private CfdStrip _source;

    /// <summary>True once the column has come to rest on its stop.</summary>
    public bool Settled
    {
        get { return this._state == 0; }
    }

    public CfdReelView Build(RectTransform column, CfdStrip source, int reel, float cell, float gap)
    {
        this._reel = reel;
        this._source = source;
        this._pitch = cell + gap;
        this._state = 0;
        this._scroll = reel * 7f;

        RectTransform window = CfdUi.Stretch(column, "Window", 0f);
        window.gameObject.AddComponent<RectMask2D>();
        this._strip = CfdUi.Local(window, "Strip", 0f, 0f, cell, cell);
        this._strip.anchorMin = new Vector2(0.5f, 0.5f);
        this._strip.anchorMax = new Vector2(0.5f, 0.5f);
        this._strip.sizeDelta = new Vector2(cell, cell);

        this._cells = new RectTransform[CellCount];
        this._plates = new Image[CellCount];
        this._icons = new Image[CellCount];
        this._halos = new Image[CellCount];
        this._rings = new Image[CellCount];
        for (int i = 0; i < CellCount; i++)
        {
            this.BuildCell(i, cell);
        }

        this.PaintFaces();
        this.PaintSlide();
        return this;
    }

    private void BuildCell(int index, float cell)
    {
        CfdArt art = CfdArt.Instance;
        float down = (index - Above - 1) * this._pitch;
        RectTransform rect = CfdUi.Local(this._strip, "Cell" + index.ToString(), 0f, down, cell, cell);
        this._cells[index] = rect;
        this._halos[index] = CfdUi.Plate(rect, art == null ? null : art.Slice,
                                         CfdPalette.WithAlpha(CfdPalette.Gold, 0f), 18f);
        RectTransform face = CfdUi.Stretch(rect, "Face", 4f);
        this._plates[index] = CfdUi.Plate(face, art == null ? null : art.Slice, CfdPalette.Raised, 16f);
        RectTransform ring = CfdUi.Stretch(rect, "Ring", 2f);
        this._rings[index] = CfdUi.Plate(ring, art == null ? null : art.Slice,
                                         CfdPalette.WithAlpha(CfdPalette.Gold, 0f), 18f);
        RectTransform icon = CfdUi.Local(rect, "Icon", 0f, 0f, cell * 0.72f, cell * 0.72f);
        this._icons[index] = CfdUi.Picture(icon, art == null ? null : art.Symbol(0), Color.white);
    }

    // -- driving ---------------------------------------------------------------

    public void Spin(float speed)
    {
        this._speed = speed;
        this._state = 1;
        this.ClearMarks();
    }

    /// <summary>
    /// Bring the reel to rest on the stop the engine chose.
    ///
    /// The target is the nearest integer scroll AHEAD of where the reel is now that puts the
    /// window on that stop, plus at least one more turn so the reel never appears to stop
    /// short. Being an integer is what guarantees the three visible cells are exactly the
    /// faces the outcome was scored from.
    /// </summary>
    public void StopAt(int stop, float seconds)
    {
        int length = this._source == null ? CfdSymbols.Stops : this._source.Length;
        int wanted = ((1 - stop) % length + length) % length;
        // Travel roughly what the reel would have covered at cruising speed over the ease,
        // then round UP to the next scroll value that lands the window on this stop. Picking
        // a fixed number of turns instead makes the reel visibly speed up the moment its
        // brake is supposed to bite.
        float minTravel = Mathf.Max(3f, this._speed * seconds * 0.55f);
        int floor = Mathf.CeilToInt(this._scroll + minTravel);
        int target = floor + (((wanted - floor) % length) + length) % length;
        this._from = this._scroll;
        this._target = target;
        this._span = Mathf.Max(0.2f, seconds);
        this._clock = 0f;
        this._state = 2;
    }

    public void Tick(float delta)
    {
        if (this._state == 1)
        {
            this.TickSpin(delta);
            return;
        }

        if (this._state == 2)
        {
            this.TickStop(delta);
        }
    }

    private void TickSpin(float delta)
    {
        this._scroll = this._scroll + this._speed * delta;
        this.PaintFaces();
        this.PaintSlide();
    }

    private void TickStop(float delta)
    {
        this._clock = this._clock + delta;
        float t = Mathf.Clamp01(this._clock / this._span);
        this._scroll = this.StopCurve(t);
        this.PaintFaces();
        this.PaintSlide();
        if (t < 1f)
        {
            return;
        }

        this._scroll = this._target;
        this.PaintFaces();
        this.PaintSlide();
        this._state = 0;
    }

    /// <summary>Ease most of the way past the target, then come back onto it: the small
    /// bounce a real reel makes when its brake bites.</summary>
    private float StopCurve(float t)
    {
        float settle = 1f - BouncePart;
        if (t < settle)
        {
            float k = t / settle;
            float eased = 1f - (1f - k) * (1f - k) * (1f - k);
            return Mathf.Lerp(this._from, this._target + Overshoot, eased);
        }

        float b = (t - settle) / BouncePart;
        float back = 1f - (1f - b) * (1f - b);
        return Mathf.Lerp(this._target + Overshoot, this._target, back);
    }

    // -- painting ---------------------------------------------------------------

    private void PaintFaces()
    {
        if (this._source == null)
        {
            return;
        }

        CfdArt art = CfdArt.Instance;
        int basis = Mathf.FloorToInt(this._scroll);
        for (int i = 0; i < CellCount; i++)
        {
            int face = this._source.Entry(this._reel, 1 - basis + i - Above);
            CfdUi.SetPicture(this._icons[i], art == null ? null : art.Symbol(face));
            this._plates[i].color = CfdPalette.Blend(CfdPalette.Raised, CfdPalette.Face(face), 0.12f);
        }
    }

    private void PaintSlide()
    {
        float frac = this._scroll - Mathf.Floor(this._scroll);
        CfdUi.MoveLocal(this._strip, 0f, frac * this._pitch);
    }

    /// <summary>Show a window without animating to it - what the board does when it is
    /// rebuilt after a visit to another screen, so the reels come back on the result the
    /// player left them on.</summary>
    public void Show(int stop)
    {
        int length = this._source == null ? CfdSymbols.Stops : this._source.Length;
        int wanted = ((1 - stop) % length + length) % length;
        this._scroll = wanted;
        this._state = 0;
        this.PaintFaces();
        this.PaintSlide();
    }

    public void ClearMarks()
    {
        for (int i = 0; i < CellCount; i++)
        {
            this._halos[i].color = CfdPalette.WithAlpha(CfdPalette.Gold, 0f);
            this._rings[i].color = CfdPalette.WithAlpha(CfdPalette.Gold, 0f);
        }
    }

    /// <summary>Light the cells of a window row. Row 0 is the top one; the three visible
    /// rows are cells one, two and three of the five.</summary>
    public void MarkRow(int row, bool paying, bool held)
    {
        int index = row + Above;
        if (index < 0 || index >= CellCount)
        {
            return;
        }

        Color halo = CfdPalette.WithAlpha(CfdPalette.Gold, 0f);
        Color ring = CfdPalette.WithAlpha(CfdPalette.Gold, 0f);
        if (held)
        {
            halo = CfdPalette.WithAlpha(CfdPalette.LightGold, 0.42f);
        }

        if (paying)
        {
            ring = CfdPalette.WithAlpha(CfdPalette.LightGold, 0.9f);
            halo = CfdPalette.WithAlpha(CfdPalette.Gold, 0.3f);
        }

        this._halos[index].color = halo;
        this._rings[index].color = ring;
    }
}
