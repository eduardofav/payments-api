using PagosAPI.ExternalServices;
using PagosAPI.Services;

var builder = WebApplication.CreateBuilder(args);


const string CorsPolicy = "AllowAngular";
builder.Services.AddCors(o =>
{
    o.AddPolicy(CorsPolicy, p =>
        p.WithOrigins("http://localhost:4200", "http://127.0.0.1:4200")
         .AllowAnyHeader()
         .AllowAnyMethod()
    );
});

builder.Services.AddControllers().AddJsonOptions(opts =>
{
    opts.JsonSerializerOptions.PropertyNamingPolicy = null;
    opts.JsonSerializerOptions.DictionaryKeyPolicy = null;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<PaymentFactory>();
builder.Services.AddScoped<IPayment, CazaPagosService>();
builder.Services.AddScoped<CazaPagosService>();
builder.Services.AddScoped<IPayment, PagaFacilService>();
builder.Services.AddScoped<PagaFacilService>();

var app = builder.Build();



app.UseHttpsRedirection();

app.UseCors(CorsPolicy);

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();