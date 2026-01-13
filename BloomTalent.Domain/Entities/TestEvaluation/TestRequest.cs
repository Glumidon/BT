using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.TestEvaluation
{
    /// <summary>
    /// Represents the entire evaluation process for a single candidate profile.
    /// </summary>
    public sealed class TestRequest : AggregateRoot
    {
        /// <summary>
        /// The foreign key of the Candidate being evaluated.
        /// </summary>
        public Guid CandidateId { get; private set; }

        /// <summary>
        /// The foreign key of the Recruiter who initiated the request.
        /// </summary>
        public Guid RecruiterId { get; private set; }

        /// <summary>
        /// The foreign key of the Technology.
        /// </summary>
        public Guid TechnologyId { get; private set; }

        /// <summary>
        /// The status of the current test request.
        /// </summary>
        public ETestStatus Status { get; private set; }

        /// <summary>
        /// The creation date of the test request.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Optional notes provided by the Recruiter upon creation.
        /// </summary>
        public string? RecruiterNotes { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public QcmSession? QcmSession { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public TechnicalInterview? TechnicalInterview { get; private set; }

        /// <summary>
        /// The examiner's final summary and recommendation.
        /// </summary>
        public string? FinalConclusion { get; private set; }

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        private TestRequest() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new Question.
        /// </summary>
        public static TestRequest Create(Guid candidateId, Guid recruiterId, Guid TechnologyId, string? notes = null)
        {
            return new TestRequest
            {
                CandidateId = candidateId,
                RecruiterId = recruiterId,
                TechnologyId = TechnologyId,
                Status = ETestStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                RecruiterNotes = notes
            };
        }

        /// <summary>
        /// Method to update Status.
        /// </summary>
        public void UpdateStatus(ETestStatus status) => Status = status;

        /// <summary>
        /// Method to set the RecruiterNotes.
        /// </summary>
        public void UpdateNotes(string notes) => RecruiterNotes = notes;

        /// <summary>
        /// Method to set the FinalConclusion.
        /// </summary>
        public void SetFinalConclusion(string conclusion) => FinalConclusion = conclusion;

        /// <summary>
        /// Method to update the QcmSession's questions.
        /// </summary>
        public void UpdateQcmContent(IEnumerable<Guid> newQuestionIds)
        {
            if (Status != ETestStatus.Pending)
                return;

            QcmSession?.UpdateQuestions(newQuestionIds);
        }

        /// <summary>
        /// Method to update the TechnicalInterview's questions.
        /// </summary>
        public void UpdateInterviewContent(IEnumerable<Guid> newQuestionIds)
        {
            if (Status != ETestStatus.InterviewScheduled)
                return;

            TechnicalInterview?.UpdateQuestions(newQuestionIds);
        }
    }
}
