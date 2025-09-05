using lng_api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace lng_api.Configurations
{
    public class NotificationSettingConfiguration : BaseConfiguration<NotificationSetting>
    {
        public override void Configure(EntityTypeBuilder<NotificationSetting> builder)
        {
            base.Configure(builder);
            builder.HasKey(x => x.NotificationSettingId);
            builder.Property(x => x.ReceiveEmails).HasDefaultValue(false);
        }
    }
}
