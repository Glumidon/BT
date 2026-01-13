namespace BloomTalent.Infrastructure.Persistence.Seed
{
    public static class BloomTalentInitializer
    {
        //public static async Task SeedAsync(BloomTalentContext context)
        //{
        //    if (await context.Specializations.AnyAsync()) return;

        //    var jsonData = await File.ReadAllTextAsync("catalog.json");
        //    var catalog = JsonSerializer.Deserialize<List<CatalogImportDto>>(jsonData, new JsonSerializerOptions
        //    {
        //        PropertyNameCaseInsensitive = true
        //    });

        //    if (catalog == null) return;

        //    foreach (var specDto in catalog)
        //    {
        //        var specialization = new Specialization(Guid.NewGuid(), specDto.Name);
        //        context.Specializations.Add(specialization);

        //        foreach (var techDto in techDto.Technologies)
        //        {
        //            var tech = new Technology(Guid.NewGuid(), specialization.Id, techDto.Name);
        //            context.Technologies.Add(tech);

        //            foreach (var topicDto in techDto.Topics)
        //            {
        //                var topic = new Topic(Guid.NewGuid(), tech.Id, topicDto.Name);
        //                context.Topics.Add(topic);

        //                foreach (var qDto in topicDto.Questions)
        //                {
        //                    // 1. Gérer le contenu pédagogique
        //                    Guid? pedId = null;
        //                    if (qDto.PedagogicalContent != null)
        //                    {
        //                        var ped = new PedagogicalContent(Guid.NewGuid(), qDto.PedagogicalContent.Title, qDto.PedagogicalContent.Body);
        //                        context.PedagogicalContents.Add(ped);
        //                        pedId = ped.Id;
        //                    }

        //                    // 2. Créer la question (Mapping Enum Manuel pour le Type/Diff)
        //                    var type = Enum.Parse<EQuestionType>(qDto.Type, true);
        //                    var diff = Enum.Parse<EDifficulty>(qDto.Difficulty, true);

        //                    var question = new Question(Guid.NewGuid(), topic.Id, qDto.Label, type, diff, pedId);
        //                    context.Questions.Add(question);

        //                    // 3. Ajouter les options si QCM
        //                    if (qDto.Options != null && type == EQuestionType.Qcm)
        //                    {
        //                        int order = 1;
        //                        foreach (var optDto in qDto.Options)
        //                        {
        //                            var option = new AnswerOption(Guid.NewGuid(), question.Id, optDto.Text, optDto.IsCorrect, order++);
        //                            context.AnswerOptions.Add(option);
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    await context.SaveChangesAsync();
        //}

        //private static async Task SeedIdentity(BloomTalentContext context)
        //{
        //    string jsonData = await File.ReadAllTextAsync("identity.json");
        //    var catalog = JsonSerializer.Deserialize<List<CatalogImportDto>>(jsonData, new JsonSerializerOptions
        //    {
        //        PropertyNameCaseInsensitive = true
        //    });
        //}
    }
}
