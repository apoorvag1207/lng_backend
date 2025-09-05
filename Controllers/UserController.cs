using lng_api.Commons;
using lng_api.Entities;
using lng_api.Exceptions;
using lng_api.Models;
using lng_api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace lng_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : CrudBaseController<User>
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService, ILogger<UserController> logger)
            : base(userService, logger)
        {
            _userService = userService;
        }


        [HttpPost("signup")]
        [AllowAnonymous]
        public async Task<ActionResult<UserCreationResponseModel>> Signup([Required] UserSignupModel userSignupModel)
        {
            try
            {
                return Ok(await _userService.CreateUser(userSignupModel));
            }
            catch (BaseException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message,
                    type: ex.ErrCode.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(Signup)} | {ex.Message} | {System.Text.Json.JsonSerializer.Serialize(userSignupModel)}");
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message,
                    type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }


        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponse>> Login([Required] LoginRequestModel loginRequestModel)
        {
            try
            {
                return Ok(await _userService.UserLoginAsync(loginRequestModel));
            }
            catch (BaseException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message,
                    type: ex.ErrCode.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(Login)} | {ex.Message} | {System.Text.Json.JsonSerializer.Serialize(loginRequestModel)}");
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message,
                    type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }


        [HttpDelete("{id}")]
        [AuthorizeRoles(Commons.Enums.Role.AnyUserRole)]
        public async Task<ActionResult> DeactivateUser(int id)
        {
            try
            {
                await _userService.DeactivateUserAsync(id);
                return NoContent();
            }
            catch (BaseException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message,
                    type: ex.ErrCode.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(DeactivateUser)} | {ex.Message} | {System.Text.Json.JsonSerializer.Serialize(id)}");
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message,
                    type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }


        [HttpPut("{id}")]
        [AuthorizeRoles(Commons.Enums.Role.AnyUserRole)]
        public async Task<ActionResult> UpdateUserDetails(int id, UserModel userModel)
        {
            try
            {
                await base.Update<UserModel>(id, userModel);
                return NoContent();
            }
            catch (BaseException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message,
                    type: ex.ErrCode.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(UpdateUserDetails)} | {ex.Message} | {System.Text.Json.JsonSerializer.Serialize(userModel)}");
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message,
                    type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }


        [HttpGet]
        [AuthorizeRoles(Commons.Enums.Role.Admin)]
        public async Task<ActionResult<object>> GetListOfAllUsers(string include = null, string filter = null, [FromQuery] List<string> sort = null)
        {
            try
            {
                return await base.GetList<UserModel>(include, filter, sort);
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, nameof(GetListOfAllUsers), ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }


        [HttpGet("{id}")]
        [AuthorizeRoles(Commons.Enums.Role.AnyUserRole)]
        public async Task<ActionResult<UserModel>> GetUserById(int id, string include = null)
        {
            try
            {
                return await base.GetById<UserModel>(id, include);
            }
            catch (ApiException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message, type: ex.ErrCode.ToErrorCodeString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, nameof(GetUserById), ex.Message);
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message, type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }


        [HttpPut("change-password/{accountId}")]
        [AuthorizeRoles(Commons.Enums.Role.AnyUserRole)]
        public async Task<ActionResult> ChangePassword(PasswordChangeModel passwordChangeModel, int accountId)
        {
            try
            {
                await _userService.ChangePassword(passwordChangeModel, accountId);
                return NoContent();
            }
            catch (BaseException ex)
            {
                return Problem(statusCode: (int)ex.ErrCode, title: ex.Message,
                    type: ex.ErrCode.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(ChangePassword)} | {ex.Message} | {System.Text.Json.JsonSerializer.Serialize(passwordChangeModel)}");
                return Problem(statusCode: (int)HttpStatusCode.BadRequest, title: ex.Message,
                    type: ((int)HttpStatusCode.BadRequest).ToString());
            }
        }
    }
}
