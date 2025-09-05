using lng_api.Commons.Enums;

namespace lng_api.Models
{
    public class ArticleCategoryModel
    {
        public int ArticleCategoryId { get; set; }
        public Category Category { get; set; }
        public bool IsHidden { get; set; }
    }
}
