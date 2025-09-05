using lng_api.Configurations;
using lng_api.Entities;
using Microsoft.EntityFrameworkCore;

namespace lng_api
{
    public class AppGlobalContext : DbContext
    {
        public AppGlobalContext(DbContextOptions<AppGlobalContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<SavedArticle> SavedArticles { get; set; }
        public DbSet<Reaction> ReactedArticles { get; set; }
        public DbSet<NotificationSetting> NotificationSettings { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<ReportedArticle> ReportedArticles { get; set; }
        public DbSet<ArticleCategory> ArticleCategories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new SavedArticleConfiguration());
            modelBuilder.ApplyConfiguration(new ReactionConfiguration());
            modelBuilder.ApplyConfiguration(new NotificationSettingConfiguration());
            modelBuilder.ApplyConfiguration(new NotificationConfiguration());
            modelBuilder.ApplyConfiguration(new ArticleConfiguration());
            modelBuilder.ApplyConfiguration(new ReportedArticleConfiguration());
            modelBuilder.ApplyConfiguration(new ArticleCategoryConfiguration());
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.ModifiedDateTime = DateTime.UtcNow;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
