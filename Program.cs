using cartint_api.Configurations;
using cartint_api.Models.Entities;

var builder = WebApplication.CreateBuilder(args);

// Configuration setup
builder.Configuration
    .AddAppConfiguration(builder.Environment)
    .AddSecrets(builder.Environment, builder.Configuration);

// Retrieved secrets from configuration
var fromAddress = builder.Configuration["Email-FromAddress"];
var fromName = builder.Configuration["Email-FromName"];
var smtpPassword = builder.Configuration["Email-SmtpPassword"];
var smtpHost = builder.Configuration["Email-SmtpHost"];
var smtpPort = int.Parse(builder.Configuration["Email-SmtpPort"]);
var dbConnectionString = builder.Configuration["ConnectionStrings-CarTintProd"];
var keyCloakRealmUrl = builder.Configuration["KeyCloak-RealmUrl"];
Console.WriteLine($"KeyCloak-RealmUrl: {keyCloakRealmUrl}");
builder.Services
    .AddMvcServices()
    .AddDatabaseServices(dbConnectionString, builder.Environment)
    .AddInfrastructureServices(builder.Configuration)
    .AddEmailServices(fromAddress, fromName, smtpPassword, smtpHost, smtpPort)
    .AddControllerServices()
    .AddUnitOfWork<CarTintContext>()
    .AddCoreServices()
    .AddCoreRepositories()
    .AddResponseBuilders()
    .AddValidators()
    .AddValidationRules()
    .AddAutoMappers()
    .AddSignalRServices(builder.Environment)
    .AddJwtAuthentication(keyCloakRealmUrl)
    .AddCustomCors()
    .AddResponseCompressionServices()
    .AddGraphQLServices()
    .AddMemoryCache();


var app = builder.Build();
app.ConfigureMiddleware();


app.Run();
