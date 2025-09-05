using lng_api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace lng_api.Configurations
{
    public class NotificationConfiguration : BaseConfiguration<Notification>
    {
        public override void Configure(EntityTypeBuilder<Notification> builder)
        {
            base.Configure(builder);
            builder.HasKey(x => x.NotificationId);
            builder.HasIndex(x => x.IsViewed);
            builder.Property(x => x.IsViewed).HasDefaultValue(false);
        }
    }
}
