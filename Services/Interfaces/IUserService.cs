using lng_api.Entities;
using lng_api.Models;

namespace lng_api.Services.Interfaces
{
    public interface IUserService : ICrudBaseService<User>
    {
        Task<UserCreationResponseModel> CreateUser(UserSignupModel userSignupModel);
        Task<LoginResponse> UserLoginAsync(LoginRequestModel loginRequestModel);
        Task DeactivateUserAsync(int userId);
        Task ChangePassword(PasswordChangeModel passwordChangeModel, int accountId);
    }
}
