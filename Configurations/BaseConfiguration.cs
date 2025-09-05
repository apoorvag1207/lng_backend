using lng_api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace lng_api.Configurations
{
    public class BaseConfiguration<TEntity> : IEntityTypeConfiguration<TEntity> where TEntity : BaseEntity
    {
        protected static string Pluralize()
        {
            var name = typeof(TEntity).Name;

            if (name.EndsWith("y"))
                return name.Substring(0, name.Length - 1) + "ies";

            if (name.EndsWith("s") || name.EndsWith("sh") || name.EndsWith("ch") || name.EndsWith("x") || name.EndsWith("z"))
                return name + "es";

            return name + "s";
        }

        protected bool SetTableName { get; set; } = true;

        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            if (SetTableName)
            {
                builder.ToTable(Pluralize());
            }

            builder.Property(x => x.CreatedDateTime).HasDefaultValueSql("getutcdate()").ValueGeneratedOnAdd();
            builder.Property(x => x.ModifiedDateTime).HasDefaultValueSql("getutcdate()");
        }
    }
}
