using Chromapick.Core.Enums;

namespace Chromapick.Core.Models;

public sealed record ContrastResult
{
    public double Ratio { get; init; }
    public WcagLevel NormalTextLevel { get; init; }
    public WcagLevel LargeTextLevel { get; init; }
    public WcagLevel UiComponentLevel { get; init; }

    public string RatioDisplay => $"{Math.Round(Ratio, 2):F2}:1";

    public bool PassesAA_NormalText => NormalTextLevel >= WcagLevel.AA;
    public bool PassesAAA_NormalText => NormalTextLevel >= WcagLevel.AAA;
    public bool PassesAA_LargeText => LargeTextLevel >= WcagLevel.AA_Large;
    public bool PassesAAA_LargeText => LargeTextLevel >= WcagLevel.AAA;
    public bool PassesAA_UiComponent => UiComponentLevel >= WcagLevel.AA;
}
