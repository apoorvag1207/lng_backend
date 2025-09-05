using lng_api.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace lng_api.Configurations
{
    public class ReportedArticleConfiguration : BaseConfiguration<ReportedArticle>
    {
        public override void Configure(EntityTypeBuilder<ReportedArticle> builder)
        {
            base.Configure(builder);
            builder.HasKey(x => x.ArticleReportId);
            builder.HasIndex(x => new { x.UserId, x.ArticleId }).IsUnique();
        }
    }
}
