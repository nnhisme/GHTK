using Ghtk.Authorization;

var builder = WebApplication.CreateBuilder(args);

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
        // Implement your validation logic here
        // For example, you can check if the client source is in a list of allowed sources
        var allowedSources = new List<string> { "source1", "source2" };
        return allowedSources.Contains(clientSource ?? string.Empty);
    };
    options.SecretKey = builder.Configuration["IssuerSigninKey"] ?? string.Empty;
});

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