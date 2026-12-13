using GestionB2B.Services;
using GestionB2B.Grpc;
using GestionB2B.Hubs;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddGrpc();
builder.Services.AddSignalR();

builder.Services.AddGrpcClient<
    ResumenClienteGrpc.ResumenClienteGrpcClient>(options =>
    {
        options.Address = new Uri(
            builder.Configuration["Grpc:Direccion"]
            ?? "https://localhost:7038");
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registro de la capa de servicios B2B (Inyección de Dependencias - RNF03)
builder.Services.AddScoped<GestionB2B.Services.IGestionB2BService, GestionB2B.Services.GestionB2BService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapGrpcService<ResumenClienteGrpcService>();

app.MapGrpcService<ResumenClienteGrpcService>();

app.MapHub<NotificacionesHub>("/notificacionesHub");
app.Run();