using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.Catalogs
{
    /// <summary>
    /// Represents a possible answer option for a multiple-choice question.
    /// </summary>
    public class AnswerOption : Entity
    {
        /// <summary>
        /// Gets or sets the foreign key to the parent Question.
        /// </summary>
        public Guid QuestionId { get; set; }

        /// <summary>
        /// Gets or sets the text content of the option.
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether this option is the correct answer.
        /// </summary>
        public bool IsCorrect { get; set; }

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        private AnswerOption() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new AnswerOption.
        /// </summary>
        internal static AnswerOption Create(Guid questionId, string text, bool isCorrect)
        {
            return new AnswerOption
            {
                QuestionId = questionId,
                Text = text,
                IsCorrect = isCorrect
            };
        }
    }
}
