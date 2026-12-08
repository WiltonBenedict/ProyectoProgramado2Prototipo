using Microsoft.Extensions.Logging;
using ProyectoProgramado2Grupo4.Services;

namespace ProyectoProgramado2Grupo4
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });
            builder.Services.AddScoped<CarreraServices>();
            builder.Services.AddScoped<CursoServices>();
            builder.Services.AddScoped<CarreraCursoServices>();
            builder.Services.AddScoped<EstudianteServices>();
            builder.Services.AddScoped<GrupoServices>();
            builder.Services.AddScoped<MatriculaServices>();
            builder.Services.AddScoped<PeriodoServices>();
            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
