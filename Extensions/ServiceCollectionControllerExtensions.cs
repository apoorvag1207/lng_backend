using lng_api.Controllers;

namespace lng_api.Extensions
{
    public static class ServiceCollectionControllerExtensions
    {
        public static void RegisterControllers(this ServiceCollection services)
        {
            services.AddScoped<UserController>();
            services.AddScoped<ArticleController>();
            services.AddScoped<SavedArticleController>();
            services.AddScoped<NotificationSettingController>();
            services.AddScoped<NotificationController>();
            services.AddScoped<ReactionController>();
            services.AddScoped<ReportedArticleController>();
        }
    }
}
