using System.Diagnostics.Metrics;

namespace Krznaric_AADBDT.Metrics
{
    public static class AppMetrics
    {
        private static readonly Meter Meter = new Meter("Krznaric_AADBDT");

        public static readonly Counter<int> PhotosUploaded =
            Meter.CreateCounter<int>("photos.uploaded", description: "Number of photos uploaded");

        public static readonly Counter<int> PhotosDownloaded =
            Meter.CreateCounter<int>("photos.downloaded", description: "Number of photos downloaded");

        public static readonly Histogram<double> ActionDuration =
            Meter.CreateHistogram<double>("action.duration", unit: "ms", description: "How long controller actions take");
    }
}