using ClientAuthentication;
using Ghtk.Api.AuthenticationHandler;
using Ghtk.Api.Bootstraping;
using Ghtk.Authorization;
using Ghtk.Repository.Abstractions;
using Ghtk.Repository.MongoDb;

var builder = WebApplication.CreateBuilder(args);

IClientSourceAuthenticationHandler clientSourceAuthenticationHandler = new RemoteAuthenticationHandler(builder.Configuration["RemoteAuthenticationServiceUrl"] ?? throw new InvalidOperationException("RemoteAuthenticationServiceUrl is not configured."));

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "XClientSource";
    options.DefaultChallengeScheme = "XClientSource";
}).AddXClientSourceAuthentication(options =>
{
    options.ClientValidator = (clientSource, token, principal) =>
    {
        return clientSourceAuthenticationHandler.Validate(clientSource);
    };
    options.SecretKey = builder.Configuration["IssuerSigninKey"] ?? string.Empty;
});

builder.Services.AddMongoDbClient();
builder.Services.AddScoped<IOrderRepository, MongoDbOrderRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();