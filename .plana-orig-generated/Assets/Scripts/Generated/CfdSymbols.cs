/// <summary>
/// THE symbol pool of the machine, and the only paytable in the project.
///
/// One array, read by the reel strips, by the evaluator, by the collection grid and by the
/// paytable block on the collection sheet. A slot whose strips and whose paytable screen
/// disagree is the classic generated-slot bug, and the way to never ship it is to have one
/// list rather than two that have to be kept level.
///
/// Index 4 is the WILD - the golden feather - and it substitutes for every other face.
///
/// WHY THE TABLE LOOKS LIKE THIS. A three-reel machine cannot pay four of a kind, so every
/// face has to pay from three; with three lines that still lands the any-win rate inside the
/// 30-40 per cent band the brief asks for, which is not true of a ten-line board. The CURVE
/// (a cheap marker, a sign, a lamp, a rare egg, a rarer feather) was chosen first and the
/// whole table was then SCALED to put the measured long-run return where it belongs - the
/// scale is the strong lever and the weights are the weak one, so the weights express how
/// the reels FEEL and the table expresses what the machine pays.
///
/// Every figure here was measured by enumerating all 24^3 stop triples against this very
/// code, not estimated. The measurement lives in the header of CfdSpin.
/// </summary>
public static class CfdSymbols
{
    /// <summary>Faces on a reel, which is also the number of drawn symbol sprites the art
    /// contract allows. sprite_1 .. sprite_5.</summary>
    public static int Count { get; } = 5;

    /// <summary>The golden feather. It stands in for any face on a line.</summary>
    public static int Wild { get; } = 4;

    /// <summary>Stops a reel strip is cut to. The whole outcome space is 24 x 24 x 24, which
    /// is small enough to enumerate exactly - so the return of this machine is a computed
    /// number rather than a sampled one.</summary>
    public static int Stops { get; } = 24;

    /// <summary>How many of the 24 stops each face takes. They sum to Stops.</summary>
    public static int[] Weights { get; } = new int[] { 10, 7, 4, 2, 1 };

    /// <summary>What three of a kind pays, as a multiple of the LINE stake. The stake buys
    /// all three lines, so a line is wagered for a third of it - without that division a
    /// machine with a top prize in the hundreds cannot return less than it takes.</summary>
    public static int[] Payout { get; } = new int[] { 3, 5, 12, 40, 110 };

    /// <summary>The words the paytable, the collection cards and the win card use. No face
    /// is ever referred to by its number anywhere a player can see.</summary>
    public static string[] Names { get; } = new string[]
    {
        "LANE MARKER",
        "CROSSING SIGN",
        "SIGNAL LAMP",
        "GOLDEN EGG",
        "GOLDEN FEATHER"
    };

    /// <summary>The three pay lines over the visible nine cells, written as the ROW each
    /// reel contributes: the middle row, and the two diagonals. Row 0 is the top one.</summary>
    public static int[] LineRows { get; } = new int[]
    {
        1, 1, 1,
        0, 1, 2,
        2, 1, 0
    };

    public static int Lines { get; } = 3;

    public static int RowOf(int line, int reel)
    {
        return LineRows[line * 3 + reel];
    }

    /// <summary>
    /// What one line of three faces pays, as a multiple of the line stake.
    ///
    /// A line pays for the single face every cell can be read as, wilds standing in; three
    /// wilds are read as the feather itself, which is the top prize. Written as one pass
    /// that finds the face rather than as a run of rules, so no outcome can ever satisfy
    /// two of them and be paid twice.
    /// </summary>
    public static int LineMultiplier(int first, int second, int third)
    {
        int face = -1;
        if (first != Wild)
        {
            face = first;
        }

        if (second != Wild)
        {
            if (face >= 0 && second != face)
            {
                return 0;
            }

            face = second;
        }

        if (third != Wild)
        {
            if (face >= 0 && third != face)
            {
                return 0;
            }

            face = third;
        }

        if (face < 0)
        {
            return Payout[Wild];
        }

        return Payout[face];
    }

    public static bool IsWild(int face)
    {
        return face == Wild;
    }
}
