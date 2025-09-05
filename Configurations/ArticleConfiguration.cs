using lng_api.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace lng_api.Configurations
{
    public class ArticleConfiguration : BaseConfiguration<Article>
    {
        public override void Configure(EntityTypeBuilder<Article> builder)
        {
            base.Configure(builder);
            builder.HasKey(x => x.ArticleId);
            builder.HasIndex(x => x.Category);
            builder.HasIndex(x => x.IsDeleted);
            builder.HasIndex(x => x.ArticleTitle);
            builder.HasIndex(x => x.CreatedDateTime);
            builder.HasMany(x => x.SavedArticles).WithOne(x => x.Article).HasForeignKey(x => x.ArticleId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
            builder.HasMany(x => x.ReactedArticles).WithOne(x => x.Article).HasForeignKey(x => x.ArticleId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
            builder.HasMany(x => x.Notifications).WithOne(x => x.Article).HasForeignKey(x => x.ArticleId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
            builder.HasOne(x => x.User).WithMany(x => x.Articles).HasForeignKey(x => x.UserId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
            builder.HasMany(x => x.ReportedArticles).WithOne(x => x.Article).HasForeignKey(x => x.ArticleId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
        }
    }
}
