using ApiExamenAzureJOR.Data;
using ApiExamenAzureJOR.Helpers;
using ApiExamenAzureJOR.Repositories;
using ApiExamenAzureJOR.Services;
using Azure.Security.KeyVault.Secrets;
using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Obtener Keys de Azure
builder.Services.AddAzureClients(factory =>
{
    factory.AddSecretClient(builder.Configuration.GetSection("KeyVault"));
});

SecretClient secretClient = builder.Services.BuildServiceProvider().GetService<SecretClient>();
KeyVaultSecret sqlSecret = await secretClient.GetSecretAsync("AzureDbConnection");
string connectionString = sqlSecret.Value;

KeyVaultSecret cypherKeySecret = await secretClient.GetSecretAsync("Cypher--Key");
string cypherKey = cypherKeySecret.Value;
HelperCryptography.Initialize(cypherKey);


KeyVaultSecret audienceSecret = await secretClient.GetSecretAsync("ApiOAuthToken--Audience");
string audience = audienceSecret.Value;
KeyVaultSecret issuerSecret = await secretClient.GetSecretAsync("ApiOAuthToken--Issuer");
string issuer = issuerSecret.Value;
KeyVaultSecret secretkeySecret = await secretClient.GetSecretAsync("ApiOAuthToken--SecretKey");
string secretkey = secretkeySecret.Value;
HelperActionOAuthService oAuthHelper = new HelperActionOAuthService(issuer, audience, secretkey);
builder.Services.AddSingleton<HelperActionOAuthService>(oAuthHelper);
builder.Services.AddAuthentication(oAuthHelper.GetAuthenticationSchema()).AddJwtBearer(oAuthHelper.GetJwtBearerOptions());

KeyVaultSecret storageSecret = await secretClient.GetSecretAsync("StorageAccount");
string azureKeys = storageSecret.Value;
BlobServiceClient blobServiceClient = new BlobServiceClient(azureKeys);
builder.Services.AddTransient<BlobServiceClient>(x => blobServiceClient);
builder.Services.AddTransient<ServiceStorageBlobs>(x => new ServiceStorageBlobs(blobServiceClient, azureKeys));

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddTransient<UsuariosRepository>();
builder.Services.AddTransient<CubosRepository>();
builder.Services.AddTransient<PedidosRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", context =>
{
    context.Response.Redirect("/scalar");
    return Task.CompletedTask;
});

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
