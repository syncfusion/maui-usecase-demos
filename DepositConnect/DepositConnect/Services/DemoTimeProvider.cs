namespace DepositConnect.Services;

/// <summary>
/// Fixes "today" at the demo date so data, validation and screenshots are deterministic.
/// </summary>
public sealed class DemoTimeProvider : TimeProvider
{
    public static readonly DateTimeOffset DemoNow = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => DemoNow;
}
