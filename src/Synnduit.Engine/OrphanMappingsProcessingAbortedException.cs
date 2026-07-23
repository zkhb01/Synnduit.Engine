namespace Synnduit
{
    /// <summary>
    /// The exception thrown when the processing of orphan mappings is aborted because the
    /// percentage of mappings identified for deactivation/removal exceeds the configured
    /// threshold.
    /// </summary>
    public class OrphanMappingsProcessingAbortedException : PercentageThresholdAbortException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PercentageThresholdAbortException"/> class.
        /// </summary>
        /// <param name="threshold">The percentage threshold that triggers an abort.</param>
        /// <param name="percentage">The actual percentage identified that exceeded the threshold.</param>
        /// <param name="abortRun">A value indicating whether the entire run should be aborted; if false, only the current segment is aborted.</param>
        public OrphanMappingsProcessingAbortedException(
            double threshold, double percentage, bool abortRun)
            : base(threshold, percentage, abortRun)
        { }
    }
}
