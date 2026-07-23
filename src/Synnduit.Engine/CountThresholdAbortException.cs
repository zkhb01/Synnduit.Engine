namespace Synnduit
{
    /// <summary>
    /// The base class for exceptions thrown when count threshold-based aborts are triggered.
    /// </summary>
    public abstract class CountThresholdAbortException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CountThresholdAbortException"/> class.
        /// </summary>
        /// <param name="threshold">The percentage threshold that triggers an abort.</param>
        protected CountThresholdAbortException(int threshold)
        {
            this.Threshold = threshold;
        }

        /// <summary>
        /// Gets the number of exceptions that triggered the abort.
        /// </summary>
        public int Threshold { get; }
    }
}
