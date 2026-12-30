using System;

/// <summary>
/// The chance of this machine, split into four streams that never touch each other.
///
/// Every stream is a LOCAL System.Random opened from a derived seed, never the engine's
/// global generator: two systems pulling on one global stream start moving each other and
/// "the same seed" quietly stops meaning the same session. Seeded this way, a complaint
/// about a spin is reproducible from the one number the logging build prints.
///
/// The split matters more here than in most games. The dry-streak guard re-draws stops, and
/// if it drew them from the REEL stream every pity spin would shift the whole reel sequence
/// afterwards - the guard would silently become a different machine rather than a nudge
/// inside the same one. It gets its own stream, and so do the collection drops and the
/// simulated rival board.
///
/// Nothing in this file touches UnityEngine, which is what lets the rules layer - this, the
/// strips, the evaluator, the meter and the bonus - be compiled and RUN outside the engine.
/// The balance figures quoted in CfdSpin were measured that way rather than asserted.
/// </summary>
public sealed class CfdRng
{
    private Random _source;

    /// <summary>The number this stream was opened with, carried so it can be logged.</summary>
    public int Seed { get; private set; }

    public CfdRng Init(int seed)
    {
        this.Seed = seed;
        this._source = new Random(seed);
        return this;
    }

    /// <summary>The session seed of one install, mixed from the install salt and the number
    /// of sessions played. Two sessions never open on the same reels.</summary>
    public static int Session(int installSalt, int sessionIndex)
    {
        return (installSalt * 7919) ^ (sessionIndex * 104729);
    }

    /// <summary>One stream of one session. The ordinal keeps the four streams apart even
    /// when they are opened from the same session seed.</summary>
    public static int Stream(int sessionSeed, int ordinal)
    {
        return (sessionSeed * 7919) ^ ((ordinal + 1) * 104729);
    }

    public int Next(int exclusiveMax)
    {
        if (exclusiveMax <= 1)
        {
            return 0;
        }

        return this._source.Next(exclusiveMax);
    }

    /// <summary>Both ends included - the way a design document states a range.</summary>
    public int Range(int lowest, int highest)
    {
        if (highest <= lowest)
        {
            return lowest;
        }

        return lowest + this._source.Next(highest - lowest + 1);
    }

    public bool Chance(int percent)
    {
        return this._source.Next(100) < percent;
    }

    /// <summary>A Fisher-Yates pass over a strip under construction. Shuffling the ORDER and
    /// never the composition is what keeps the return of this machine identical in every
    /// session while the reels still look different each time.</summary>
    public void Shuffle(int[] items)
    {
        if (items == null)
        {
            return;
        }

        for (int i = items.Length - 1; i > 0; i--)
        {
            int j = this._source.Next(i + 1);
            int swap = items[i];
            items[i] = items[j];
            items[j] = swap;
        }
    }
}
