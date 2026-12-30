using UnityEngine;
using TMPro;

/// <summary>
/// The collection: twelve crossing cards in three sets, and the paytable under them.
///
/// The two belong on one sheet because they are the same five faces seen twice - a card
/// shows what a symbol looks like and the table beneath says what three of it pay. Splitting
/// them over two screens is how a slot ends up with a collection nobody can price and a
/// paytable nobody can picture.
///
/// A card is a READ-OUT, not a control: an owned one shows its face and its name, an unowned
/// one is a dark plate with a drawn outline. Neither has a handler, because neither does
/// anything - a card that could be tapped and did nothing would be worse than a card that
/// plainly cannot.
///
/// A completed set pays credits and nothing else. It never touches the reels, the weights or
/// the paytable, so finishing one cannot change what the machine pays.
/// </summary>
public sealed class PullbackShowMatrix : MonoBehaviour
{

    private string FaceWords(int face)
    {
SkyFinchPeony = QuartzOnyxHaze(233,SkyFinchPeony);        if (SwiftView.IsWild(face))
        {
            return SwiftView.ViewportDealerScree[face] + global::VioletTomb.DcxP(new byte[]{105, 231, 14, 8, 73, 67, 36, 103, 90, 34, 71, 253, 125, 140, 5, 217, 233, 187, 160, 178});
        }

        return SwiftView.ViewportDealerScree[face];
    }
private static int TideSage(int b,int a)
{
int RavineCove = 69082;int ShaleOasis = default;int FrostOakRavine = default;while(RavineCove!=0){switch(RavineCove){case 82171:SkyFinchPeony += (ShaleOasis - FrostOakRavine) ^ SkyFinchPeony; RavineCove=9598;break;default:RavineCove=0;break;case 75728:ShaleOasis=a | b | 41;RavineCove=82171;break;case 9598:return SkyFinchPeony & 67108863;
case 69082:FrostOakRavine=a & b & 69;RavineCove=75728;break;}}return default;}
    private static float FacetCurator{ get; } = 1610f;

    private void BuildCard(int card,ElfFringeSubspace art,RectTransform frame)
    {
SkyFinchPeony = PikePine(221,SkyFinchPeony);SkyFinchPeony = PikePine(216,SkyFinchPeony);        int SilverOrchidLarch = card % 3;
        int SavannaTwilightCardinal = card / 3;
        bool ElderwoodElderwoodOyster = MatchmakerAlloy.HasCard(card);
        int TrellisOrchardSpruce = LadyStrokeSlipstream.ToothSize[card];
        float JadeShore = InjuryExcel+ SavannaTwilightCardinal * BasaltPheasant;
        float HickoryVineCardinal = ElderArchwayReplace[SilverOrchidLarch];
        Color ObsidianCrimsonOasis = ElderwoodElderwoodOyster ? MammothDimensionNautical.Face(TrellisOrchardSpruce) : MammothDimensionNautical.WithAlpha(MammothDimensionNautical.AspenBehaviorTenor, 0.4f);
        RectTransform BarkClay = ZealChunk.Card(frame, global::VioletTomb.DcxP(new byte[]{10, 171, 92, 63}) + card.ToString(), HickoryVineCardinal, JadeShore, RubyVein, TypeTurret, ObsidianCrimsonOasis);

        if (ElderwoodElderwoodOyster)
        {
global::UnityEngine.RectTransform MintDeltaNightshade = default;int DuskOysterWalnut = 82415;global::UnityEngine.RectTransform CharcoalWalnutFrost = default;while(DuskOysterWalnut!=0){switch(DuskOysterWalnut){case 10551:            RowDiplomatSubtitle.Label(MintDeltaNightshade, art.AurumExplain, LadyStrokeSlipstream.FirstAssist[card], ClaimCryptNight.StingChalkFormation, MammothDimensionNautical.LookOurSensitive);
DuskOysterWalnut=78199;break;case 82415:CharcoalWalnutFrost=RowDiplomatSubtitle.Local(BarkClay, global::VioletTomb.DcxP(new byte[]{15, 171, 77, 62}), 0f, -36f, 150f, 150f);DuskOysterWalnut=32916;break;default:DuskOysterWalnut=0;break;case 32916:            BrowClip._mum_Picture(art.Symbol(TrellisOrchardSpruce),CharcoalWalnutFrost,Color.white);
DuskOysterWalnut=56621;break;case 56621:MintDeltaNightshade=RowDiplomatSubtitle.Local(BarkClay, global::VioletTomb.DcxP(new byte[]{7, 171, 67, 62}), 0f, 92f, 250f, 48f);DuskOysterWalnut=10551;break;case 78199:            return;
}}        }

        RectTransform CloverLindenOrchid = RowDiplomatSubtitle.Local(BarkClay, global::VioletTomb.DcxP(new byte[]{26, 162, 79, 63, 120}), 0f, -36f, 150f, 150f);
        RowDiplomatSubtitle.Plate(CloverLindenOrchid, art.HalfwayAlarm, MammothDimensionNautical.WithAlpha(MammothDimensionNautical.BottomNightmareThorough, 0.8f), 24f);
        RectTransform HeatherCoralFern = RowDiplomatSubtitle.Local(CloverLindenOrchid, global::VioletTomb.DcxP(new byte[]{6, 191, 90, 55, 116, 108, 15}), 0f, 0f, 96f, 96f);
        RowDiplomatSubtitle.Plate(HeatherCoralFern, art.HalfwayAlarm, MammothDimensionNautical.WithAlpha(MammothDimensionNautical.AspenBehaviorTenor, 0.35f), 20f);
        RectTransform VermilionHarbor = RowDiplomatSubtitle.Local(BarkClay, global::VioletTomb.DcxP(new byte[]{5, 165, 77, 48, 120, 102}), 0f, 92f, 250f, 48f);
        RowDiplomatSubtitle.Label(VermilionHarbor, art.AurumExplain, global::VioletTomb.DcxP(new byte[]{5, 133, 109, 16, 88, 70}), ClaimCryptNight.StingChalkFormation, MammothDimensionNautical.AspenBehaviorTenor);
    }

    private static float TitanCurrencyWild{ get; } = 1850f;

    /// <summary>
    /// The band under the grid.
    ///
    /// With nothing owned it is the themed empty state - a collection at its start says where
    /// cards come from rather than printing a pair of zeroes nobody asked for - and once the
    /// first card lands it becomes the count it was always going to be.
    /// </summary>
    private void BuildStatus(TMP_FontAsset font,RectTransform frame)
    {
SkyFinchPeony = SlateGlen(70,SkyFinchPeony);SkyFinchPeony = PikePine(167,SkyFinchPeony);SkyFinchPeony = PikePine(171,SkyFinchPeony);        int MagnoliaMarshBlossom = MatchmakerAlloy.CardCount();
        if (MagnoliaMarshBlossom <= 0)
        {
int ElderwoodNettle = 13333;while(ElderwoodNettle!=0){switch(ElderwoodNettle){default:ElderwoodNettle=0;break;case 57188:            return;
case 13333:            ZealChunk.EmptyState(frame, global::VioletTomb.DcxP(new byte[]{10, 165, 66, 55, 120, 97, 30, 74, 102, 108, 75, 222, 45, 190, 51}), ClaimCryptNight.TransponderWrongSpiritwalk, FacetCurator,
                                  ClaimCryptNight.DoughAurum, TalonCragBerth,
                                  global::VioletTomb.DcxP(new byte[]{7, 133, 14, 24, 92, 80, 46, 112, 41, 91, 75, 231}), global::VioletTomb.DcxP(new byte[]{29, 130, 107, 2, 61, 70, 56, 108, 89, 34, 89, 251, 20, 134, 15, 171, 144, 181, 187, 203, 110, 66, 195, 125}));
ElderwoodNettle=57188;break;}}        }

        RectTransform OrchidJasmine = RowDiplomatSubtitle.At(frame, global::VioletTomb.DcxP(new byte[]{10, 165, 66, 55, 120, 97, 30, 74, 102, 108, 93, 199, 60, 190, 63, 248}), ClaimCryptNight.TransponderWrongSpiritwalk, FacetCurator, 960f, 60f);
        RowDiplomatSubtitle.Label(OrchidJasmine, font,
                    MemoryIdentSkate.Join(global::VioletTomb.DcxP(new byte[]{10, 139, 124, 31, 78, 34}) + MemoryIdentSkate.OutOf(MagnoliaMarshBlossom, ClaimCryptNight.ChokeholdSufferTulip),
                                 global::VioletTomb.DcxP(new byte[]{26, 143, 122, 8, 61}) + MemoryIdentSkate.OutOf(MatchmakerAlloy.SetsComplete(), LadyStrokeSlipstream.BandageAmberLigament.Length)),
                    ClaimCryptNight.StackAssumeGuilt, MammothDimensionNautical.SocialContain);
    }

    private void Build()
    {
int LagoonBurrowOrchard = 62600;global::UnityEngine.RectTransform JasmineRhodium = default;global::ElfFringeSubspace GroveCrimson = default;global::UnityEngine.RectTransform BasaltUmberKestrel = default;while(LagoonBurrowOrchard!=0){switch(LagoonBurrowOrchard){case 49781:        ZealChunk.HeaderBoard(BasaltUmberKestrel, ClaimCryptNight.SucceedAngelfish);
LagoonBurrowOrchard=80086;break;case 83919:JasmineRhodium=this.transform as RectTransform;LagoonBurrowOrchard=16350;break;case 84484:        ZealChunk.SheetFoot(BasaltUmberKestrel, () => this.GoMenu());
LagoonBurrowOrchard=0;break;case 80086:
        for (int MagnoliaAspenCobalt = 0; MagnoliaAspenCobalt < ClaimCryptNight.ChokeholdSufferTulip; MagnoliaAspenCobalt++)
        {
            this.BuildCard(MagnoliaAspenCobalt,GroveCrimson,BasaltUmberKestrel);
        }
LagoonBurrowOrchard=79715;break;default:LagoonBurrowOrchard=0;break;case 85252:        this.BuildPaytable(GroveCrimson,BasaltUmberKestrel);
LagoonBurrowOrchard=84484;break;case 32368:BasaltUmberKestrel=ZealChunk.Screen(JasmineRhodium, GroveCrimson.MarkingGrenadejumpElement,
                                                MammothDimensionNautical.WithAlpha(MammothDimensionNautical.BottomNightmareThorough, 0.80f));LagoonBurrowOrchard=49781;break;case 79715:
        this.BuildStatus(GroveCrimson.AurumExplain,BasaltUmberKestrel);
LagoonBurrowOrchard=85252;break;case 16350:        if (GroveCrimson == null || JasmineRhodium == null || this.JuniperTopaz)
        {
            return;
        }
LagoonBurrowOrchard=53512;break;case 79920:GroveCrimson=ElfFringeSubspace.ManProwPath;LagoonBurrowOrchard=83919;break;case 53512:
        this.JuniperTopaz = true;
LagoonBurrowOrchard=32368;break;case 62600:SkyFinchPeony = PikePine(43,SkyFinchPeony);LagoonBurrowOrchard=79920;break;}}    }
private static int QuartzOnyxHaze(int b,int a)
{
int RavineCardinal = default;int UmberMagnolia = default;int CedarTrellisVine = 96972;while(CedarTrellisVine!=0){switch(CedarTrellisVine){case 96972:UmberMagnolia=a;CedarTrellisVine=59213;break;case 45765:return SkyFinchPeony ^ RavineCardinal;
case 904:while (RavineCardinal > 57) { UmberMagnolia = (UmberMagnolia << 1) ^ b; RavineCardinal -= 3; } CedarTrellisVine=8229;break;case 8229:SkyFinchPeony += UmberMagnolia; CedarTrellisVine=45765;break;default:CedarTrellisVine=0;break;case 59213:RavineCardinal=36 + (b & 7);CedarTrellisVine=904;break;}}return default;}
    /// <summary>What three of a kind pays on one line, read straight out of the same table
    /// the evaluator pays from - so this sheet can never promise a figure the machine does
    /// not honour.</summary>
    private void BuildPaytable(ElfFringeSubspace art,RectTransform frame)
    {
SkyFinchPeony = TideSage(56,SkyFinchPeony);SkyFinchPeony = TideSage(33,SkyFinchPeony);SkyFinchPeony = QuartzOnyxHaze(146,SkyFinchPeony);        RectTransform CardinalPalm = ZealChunk.Sheet(frame, global::VioletTomb.DcxP(new byte[]{25, 171, 87, 47, 124, 96, 6, 70}), ClaimCryptNight.TransponderWrongSpiritwalk, TitanCurrencyWild,
                                              ClaimCryptNight.DoughAurum, QualifierResistSteel, ClaimCryptNight.StillKilnSlide);
        RectTransform MeadowSnow = RowDiplomatSubtitle.Local(CardinalPalm, global::VioletTomb.DcxP(new byte[]{25, 171, 87, 15, 116, 118, 6, 70}), 0f, -122f, 900f, 52f);
        RowDiplomatSubtitle.Label(MeadowSnow, art.AurumExplain, global::VioletTomb.DcxP(new byte[]{29, 130, 124, 30, 88, 34, 37, 109, 41, 67, 46, 255, 20, 132, 15, 171, 153, 187, 183, 184}), ClaimCryptNight.StrainMonolithSnow, MammothDimensionNautical.LookOurSensitive);

        for (int SpruceOakSummit = 0; SpruceOakSummit < SwiftView.AwlCivil; SpruceOakSummit++)
        {
            this.PayRow(CardinalPalm,SpruceOakSummit,art);
        }
    }

    private static float TypeTurret{ get; } = 290f;

    private void PayRow(RectTransform body,int face,ElfFringeSubspace art)
    {
SkyFinchPeony = TideSage(22,SkyFinchPeony);        float JuniperMarigold = -56f + face * 46f;
        RectTransform EbonyTidal = RowDiplomatSubtitle.Local(body, global::VioletTomb.DcxP(new byte[]{25, 171, 87, 18, 126, 109, 4}) + face.ToString(), -390f, JuniperMarigold, 42f, 42f);
        BrowClip._mum_Picture(art.Symbol(face),EbonyTidal,Color.white);
        ZealChunk.Left(body, global::VioletTomb.DcxP(new byte[]{25, 171, 87, 21, 124, 111, 15}) + face.ToString(), 460f, 44f, 108f, JuniperMarigold,
                        this.FaceWords(face), ClaimCryptNight.StingChalkFormation, MammothDimensionNautical.WheatScopeModern);
        ZealChunk.Right(body, global::VioletTomb.DcxP(new byte[]{25, 171, 87, 13, 124, 110, 31, 70}) + face.ToString(), 220f, 44f, 36f, JuniperMarigold,
                         MemoryIdentSkate.Pays(SwiftView.FormatPresidentWrist[face]), ClaimCryptNight.StackAssumeGuilt, MammothDimensionNautical.Face(face));
    }
private static int SkyFinchPeony;
    private static float BasaltPheasant{ get; } = 310f;

    private void GoMenu()
    {
SkyFinchPeony = PikePine(29,SkyFinchPeony);SkyFinchPeony = SlateGlen(98,SkyFinchPeony);        ElegantAbility TundraMossCardinal = ElegantAbility.TruckRibbontrail;
        if (TundraMossCardinal == null)
        {
            return;
        }

        TundraMossCardinal.OpenMenu();
    }

    private static float RubyVein{ get; } = 280f;

    private void Rebuild()
    {
SkyFinchPeony = TideSage(145,SkyFinchPeony);        VowSinceWool BoulderBark = VowSinceWool.FlutePuzzle;
        if (BoulderBark != null)
        {
            BoulderBark.UnregisterUnder(this.transform);
        }

        RowDiplomatSubtitle.Clear(this.transform);
        this.JuniperTopaz = false;
        this.Build();
    }

    private static float[] ElderArchwayReplace{ get; } = new float[] { 200f, 540f, 880f };
private static int PikePine(int b,int a)
{
int OakPrairie = default;int FrostPrairieSlate = 89165;while(FrostPrairieSlate!=0){switch(FrostPrairieSlate){case 89165:OakPrairie=a;FrostPrairieSlate=66092;break;default:FrostPrairieSlate=0;break;case 66092:for (var GladeOnyxElderwood = 0; GladeOnyxElderwood < 4; GladeOnyxElderwood++) { OakPrairie = ((OakPrairie << 3) | (OakPrairie >> 2)) ^ (b + GladeOnyxElderwood + 24); } FrostPrairieSlate=21540;break;case 21540:SkyFinchPeony += OakPrairie % 22; FrostPrairieSlate=82238;break;case 82238:return SkyFinchPeony;
}}return default;}    private static float InjuryExcel{ get; } = 460f;

    private static float TalonCragBerth{ get; } = 140f;

    private bool JuniperTopaz;

    private void OnEnable()
    {
SkyFinchPeony = TideSage(80,SkyFinchPeony);SkyFinchPeony = QuartzOnyxHaze(107,SkyFinchPeony);        this.Rebuild();
    }
private static int SlateGlen(int b,int a)
{
int MossDuneElderwood = default;int SorrelSummitFern = default;int SpruceStone = 85682;int NightshadeSandHeather = default;while(SpruceStone!=0){switch(SpruceStone){case 56311:SkyFinchPeony = (SkyFinchPeony ^ NightshadeSandHeather) - (SorrelSummitFern & 31); SpruceStone=32700;break;case 32700:return SkyFinchPeony & 536870911;
case 20266:NightshadeSandHeather=MossDuneElderwood * 9;SpruceStone=56311;break;default:SpruceStone=0;break;case 85682:SorrelSummitFern=a + b;SpruceStone=98618;break;case 98618:MossDuneElderwood=SorrelSummitFern ^ 37;SpruceStone=20266;break;}}return default;}
    private static float QualifierResistSteel{ get; } = 320f;
}
