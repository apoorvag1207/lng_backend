using lng_api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace lng_api.Configurations
{
    public class SavedArticleConfiguration : BaseConfiguration<SavedArticle>
    {
        public override void Configure(EntityTypeBuilder<SavedArticle> builder)
        {
            base.Configure(builder);
            builder.HasKey(x => x.SavedArticleId);
            builder.Property(x => x.IsActive).HasDefaultValue(true);
            builder.HasIndex(x => x.IsActive);
            builder.HasIndex(x => new { x.UserId, x.ArticleId }).IsUnique();
        }
    }
}
