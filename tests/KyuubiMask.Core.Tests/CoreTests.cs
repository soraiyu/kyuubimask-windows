using KyuubiMask.Core;
using Xunit;

namespace KyuubiMask.Core.Tests;

public class MaskDecisionTests
{
    private static readonly IncomingNotification Normal = new("app.aumid", "Chat App");
    private static readonly IncomingNotification Critical = new("app.aumid", "Chat App", IsCritical: true);

    [Fact]
    public void MaskOn_MasksNormal()
        => Assert.True(MaskDecision.ShouldMask(new Settings(), Normal));

    [Fact]
    public void MaskOff_NeverMasks()
        => Assert.False(MaskDecision.ShouldMask(new Settings { MaskEnabled = false }, Normal));

    [Fact]
    public void Critical_PassesThroughWhenMaskCriticalOff()
        => Assert.False(MaskDecision.ShouldMask(new Settings { MaskCritical = false }, Critical));

    [Fact]
    public void Critical_MaskedByDefault()
        => Assert.True(MaskDecision.ShouldMask(new Settings(), Critical));

    [Fact]
    public void OverlayLines_HideAppNameByDefault()
        => Assert.Equal(new[] { "新しい通知" }, MaskDecision.OverlayLines(new Settings(), Normal));

    [Fact]
    public void OverlayLines_ShowAppNameWhenEnabled()
        => Assert.Equal(
            new[] { "新しい通知", "Chat App" },
            MaskDecision.OverlayLines(new Settings { ShowAppName = true }, Normal));
}

public class BannerPlanTests
{
    [Fact]
    public void PlanSuppression_SkipsAlreadyOff()
    {
        var current = new Dictionary<string, int?>
        {
            ["already.off"] = 0,
            ["banner.on"] = 1,
            ["no.value"] = null,
        };
        var plan = BannerPlan.PlanSuppression(current);
        Assert.Equal(2, plan.Count);
        Assert.Contains(plan, e => e.AppUserModelId == "banner.on" && e.OriginalValue == 1);
        Assert.Contains(plan, e => e.AppUserModelId == "no.value" && e.OriginalValue == null);
    }

    [Fact]
    public void Merge_FirstCaptureWins()
    {
        var merged = BannerPlan.Merge(
            new[] { new BannerEntry("app", 1) },
            new[] { new BannerEntry("app", null), new BannerEntry("other", null) });
        Assert.Equal(2, merged.Count);
        Assert.Equal(1, merged.Single(e => e.AppUserModelId == "app").OriginalValue);
    }
}

public class SettingsTests
{
    [Fact]
    public void Normalized_FillsEmptyMaskTextAndClampsOverlay()
    {
        var s = new Settings { MaskText = "  ", OverlaySeconds = 999 }.Normalized();
        Assert.Equal("新しい通知", s.MaskText);
        Assert.Equal(60, s.OverlaySeconds);
    }
}
