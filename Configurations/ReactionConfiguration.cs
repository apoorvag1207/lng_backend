using lng_api.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace lng_api.Configurations
{
    public class ReactionConfiguration : BaseConfiguration<Reaction>
    {
        public override void Configure(EntityTypeBuilder<Reaction> builder)
        {
            base.Configure(builder);
            builder.HasKey(x => x.ReactionId);
            builder.HasIndex(x => x.IsActive);
            builder.HasIndex(x => x.ReactionType);
            builder.HasIndex(x => new { x.UserId, x.ArticleId }).IsUnique();
        }
    }
}
