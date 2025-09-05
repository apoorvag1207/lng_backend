using lng_api.Commons;
using lng_api.Entities;
using lng_api.Models;
using lng_api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace lng_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AuthorizeRoles(Commons.Enums.Role.User)]
    public class NotificationSettingController : CrudBaseController<NotificationSetting>
    {
        private readonly INotificationSettingService _notificationSettingService;

        public NotificationSettingController(INotificationSettingService notificationSettingService, ILogger<NotificationSetting> logger)
            : base(notificationSettingService, logger)
        {
            _notificationSettingService = notificationSettingService;
        }

        [HttpPost]
        public async Task<ActionResult<int>> AddNotificationSetting([Required] NotificationSettingRequestModel model)
        {
            await _notificationSettingService.CreateNotificationSetting(model);
            return Ok();
        }


        [HttpGet]
        public async Task<ActionResult<object>> GetNotificationSettingList(string include = null, string filter = null, [FromQuery] List<string> sort = null)
        {
            return await base.GetList<NotificationSettingModel>(include, filter, sort);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<NotificationSettingModel>> GetNotificationSettingById(int id, string include = null)
        {
            return await base.GetById<NotificationSettingModel>(id, include);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateNotificationSetting(int id, [Required] NotificationSettingModel model)
        {
            return await base.Update<NotificationSettingModel>(id, model);
        }
    }
}
