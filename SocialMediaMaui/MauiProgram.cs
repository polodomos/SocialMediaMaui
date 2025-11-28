using CommunityToolkit.Maui;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Refit;
using SocialMediaMaui.Apis;
using SocialMediaMaui.Pages;
using SocialMediaMaui.Services;
using SocialMediaMaui.Shared;
using SocialMediaMaui.ViewModels;
using Syncfusion.Maui.Core.Hosting;

namespace SocialMediaMaui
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
                    //fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    //fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");

                    fonts.AddFont("Ubuntu-Regular.ttf", "UbuntuRegular");
                    fonts.AddFont("Ubuntu-Bold.ttf", "UbuntuBold");
                })
                .UseMauiCommunityToolkit()
                .ConfigureSyncfusionCore();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<AuthService>();

            builder.Services.AddTransient<LoginViewModel>()
                .AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterViewModel>()
                .AddTransient<RegisterPage>();

            builder.Services.AddTransient<SavePostViewModel>()
                .AddTransient<AddPostPage>();

            builder.Services.AddSingleton<HomeViewModel>()
                .AddSingleton<HomePage>();

            builder.Services.AddTransient<DetailsViewModel>()
                    .AddTransient<PostDetailsPage>();

            builder.Services.AddTransient<ProfileViewModel>()
                .AddTransient<ProfilePage>();

            builder.Services.AddTransient<NotificationViewModel>()
                .AddTransient<NotificationPage>();

            builder.Services.AddSingleton<RealtimeUpdatesService>();

            ConfigureRefit(builder.Services);
            return builder.Build();
        }

        private static void ConfigureRefit(IServiceCollection services)
        {
            //var baseApiUrl = "https://wxqpk1df-7091.inc1.devtunnels.ms";

            services.AddRefitClient<IAuthApi>()
                .ConfigureHttpClient(SetHttpClient);

            services.AddRefitClient<IPostsApi>(GetRefitSettings)
                .ConfigureHttpClient(SetHttpClient);

            services.AddRefitClient<IUserApi>(GetRefitSettings)
                .ConfigureHttpClient(SetHttpClient);

            void SetHttpClient(HttpClient httpClient) => httpClient.BaseAddress = new Uri(AppConstants.ApiBaseUrl);

            RefitSettings GetRefitSettings(IServiceProvider sp)
            {
                var authService = sp.GetRequiredService<AuthService>();
                return new RefitSettings
                {
                    AuthorizationHeaderValueGetter = (_, __) =>
                    Task.FromResult(authService.Token ?? ""),
                };
            }
        }
    }

}
