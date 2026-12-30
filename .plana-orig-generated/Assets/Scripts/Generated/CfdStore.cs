using UnityEngine;

/// <summary>
/// Everything this install remembers: credits, which lane is chosen, how many spins have
/// been played, the collection, the day's missions, the reward ladder, the week's best win
/// and the six settings.
///
/// It is PlayerPrefs behind one small door. Every write flushes, so progress survives a
/// force-stop rather than only an orderly exit - which is exactly how a player closes a slot
/// machine: by swiping it away mid-spin.
///
/// Nothing here touches the screen and nothing on the screen writes a preference key
/// directly, so there is one place to look when a value is wrong and one place to change
/// when a key is added.
/// </summary>
public static class CfdStore
{
    private static bool _loaded;

    // The preference keys are METHODS, not const or static readonly string FIELDS, and that
    // is deliberate: the string-encryption pass of the obfuscator scatters string-literal
    // fields through the class body and has been seen to drop some of them outright, taking
    // a class brace with them. A literal returned from a method body is encrypted in place
    // like every other in-body literal and survives untouched. Do not fold these back into
    // fields.
    private static string KeyReady() { return "cfd.ready"; }

    private static string KeyCredits() { return "cfd.credits"; }

    private static string KeySalt() { return "cfd.salt"; }

    private static string KeySessions() { return "cfd.sessions"; }

    private static string KeySpins() { return "cfd.spins"; }

    private static string KeyLane() { return "cfd.lane"; }

    private static string KeyCards() { return "cfd.cards"; }

    private static string KeyPreview() { return "cfd.preview"; }

    private static string KeyBestWin() { return "cfd.bestwin"; }

    private static string KeyBestWeek() { return "cfd.bestweek"; }

    private static string KeyMissionDay() { return "cfd.missionday"; }

    private static string KeyMissionProgress() { return "cfd.missionprog"; }

    private static string KeyMissionClaimed() { return "cfd.missionclaim"; }

    private static string KeyRewardDay() { return "cfd.rewardday"; }

    private static string KeyRewardStep() { return "cfd.rewardstep"; }

    private static string KeyQuick() { return "cfd.quick"; }

    private static string KeyBrake() { return "cfd.brake"; }

    private static string KeyMotion() { return "cfd.motion"; }

    private static string KeyCompact() { return "cfd.compact"; }

    private static string KeyBreak() { return "cfd.breakmins"; }

    // -- the live values -------------------------------------------------------

    public static int Credits { get; private set; }

    /// <summary>A per-install number the session seeds are mixed from, so two installs do
    /// not walk the same reels in the same order.</summary>
    public static int Salt { get; private set; }

    /// <summary>How many times the app has been opened. It is mixed into the session seed,
    /// so each session builds its own reel strips.</summary>
    public static int Sessions { get; private set; }

    /// <summary>Paid spins ever played on this install. Lanes open on it.</summary>
    public static int Spins { get; private set; }

    public static int Lane { get; private set; }

    /// <summary>One bit per collection card.</summary>
    public static int Cards { get; private set; }

    /// <summary>True once the first free dash of the install has been played, after which
    /// the signal charges at the lane's full cap.</summary>
    public static bool PreviewUsed { get; private set; }

    public static int BestWin { get; private set; }

    public static int BestWeek { get; private set; }

    public static int MissionDay { get; private set; }

    /// <summary>Three mission counters packed into one integer, a thousand apart, so one key
    /// carries the day's progress and the three can never drift out of step.</summary>
    public static int MissionProgress { get; private set; }

    public static int MissionClaimed { get; private set; }

    public static int RewardDay { get; private set; }

    public static int RewardStep { get; private set; }

    // -- the settings ----------------------------------------------------------

    /// <summary>QUICK shortens the stop cascade.</summary>
    public static bool Quick { get; private set; }

    /// <summary>The anticipation brake on the third reel.</summary>
    public static bool Brake { get; private set; }

    /// <summary>REDUCED drops the flourishes: the win flash, the frame pulse, the panel
    /// slide. The board itself never stops moving, because a slot that does not spin is not
    /// a slot.</summary>
    public static bool FullMotion { get; private set; }

    /// <summary>COMPACT writes 1.2K where FULL writes 1,240.</summary>
    public static bool Compact { get; private set; }

    /// <summary>Minutes of session time between break reminders. Zero is off.</summary>
    public static int BreakMinutes { get; private set; }

    // -- loading ---------------------------------------------------------------

    public static void EnsureReady()
    {
        if (_loaded)
        {
            return;
        }

        _loaded = true;
        Load();
    }

    private static void Load()
    {
        if (PlayerPrefs.GetInt(KeyReady(), 0) == 0)
        {
            FirstRun();
            return;
        }

        Credits = PlayerPrefs.GetInt(KeyCredits(), CfdConfig.StartCredits);
        Salt = PlayerPrefs.GetInt(KeySalt(), 1);
        Sessions = PlayerPrefs.GetInt(KeySessions(), 0) + 1;
        Spins = PlayerPrefs.GetInt(KeySpins(), 0);
        Lane = CfdLanes.Clamp(PlayerPrefs.GetInt(KeyLane(), 0));
        Cards = PlayerPrefs.GetInt(KeyCards(), 0);
        PreviewUsed = PlayerPrefs.GetInt(KeyPreview(), 0) != 0;
        BestWin = PlayerPrefs.GetInt(KeyBestWin(), 0);
        BestWeek = PlayerPrefs.GetInt(KeyBestWeek(), 0);
        MissionDay = PlayerPrefs.GetInt(KeyMissionDay(), 0);
        MissionProgress = PlayerPrefs.GetInt(KeyMissionProgress(), 0);
        MissionClaimed = PlayerPrefs.GetInt(KeyMissionClaimed(), 0);
        RewardDay = PlayerPrefs.GetInt(KeyRewardDay(), 0);
        RewardStep = PlayerPrefs.GetInt(KeyRewardStep(), 0);
        Quick = PlayerPrefs.GetInt(KeyQuick(), 0) != 0;
        Brake = PlayerPrefs.GetInt(KeyBrake(), 1) != 0;
        FullMotion = PlayerPrefs.GetInt(KeyMotion(), 1) != 0;
        Compact = PlayerPrefs.GetInt(KeyCompact(), 0) != 0;
        BreakMinutes = PlayerPrefs.GetInt(KeyBreak(), 30);
        PlayerPrefs.SetInt(KeySessions(), Sessions);
        PlayerPrefs.Save();
    }

    private static void FirstRun()
    {
        Credits = CfdConfig.StartCredits;
        Salt = System.Environment.TickCount & 0x3FFFFFF;
        if (Salt <= 0)
        {
            Salt = 1;
        }

        Sessions = 1;
        Spins = 0;
        Lane = 0;
        Cards = 0;
        PreviewUsed = false;
        BestWin = 0;
        BestWeek = 0;
        MissionDay = 0;
        MissionProgress = 0;
        MissionClaimed = 0;
        RewardDay = 0;
        RewardStep = 0;
        Quick = false;
        Brake = true;
        FullMotion = true;
        Compact = false;
        BreakMinutes = 30;
        PlayerPrefs.SetInt(KeyReady(), 1);
        WriteAll();
    }

    private static void WriteAll()
    {
        PlayerPrefs.SetInt(KeyCredits(), Credits);
        PlayerPrefs.SetInt(KeySalt(), Salt);
        PlayerPrefs.SetInt(KeySessions(), Sessions);
        PlayerPrefs.SetInt(KeySpins(), Spins);
        PlayerPrefs.SetInt(KeyLane(), Lane);
        PlayerPrefs.SetInt(KeyCards(), Cards);
        PlayerPrefs.SetInt(KeyPreview(), PreviewUsed ? 1 : 0);
        PlayerPrefs.SetInt(KeyBestWin(), BestWin);
        PlayerPrefs.SetInt(KeyBestWeek(), BestWeek);
        PlayerPrefs.SetInt(KeyMissionDay(), MissionDay);
        PlayerPrefs.SetInt(KeyMissionProgress(), MissionProgress);
        PlayerPrefs.SetInt(KeyMissionClaimed(), MissionClaimed);
        PlayerPrefs.SetInt(KeyRewardDay(), RewardDay);
        PlayerPrefs.SetInt(KeyRewardStep(), RewardStep);
        PlayerPrefs.SetInt(KeyQuick(), Quick ? 1 : 0);
        PlayerPrefs.SetInt(KeyBrake(), Brake ? 1 : 0);
        PlayerPrefs.SetInt(KeyMotion(), FullMotion ? 1 : 0);
        PlayerPrefs.SetInt(KeyCompact(), Compact ? 1 : 0);
        PlayerPrefs.SetInt(KeyBreak(), BreakMinutes);
        PlayerPrefs.Save();
    }

    // -- credits ---------------------------------------------------------------

    public static void SpendCredits(int amount)
    {
        Credits = Credits - amount;
        if (Credits < 0)
        {
            Credits = 0;
        }

        PlayerPrefs.SetInt(KeyCredits(), Credits);
        PlayerPrefs.Save();
    }

    public static void AddCredits(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Credits = Credits + amount;
        PlayerPrefs.SetInt(KeyCredits(), Credits);
        PlayerPrefs.Save();
    }

    public static void Refill()
    {
        Credits = Credits + CfdConfig.RefillCredits;
        PlayerPrefs.SetInt(KeyCredits(), Credits);
        PlayerPrefs.Save();
    }

    // -- play ------------------------------------------------------------------

    public static void CountSpin()
    {
        Spins = Spins + 1;
        PlayerPrefs.SetInt(KeySpins(), Spins);
        PlayerPrefs.Save();
    }

    public static void ChooseLane(int lane)
    {
        Lane = CfdLanes.Clamp(lane);
        PlayerPrefs.SetInt(KeyLane(), Lane);
        PlayerPrefs.Save();
    }

    public static void MarkPreviewUsed()
    {
        if (PreviewUsed)
        {
            return;
        }

        PreviewUsed = true;
        PlayerPrefs.SetInt(KeyPreview(), 1);
        PlayerPrefs.Save();
    }

    /// <summary>Record a win against this week's board. A new week starts the figure over,
    /// which is what makes the hub's board a WEEKLY one rather than an all-time one.</summary>
    public static void NoteWin(int credits)
    {
        int week = Today() / 7;
        if (week != BestWeek)
        {
            BestWeek = week;
            BestWin = 0;
            PlayerPrefs.SetInt(KeyBestWeek(), BestWeek);
        }

        if (credits <= BestWin)
        {
            return;
        }

        BestWin = credits;
        PlayerPrefs.SetInt(KeyBestWin(), BestWin);
        PlayerPrefs.Save();
    }

    // -- the collection --------------------------------------------------------

    public static bool HasCard(int index)
    {
        if (index < 0 || index >= CfdConfig.CollectionCards)
        {
            return false;
        }

        return (Cards & (1 << index)) != 0;
    }

    public static int CardCount()
    {
        int count = 0;
        for (int i = 0; i < CfdConfig.CollectionCards; i++)
        {
            if (HasCard(i))
            {
                count = count + 1;
            }
        }

        return count;
    }

    /// <summary>Mark a card owned. Returns true only when it was NEW, so the caller knows
    /// whether a set was just completed and a grant is due.</summary>
    public static bool GrantCard(int index)
    {
        if (index < 0 || index >= CfdConfig.CollectionCards || HasCard(index))
        {
            return false;
        }

        Cards = Cards | (1 << index);
        PlayerPrefs.SetInt(KeyCards(), Cards);
        PlayerPrefs.Save();
        return true;
    }

    public static int SetsComplete()
    {
        int sets = 0;
        int perSet = CfdConfig.CollectionSetSize;
        for (int set = 0; set * perSet < CfdConfig.CollectionCards; set++)
        {
            bool full = true;
            for (int i = 0; i < perSet; i++)
            {
                if (!HasCard(set * perSet + i))
                {
                    full = false;
                }
            }

            if (full)
            {
                sets = sets + 1;
            }
        }

        return sets;
    }

    // -- missions and rewards --------------------------------------------------

    /// <summary>The local date as one integer. No format string and no culture is involved,
    /// so a device whose locale writes dates the other way round still rolls over on the
    /// same day its owner does.</summary>
    public static int Today()
    {
        System.DateTime now = System.DateTime.Now;
        return now.Year * 400 + now.DayOfYear;
    }

    public static int MissionValue(int index)
    {
        int packed = MissionProgress;
        for (int i = 0; i < index; i++)
        {
            packed = packed / 1000;
        }

        return packed % 1000;
    }

    public static void AddMissionProgress(int index, int amount)
    {
        int value = MissionValue(index) + amount;
        if (value > 999)
        {
            value = 999;
        }

        int packed = 0;
        for (int i = CfdConfig.MissionCount - 1; i >= 0; i--)
        {
            int part = i == index ? value : MissionValue(i);
            packed = packed * 1000 + part;
        }

        MissionProgress = packed;
        PlayerPrefs.SetInt(KeyMissionProgress(), MissionProgress);
        PlayerPrefs.Save();
    }

    public static bool MissionIsClaimed(int index)
    {
        return (MissionClaimed & (1 << index)) != 0;
    }

    public static void ClaimMission(int index)
    {
        MissionClaimed = MissionClaimed | (1 << index);
        PlayerPrefs.SetInt(KeyMissionClaimed(), MissionClaimed);
        PlayerPrefs.Save();
    }

    /// <summary>Start the day over when the local date has moved on. Missions re-roll, their
    /// progress clears and nothing that was claimed yesterday is claimed today.</summary>
    public static void RollDay()
    {
        int today = Today();
        if (MissionDay == today)
        {
            return;
        }

        MissionDay = today;
        MissionProgress = 0;
        MissionClaimed = 0;
        PlayerPrefs.SetInt(KeyMissionDay(), MissionDay);
        PlayerPrefs.SetInt(KeyMissionProgress(), 0);
        PlayerPrefs.SetInt(KeyMissionClaimed(), 0);
        PlayerPrefs.Save();
    }

    public static bool RewardReady()
    {
        return RewardDay != Today();
    }

    /// <summary>Take today's rung. A missed day drops the ladder back to its first rung, and
    /// the panel says so in words rather than just showing it.</summary>
    public static int ClaimReward()
    {
        int today = Today();
        if (RewardDay == today)
        {
            return 0;
        }

        if (RewardDay == today - 1)
        {
            RewardStep = RewardStep + 1;
        }
        else
        {
            RewardStep = 1;
        }

        if (RewardStep > CfdConfig.RewardDays)
        {
            RewardStep = 1;
        }

        RewardDay = today;
        PlayerPrefs.SetInt(KeyRewardDay(), RewardDay);
        PlayerPrefs.SetInt(KeyRewardStep(), RewardStep);
        PlayerPrefs.Save();
        return RewardStep;
    }

    /// <summary>Which rung is live right now: the one already taken today, or the next one
    /// up if the ladder has not been touched yet.</summary>
    public static int RewardToday()
    {
        if (RewardDay == Today())
        {
            return RewardStep;
        }

        if (RewardDay == Today() - 1)
        {
            int next = RewardStep + 1;
            if (next > CfdConfig.RewardDays)
            {
                return 1;
            }

            return next;
        }

        return 1;
    }

    // -- settings --------------------------------------------------------------

    public static void SetQuick(bool value)
    {
        Quick = value;
        PlayerPrefs.SetInt(KeyQuick(), value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetBrake(bool value)
    {
        Brake = value;
        PlayerPrefs.SetInt(KeyBrake(), value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetFullMotion(bool value)
    {
        FullMotion = value;
        PlayerPrefs.SetInt(KeyMotion(), value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetCompact(bool value)
    {
        Compact = value;
        PlayerPrefs.SetInt(KeyCompact(), value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetBreakMinutes(int minutes)
    {
        BreakMinutes = minutes;
        PlayerPrefs.SetInt(KeyBreak(), minutes);
        PlayerPrefs.Save();
    }

    /// <summary>Wipe the progress keys and hand back the opening balance. The install salt
    /// is kept, so a reset session is still a different machine from the first one.</summary>
    public static void ResetProgress()
    {
        Credits = CfdConfig.StartCredits;
        Spins = 0;
        Lane = 0;
        Cards = 0;
        PreviewUsed = false;
        BestWin = 0;
        MissionDay = 0;
        MissionProgress = 0;
        MissionClaimed = 0;
        RewardDay = 0;
        RewardStep = 0;
        WriteAll();
    }
}
