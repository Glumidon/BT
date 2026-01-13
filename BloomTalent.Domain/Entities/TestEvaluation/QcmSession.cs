using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.TestEvaluation
{
    /// <summary>
    /// Represents the unique, non-interruptible QCM session sent to the candidate.
    /// </summary>
    public sealed class QcmSession : Entity
    {
        /// <summary>
        /// Gets or sets the foreign key to the parent TestRequest.
        /// </summary>
        public Guid TestRequestId { get; private set; }

        /// <summary>
        /// Gets or sets the secure, auto-authenticating token used by the candidate to access the QCM.
        /// </summary>
        public Guid AccessToken { get; set; }

        /// <summary>
        /// Gets or sets the final time allocated by the examiner for this specific instance (in minutes).
        /// </summary>
        public int TimeAllocatedEffectiveMinutes { get; set; }

        /// <summary>
        /// Gets or sets the final score of the session.
        /// </summary>
        public int FinalScore { get; private set; }

        /// <summary>
        /// Gets or sets the date and time when the session started.
        /// </summary>
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the candidate completed and submitted the QCM.
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Navigation property the related Questions.
        /// </summary>
        private readonly List<QuestionAssignment> _questions = new();
        public IReadOnlyCollection<QuestionAssignment> Questions => _questions.AsReadOnly();

        /// <summary>
        /// Navigation property the related CandidateAnswers.
        /// </summary>
        private readonly List<CandidateAnswer> _answers = new();
        public IReadOnlyCollection<CandidateAnswer> Answers => _answers.AsReadOnly();

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        private QcmSession() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new QcmSession.
        /// </summary>
        public static QcmSession Create(Guid testRequestId, int allocatedTime) => new() { TestRequestId = testRequestId , AccessToken = Guid.NewGuid(), TimeAllocatedEffectiveMinutes = allocatedTime };

        /// <summary>
        /// Method to add CandidateAnswer on the session.
        /// </summary>
        public void AddAnswer(Guid questionId, Guid? selectedOptionId)
        {
            _answers.Add(CandidateAnswer.Create(Id, questionId, selectedOptionId));
        }

        /// <summary>
        /// Method to add Question on the session.
        /// </summary>
        public void Complete(int score)
        {
            FinalScore = score;
            CompletedAt = DateTime.UtcNow;
        }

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
        /// Method to assign questions, use to populate questions from a template.
        /// </summary>
        public void AssignQuestions(IEnumerable<Guid> questionIds)
        {
            if (_questions.Any()) return;
            UpdateQuestions(questionIds);
        }
    }
}