using FluentValidation;
using InvoiceBillManagement.Application.Interfaces;
using InvoiceBillManagement.Application.Services;
using InvoiceBillManagement.Application.Validators;
using InvoiceBillManagement.Domain.Entities;
using InvoiceBillManagement.Domain.Interfaces;
using InvoiceBillManagement.GraphQL.Mutation;
using InvoiceBillManagement.GraphQL.Query;
using InvoiceBillManagement.GraphQL.Subscription;
using InvoiceBillManagement.Infrastructure.Database;
using InvoiceBillManagement.Infrastructure.Repositories;
using InvoiceBillManagement.Infrastructure.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));


builder.Services.AddSingleton<MongoDbContext>();
builder.Services.AddScoped<IInvoiceCommandRepository, InvoiceCommandRepositories>();
builder.Services.AddScoped<IInvoiceQueryRepository, InvoiceQueryRepositories>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IValidator<Invoice>, InvoiceValidator>();
builder.Services.AddScoped<InvoiceQuery>();
builder.Services.AddScoped<InvoiceMutation>();



builder.Services
    .AddGraphQLServer()
    .AddQueryType<InvoiceQuery>()
    .AddMutationType<InvoiceMutation>()
    .AddSubscriptionType<InvoiceSubscription>()
    .AddFiltering()
    .AddSorting()
    .AddInMemorySubscriptions()
    .ModifyRequestOptions(opt => opt.IncludeExceptionDetails = true);

var app = builder.Build();


app.UseHttpsRedirection();
app.UseRouting();

app.UseWebSockets();
app.MapGraphQL("/graphql");


app.Run();
