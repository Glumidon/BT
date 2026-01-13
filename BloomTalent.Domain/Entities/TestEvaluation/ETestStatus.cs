namespace BloomTalent.Domain.Entities.TestEvaluation
{
    /// <summary>
    /// Represents the different stages and final outcomes of a candidate's test process.
    /// </summary>
    public enum ETestStatus
    {
        /// <summary>
        /// The candidacy has been created but no action has started. (Initial state)
        /// </summary>
        Pending = 0,
        
        /// <summary>
        /// The test process is active, QCM link was sent.
        /// </summary>
        Sent = 1,

        /// <summary>
        /// The QCM test is completed, awaiting the interview schedule..
        /// </summary>
        QcmCompleted = 2,

        /// <summary>
        /// The final test has a schedule date.
        /// </summary>
        InterviewScheduled = 3,

        /// <summary>
        /// The final conclusion has been made, the test process is closed.
        /// </summary>
        Completed = 4,

        /// <summary>
        /// The test was prematurely terminated by the recruiter or the candidate.
        /// </summary>
        Cancelled = 5
    }
}
