using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using GNW_Bazaar.Core.Interface.Services;
using GNW_Bazaar.Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<INotificationService, NotificationService>();

var firebaseKeyPath = Path.Combine(builder.Environment.ContentRootPath, "firebase-key.json");

FirebaseApp.Create(new AppOptions()
{
    Credential = GoogleCredential.FromFile(firebaseKeyPath)
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();