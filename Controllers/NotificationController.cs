using lng_api.Commons;
using lng_api.Entities;
using lng_api.Models;
using lng_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace lng_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AuthorizeRoles(Commons.Enums.Role.User)]
    public class NotificationController : CrudBaseController<Notification>
    {
        private readonly INotificationService _notificationService;

    public NotificationController(INotificationService notificationService, ILogger<NotificationController> logger)
        : base(notificationService, logger)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetListOfNotifications(string include = null, string filter = null, [FromQuery] List<string> sort = null)
    {
        return await base.GetList<NotificationModel>(include, filter, sort);
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<NotificationModel>> GetNotificationById(int id, string include = null)
    {
        return await base.GetById<NotificationModel>(id, include);
    }


    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateNotification(int id, NotificationModel model)
    {
        return await base.Update<NotificationModel>(id, model);
    }
}
}
