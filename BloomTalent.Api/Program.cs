using BloomTalent.Application.Core.Pipeline;
using BloomTalent.Api.Services; // Assuming CustomMediator and DateTimeProvider are here
using BloomTalent.Infrastructure.Data; // For AddInfrastructureData()
using Scrutor;
using BloomTalent.Application.Core.Interfaces.TinyMediator; // For automatic scanning of Handlers and Validators

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// Add services to the container.

// --- 1. ENREGISTREMENT DE L'INFRASTRUCTURE (PostgreSQL & Repositories) ---
// L'API a une référence vers Infrastructure.Data. Le code est dans l'Infrastructure, l'appel est dans l'API.
builder.Services.AddInfrastructureData(configuration);

// --- 2. ENREGISTREMENT DE LA COUCHE APPLICATION (Handlers, Validators, Services Communs) ---
// Define assemblies to scan for Handlers and Validators
var applicationAssemblies = new[]
{
    // Application.Core (pour les services génériques, si besoin)
    typeof(IMediator).Assembly,
    typeof(BloomTalent.Application.Candidacy.Interfaces.ICandidacyRepository).Assembly, 
    typeof(BloomTalent.Application.Identity.Interfaces.IUserRepository).Assembly,
    typeof(BloomTalent.Application.Testing.Interfaces.IQuestionRepository).Assembly,
    typeof(BloomTalent.Application.Notifications.Interfaces.INotificationRepository).Assembly,
};

foreach (var assembly in applicationAssemblies)
{
    // A. Enregistrement des Handlers (CQRS)
    builder.Services.Scan(scan => scan
    .FromAssemblies(assembly)
    .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<>)))
    .AsImplementedInterfaces()
    .WithScopedLifetime());

    builder.Services.Scan(scan => scan
        .FromAssemblies(assembly)
        .AddClasses(classes => classes.AssignableTo(typeof(IQueryHandler<,>)))
        .AsImplementedInterfaces()
        .WithScopedLifetime());

    // B. Enregistrement des Validateurs (FluentValidation)
    builder.Services.Scan(scan => scan
        .FromAssemblies(assembly)
        .AddClasses(classes => classes.AssignableTo(typeof(FluentValidation.IValidator<>)))
        .AsImplementedInterfaces()
        .WithScopedLifetime());
}

// --- 3. ENREGISTREMENT DU MEDIATOR ET DU PIPELINE ---
// Enregistrement de l'implémentation concrète du Mediator custom
builder.Services.AddScoped<IMediator, Mediator>();

// Application du Decorator de Validation (Pipeline)
builder.Services.Decorate(typeof(ICommandHandler<>), typeof(ValidationCommandHandlerDecorator<>));

// ... Autres configurations de l'API (Controllers, Swagger, Cors, etc.)
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
