using lng_api.Commons.Utils;
using lng_api.Services.Interfaces;
using lng_api.Services;

namespace lng_api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IArticleService, ArticleService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<INotificationSettingService, NotificationSettingService>();
            services.AddScoped<ISavedArticleService, SavedArticleService>();
            services.AddScoped<IUserService, UserService>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddScoped<IReactionService, ReactionService>();
            services.AddScoped<IReportedArticleService, ReportedArticleService>();
            services.AddScoped<IArticleCategoryService, ArticleCategoryService>();
            services.AddScoped<JwtTokenGenerator>();
            return services;
        }
    }
}
