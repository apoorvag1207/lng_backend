using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using lng_api.Commons.Enums;

namespace lng_api.Entities
{
    public class Reaction : BaseEntity
    {
        [Key]
        public int ReactionId { get; set; }
        public bool? IsActive { get; set; }

        [Column(TypeName = ("nvarchar(50)"))]
        public ReactionType ReactionType { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int ArticleId { get; set; }
        public Article Article { get; set; }
    }
}
