using Finneo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Registra o FiiService via DI
builder.Services.AddSingleton<FiiService>();
builder.Services.AddSingleton<FiduciarioService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
