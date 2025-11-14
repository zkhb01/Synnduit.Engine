namespace Synnduit
{
    /// <summary>
    /// The exception thrown when the configurable exception threshold to abort the run is reached.
    /// </summary>
    public class RunExceptionThresholdReachedException : CountThresholdAbortException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CountThresholdAbortException"/> class.
        /// </summary>
        /// <param name="threshold">The percentage threshold that triggers an abort.</param>
        public RunExceptionThresholdReachedException(int threshold)
            : base(threshold)
        { }
    }
}
