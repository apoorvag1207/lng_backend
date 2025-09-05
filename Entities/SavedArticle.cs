using System.ComponentModel.DataAnnotations;

namespace lng_api.Entities
{
    public class SavedArticle : BaseEntity
    {
        [Key]
        public int SavedArticleId { get; set; }
        public bool? IsActive { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int ArticleId { get; set; }
        public Article Article { get; set; }
    }
}
