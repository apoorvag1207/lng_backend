using lng_api.Commons.Enums;

namespace lng_api.Models
{
    public class ReactionModel
    {
        public int ReactionId { get; set; }
        public bool? IsActive { get; set; }

        public ReactionType ReactionType { get; set; }

        public int UserId { get; set; }
        public UserModel? User { get; set; }

        public int ArticleId { get; set; }
        public ArticleModel? Article { get; set; }
    }
}
