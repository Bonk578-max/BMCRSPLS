using RPSLSApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<RPSLSServices>();

builder.Services.AddCors(options =>
{
   options.AddPolicy("CorsRPSLSPolicy", policy =>
   {
    policy.WithOrigins("https://polite-coast-0e5ca661e.6.azurestaticapps.net", "http://polite-coast-0e5ca661e.6.azurestaticapps.net", "https://polite-coast-0e5ca661e.6.azurestaticapps.net/", "http://polite-coast-0e5ca661e.6.azurestaticapps.net/", "rpslsgamebe-ashvazctccbhg5c5.westus3-01.azurewebsites.net", "rpslsgamebe-ashvazctccbhg5c5.westus3-01.azurewebsites.net/").AllowAnyHeader().AllowAnyMethod();
   }); 
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("CorsRPSLSPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
