using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.TestEvaluation
{
    /// <summary>
    /// Stores a specific rating and comment for a grading criterion during the interview.
    /// </summary>
    public sealed class InterviewRating : Entity
    {
        /// <summary>
        /// Gets or sets the foreign key to the parent TechnicalInterview.
        /// </summary>
        public Guid TechnicalInterviewId { get; private set; }

        /// <summary>
        /// Gets or sets the foreign key to the Question answered.
        /// </summary>
        public Guid QuestionId { get; private set; }

        /// <summary>
        /// Gets or sets the level of knowledge and mastery of the core concept.
        /// </summary>
        public EMasteryLevel Level { get; private set; }

        /// <summary>
        /// Gets or sets the examiner's detailed comment justifying the score.
        /// </summary>
        public string? DetailedComment { get; private set; }

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        private InterviewRating() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new InterviewRating.
        /// </summary>
        public static InterviewRating Create(Guid interviewId, Guid questionId, EMasteryLevel level, string? comment = null)
        {
            return new InterviewRating
            {
                TechnicalInterviewId = interviewId,
                QuestionId = questionId,
                Level = level,
                DetailedComment = comment
            };
        }
    }
}
