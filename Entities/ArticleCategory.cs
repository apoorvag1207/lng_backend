using lng_api.Commons.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace lng_api.Entities
{
    public class ArticleCategory : BaseEntity
    {
        [Key]
        public int ArticleCategoryId { get; set; }

        [Column(TypeName = ("nvarchar(50)"))]
        public Category Category { get; set; }
        public bool IsHidden { get; set; }
    }
}
