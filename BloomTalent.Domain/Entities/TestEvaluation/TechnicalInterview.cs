using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.TestEvaluation
{
    /// <summary>
    /// Represents an individual technical test or interview assigned to a Candidate within a TestRequest.
    /// This is an entity owned by the TestRequest Aggregate Root.
    /// </summary>
    public sealed class TechnicalInterview : Entity
    {
        /// <summary>
        /// The foreign key of the TestRequest parented to.
        /// </summary>
        public Guid TestRequestId { get; private set; }

        /// <summary>
        /// The unique identifier of the Examiner assigned to this assessment.
        /// </summary>
        public Guid ExaminerId { get; private set; }

        /// <summary>
        /// The scheduled date.
        /// </summary>
        public DateTime ScheduledAt { get; private set; }

        /// <summary>
        /// The final aggregated score achieved by the candidate for this phase.
        /// </summary>
        public decimal? Score { get; private set; }

        /// <summary>
        /// The final conclusion of the examiner.
        /// </summary>
        public string? Feedback { get; private set; }

        /// <summary>
        /// The final recommandation of the examiner.
        /// </summary>
        public EInterviewRecommendation? Recommendation { get; private set; }

        /// <summary>
        /// Navigation property to the suggested question identifiers.
        /// </summary>
        private readonly List<QuestionAssignment> _questions = new();
        public IReadOnlyCollection<QuestionAssignment> Questions => _questions.AsReadOnly();

        /// <summary>
        /// Navigation property the related InterviewRating.
        /// </summary>
        private readonly List<InterviewRating> _answers = new();
        public IReadOnlyCollection<InterviewRating> Answers => _answers.AsReadOnly();

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        private TechnicalInterview() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method tu create and schedule a new TechnicalInterview.
        /// </summary>
        public static TechnicalInterview Schedule(Guid testRequestId, Guid examinerId, DateTime date)
        {
            return new TechnicalInterview
            {
                TestRequestId = testRequestId,
                ExaminerId = examinerId,
                ScheduledAt = date
            };
        }

        /// <summary>
        /// Method to update the scheduled date.
        /// </summary>
        public void UpdateScheduledDate(DateTime date) => ScheduledAt = date;

        /// <summary>
        /// Method to marks the TechnicalInterview as completed and registers the final score, feedback and recommandation.
        /// </summary>
        public void Complete(decimal score, string feedback, EInterviewRecommendation recommendation)
        {
            Score = score;
            Feedback = feedback;
            Recommendation = recommendation;
        }

        /// <summary>
        /// Updates the examiner assigned to this assessment.
        /// </summary>
        public void UpdateExaminer(Guid newExaminerId) => ExaminerId = newExaminerId;

        /// <summary>
        /// Method to add Question on the session.
        /// </summary>
        public void AddQuestion(Guid questionId, int order)
        {
            if (_questions.Any(q => q.QuestionId == questionId)) return;
            _questions.Add(new QuestionAssignment(questionId, order));
        }

        /// <summary>
        /// Method to remove Question on the session.
        /// </summary>
        public void RemoveQuestion(Guid questionId)
        {
            _questions.RemoveAll(q => q.QuestionId == questionId);
        }

        /// <summary>
        /// Method to update Questions of the session.
        /// </summary>
        public void UpdateQuestions(IEnumerable<Guid> questionIds)
        {
            _questions.Clear();
            int order = 1;
            foreach (var id in questionIds)
                AddQuestion(id, order++);
        }

        /// <summary>
        /// Method to assign questions, use to populate questions from QcmAnswers.
        /// </summary>
        public void AssignQuestions(IEnumerable<Guid> questionIds)
        {
            if (_questions.Any()) return;
            UpdateQuestions(questionIds);
        }
    }
}
