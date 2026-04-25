using Microsoft.EntityFrameworkCore;
using HotChocolate;
using HotChocolate.AspNetCore;
using HotChocolate.Subscriptions;
using PlanOps.Infrastructure;
using PlanOps.GraphQL;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Database
builder.Services.AddDbContext<PlanDbContext>(options =>
    options.UseSqlite("Data Source=planops.db"));

// MediatR
builder.Services.AddMediatR(typeof(Program).Assembly);

// GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddSubscriptionType<Subscription>()
    .AddInMemorySubscriptions();
// Ensure resolver types that depend on scoped services are registered with scoped lifetime
builder.Services.AddScoped<Mutation>();
builder.Services.AddScoped<Query>();
builder.Services.AddScoped<Subscription>();
// Register GraphQL types for read models
builder.Services.AddSingleton<ObjectType<PlanOps.Application.ReadModels.PlanReadModel>, PlanOps.GraphQL.PlanReadModelType>();
builder.Services.AddSingleton<ObjectType<PlanOps.Application.ReadModels.PlanStepReadModel>, PlanOps.GraphQL.PlanStepReadModelType>();

// Register query handlers (read side)
// Query handlers will be discovered and registered by MediatR

var app = builder.Build();

// Ensure database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PlanDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseWebSockets();

}

// Do not force HTTPS in development environment
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();
app.MapGraphQL();

app.Run();
