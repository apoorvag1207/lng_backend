using lng_api.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace lng_api.Configurations
{
    public class ArticleCategoryConfiguration : BaseConfiguration<ArticleCategory>
    {
        public override void Configure(EntityTypeBuilder<ArticleCategory> builder)
        {
            base.Configure(builder);
            builder.HasKey(x => x.ArticleCategoryId);
            builder.HasIndex(x => x.IsHidden);
        }
    }
}
