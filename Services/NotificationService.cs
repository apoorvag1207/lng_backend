using AutoMapper;
using lng_api.Entities;
using lng_api.Models;
using lng_api.Repositories.Interfaces;
using lng_api.Services.Interfaces;

namespace lng_api.Services
{
    public class NotificationService : CrudBaseService<Notification>, INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IArticleCategoryService _articleCategoryService;

        public NotificationService(INotificationRepository notificationRepository, IArticleCategoryService articleCategoryService, IMapper mapper, ILogger<NotificationService> logger)
            : base (notificationRepository, mapper, logger)
        {
            _notificationRepository = notificationRepository;
            _articleCategoryService = articleCategoryService;
        }

        protected override List<string> ModifiableProperties => new()
        {
            nameof(Notification.IsViewed),
        };

        public async Task<List<TModel>> GetList<TModel>(string include = null, string filter = null, List<string> sort = null, System.Linq.Expressions.Expression<Func<Notification, bool>> predicate = null)
        {
            var enabledCategories = (await _articleCategoryService.GetList<ArticleCategoryModel>(predicate: x => x.IsHidden == false))
                .Select(x => x.Category)
                .ToList();

            System.Linq.Expressions.Expression<Func<Notification, bool>> basePredicate = x => x.Article.IsHidden == false && enabledCategories.Contains(x.Article.Category);

            return await base.GetList<TModel>(include, filter, sort, basePredicate);
        }
    }
}
