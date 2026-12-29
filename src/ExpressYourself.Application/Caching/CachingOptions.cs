namespace ExpressYourself.Application.Caching
{
    public sealed class CacheOptions
    {
        public TimeSpan PositiveTtl { get; init; } = TimeSpan.FromHours(24);
    }
}
