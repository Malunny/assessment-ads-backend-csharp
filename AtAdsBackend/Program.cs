    using AtAdsBackend;
    using AtAdsBackend.Servicos;
    using Microsoft.AspNetCore.Authentication.Cookies;
    using Microsoft.EntityFrameworkCore;

    var builder = WebApplication.CreateBuilder(args);

    Projeto.Diretorio = builder.Environment.ContentRootPath;

    // Add services to the container.
    builder.Services.AddRazorPages();
    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
            options.LoginPath = "/login";
            options.AccessDeniedPath = "/login";
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
        });
    
    builder.Services.AddAuthorization();
    builder.Services.AddDbContext<ContextoDados>();
    builder.Services.AddTransient<ClienteServico>();
    builder.Services.AddTransient<PacoteTuristicoServico>();
    builder.Services.AddTransient<ReservaServico>();
    builder.Services.AddTransient<DestinoServico>();
    builder.Services.AddTransient<MensagemServico>();
    builder.Services.AddTransient<DescontoServico>();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    app.UseHttpsRedirection();

    app.UseRouting();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapStaticAssets();
    app.MapRazorPages()
        .WithStaticAssets();

    app.Run();

    public static class Projeto
    {
        public static string Diretorio = "";
    }