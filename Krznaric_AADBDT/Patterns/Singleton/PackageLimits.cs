namespace Krznaric_AADBDT.Patterns.Singleton
{
    public sealed class PackageLimits
    {
        private static readonly Lazy<PackageLimits> _instance =
            new Lazy<PackageLimits>(() => new PackageLimits());

        private PackageLimits()
        {
        }

        public static PackageLimits Instance => _instance.Value;
        public int FreePhotoLimit => 5;
        public int GoldPhotoLimit => 20;
    }
}