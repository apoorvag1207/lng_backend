using lng_api.Repositories.Interfaces;
using lng_api.Repositories;

namespace lng_api.Extensions
{
    public static class ServiceCollectionRepositoryExtensions
    {
        public static IServiceCollection RegisterRepositories(this IServiceCollection services)
        {
            services.AddScoped<IArticleRepository, ArticleRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<INotificationSettingRepository, NotificationSettingRepository>();
            services.AddScoped<ISavedArticleRepository, SavedArticleRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IReactionRepository, ReactionRepository>();
            services.AddScoped<IReportedArticleRepository, ReportedArticleRepository>();
            services.AddScoped<IArticleCategoryRepository, ArticleCategoryRepository>();
            return services;
        }
    }
}
