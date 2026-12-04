using DSW1_T2_LEZAMA_VILELA_SLY.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<PasajesRepositorio>();

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();

app.Run();