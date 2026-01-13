using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.TestEvaluation
{
    /// <summary>
    /// Stores a candidate's specific submitted response for one question (QCM).
    /// </summary>
    public class CandidateAnswer : Entity
    {
        /// <summary>
        /// Gets or sets the foreign key to the QcmSession.
        /// </summary>
        public Guid QcmSessionId { get; private set; }

        /// <summary>
        /// Gets or sets the foreign key to the Question answered.
        /// </summary>
        public Guid QuestionId { get; private set; }

        /// <summary>
        /// Gets or sets the selected option identifier chosen by the candidate.
        /// </summary>
        public Guid? SelectedOptionId { get; private set; }

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        private CandidateAnswer() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new CandidateAnswer.
        /// </summary>
        internal static CandidateAnswer Create(Guid sessionId, Guid questionId, Guid? optionId)
            => new() { QcmSessionId = sessionId, QuestionId = questionId, SelectedOptionId = optionId };
    }
}
