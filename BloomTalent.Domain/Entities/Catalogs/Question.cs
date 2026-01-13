using BloomTalent.Shared.Kernel.DDD;

namespace BloomTalent.Domain.Entities.Catalogs
{
    /// <summary>
    /// Represents a question stored in the central bank.
    /// </summary>
    public class Question : AggregateRoot
    {
        /// <summary>
        /// Gets or sets the foreign key to the relevant Topic (specialization > technology).
        /// </summary>
        public Guid TopicId { get; private set; }

        /// <summary>
        /// Gets or sets the foreign key to the pedagogical content.
        /// </summary>
        public Guid? PedagogicalContentId { get; private set; }

        /// <summary>
        /// Gets or sets the type of question.
        /// </summary>
        public EQuestionType Type { get; private set; }

        /// <summary>
        /// Gets or sets the question's diffuclty level.
        /// </summary>
        public EQuestionDifficulty Difficulty { get; private set; }

        /// <summary>
        /// Gets or sets the question's title.
        /// </summary>
        public string Title { get; private set; } = string.Empty;

        /// <summary>
        /// Gets or sets the question's content.
        /// </summary>
        public string Content { get; private set; } = string.Empty;

        /// <summary>
        /// Gets or sets the question's expected answer hint (usefull for types OpenEnded and Interview).
        /// </summary>
        public string? ExpectedAnswerHint { get; private set; }

        /// <summary>
        /// The navigation property to the AnswerOption.
        /// </summary>

        private readonly List<AnswerOption> _options = new();
        public IReadOnlyCollection<AnswerOption> Options => _options.AsReadOnly();

        /// <summary>
        /// Parameterless constructor required by Entity Framework Core.
        /// </summary>
        private Question() : base(Guid.NewGuid()) { }

        /// <summary>
        /// Method to create a new Question.
        /// </summary>
        public static Question Create
        (
            Guid topicId,
            EQuestionType type,
            string title,
            string content,
            EQuestionDifficulty difficulty,
            Guid? pedagogicalContentId = null,
            string? expectedHint = null
        )
        {
            return new Question
            {
                TopicId = topicId,
                Type = type,
                Title = title,
                Content = content,
                Difficulty = difficulty,
                PedagogicalContentId = pedagogicalContentId,
                ExpectedAnswerHint = expectedHint
            };
        }

        /// <summary>
        /// Method to create a add new AnswerOption.
        /// </summary>
        public void AddOption(string text, bool isCorrect)
        {
            if (Type != EQuestionType.Qcm)
                throw new InvalidOperationException("Seules les questions de type QCM peuvent avoir des options.");

            _options.Add(AnswerOption.Create(Id, text, isCorrect));
        }

        /// <summary>
        /// Method to set a PedagogicalContent.
        /// </summary>
        public void SetPedagogicalContent(Guid? contentId) => PedagogicalContentId = contentId;
    }
}
