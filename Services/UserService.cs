using AutoMapper;
using lng_api.Commons.Constants;
using lng_api.Commons.Utils;
using lng_api.Entities;
using lng_api.Exceptions;
using lng_api.Repositories.Interfaces;
using lng_api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;
using System.Net;
using System.Text.RegularExpressions;
using lng_api.Models;
using System.Text;
using System.Runtime.InteropServices;

namespace lng_api.Services
{
    public class UserService : CrudBaseService<User>, IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public UserService(IUserRepository userRepository, IMapper mapper, ILogger<UserService> logger, JwtTokenGenerator jwtTokenGenerator, IEmailService emailService)
            : base(userRepository, mapper, logger)
        {
            _userRepository = userRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
            _emailService = emailService;
        }

        protected override List<string> ModifiableProperties => new()
        {
            nameof(User.FirstName),
            nameof(User.LastName),
            nameof(User.UserName),
            nameof(User.HashPassword),
            nameof(User.PhoneNumber),
            nameof(User.Gender),
            nameof(User.IsActive),
            nameof(User.RefreshToken),
            nameof(User.RefreshTokenExpiry),
            nameof(User.LatestLogin),
            nameof(User.Role),
        };

        public async Task<UserCreationResponseModel> CreateUser(UserSignupModel userSignupModel)
        {
            try
            {
                if (userSignupModel == null)
                    throw new ArgumentNullException(nameof(userSignupModel), "User Model cannot be null");

                string normalizedUsername = userSignupModel.UserName.ToLower().Trim();
                int existingUser = await _userRepository.GetCount(null, predicate: user => user.UserName.ToLower() == normalizedUsername);

                if (existingUser > 0)
                    throw new ApiException(ErrorResponse.ErrorEnum.Duplicate, $"The username '{userSignupModel.UserName}' is already taken.", null, _logger);

                userSignupModel = TrimWhiteSpaces(userSignupModel);
                ValidateUserData(userSignupModel);

                User user = _mapper.Map<User>(userSignupModel);

                user.UserName = userSignupModel.UserName.ToLower();
                user.HashPassword = CryptoUtils.HashPassword(user.HashPassword);
                user.IsActive = true;
                user.Role = Commons.Enums.Role.User;

                await base.Add(user);

                NotifyUser(userSignupModel);

                return _mapper.Map<UserCreationResponseModel>(user);
            }
            catch (DbUpdateException ex)
            {
                throw new BaseException(HttpStatusCode.Conflict, $"{nameof(User)}: {ex.Message}", ex, _logger);
            }
        }

        protected bool ValidateUserData(UserSignupModel userSignupModel, bool throwException = true)
        {
            bool isValidEmailPattern = ValidateEmailPattern(userSignupModel.UserName);
            bool isPasswordStrong = ValidatePasswordPattern(userSignupModel.HashPassword);

            if (throwException && (!isValidEmailPattern || !isPasswordStrong))
            {
                throw new BaseException(HttpStatusCode.BadRequest, $"Email or Password data is invalid | Email Requirement: {(isValidEmailPattern ? "pass" : "fail")} | Password Requirement: {(isPasswordStrong ? "pass" : "fail")}", null, _logger);
            }
            return isValidEmailPattern && isPasswordStrong;
        }

        private static bool ValidatePasswordPattern(string hashPassword)
        {
            string hasUpperCase = @"[A-Z]";
            string hasLowerCase = @"[a-z]";
            string hasNumeric = @"[0-9]";
            string hasSymbol = @"[@$!#%*?&]";

            if (hashPassword == null || hashPassword.Length < GlobalConstants.MinPasswordLength)
            {
                return false;
            }

            List<string> regexList = new() { hasUpperCase, hasLowerCase, hasNumeric, hasSymbol };
            foreach (string regex in regexList)
            {
                Regex rgx = new(regex);
                if (!rgx.Match(hashPassword).Success)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool ValidateEmailPattern(string userName)
        {
            if (userName.EndsWith("."))
            {
                return false;
            }
            try
            {
                MailAddress addr = new(userName);
                return addr.Address == userName;
            }
            catch
            {
                return false;
            }
        }

        private static UserSignupModel TrimWhiteSpaces(UserSignupModel userSignupModel)
        {
            userSignupModel.FirstName = userSignupModel.FirstName.Trim();
            userSignupModel.LastName = userSignupModel.LastName?.Trim();
            userSignupModel.UserName = userSignupModel.UserName.Trim();
            userSignupModel.HashPassword = userSignupModel.HashPassword.Trim();
            userSignupModel.PhoneNumber = userSignupModel.PhoneNumber?.Trim();
            return userSignupModel;
        }

        public async Task<LoginResponse> UserLoginAsync(LoginRequestModel loginRequestModel)
        {
            if (loginRequestModel == null)
                throw new ArgumentNullException(nameof(LoginRequestModel), "Login Model cannot be Null");

            string normalizedUsername = loginRequestModel.UserName.ToLower().Trim();
            var user = (await base.GetList<User>(predicate: user => user.UserName.ToLower() == normalizedUsername)).FirstOrDefault();

            if (user == null || !CryptoUtils.VerifyPassword(loginRequestModel.HashPassword, user.HashPassword) || user.IsActive == false)
                throw new ApiException(ErrorResponse.ErrorEnum.Validation, "Invalid Username and Password", null, _logger);

            user.LatestLogin = DateTime.UtcNow;

            var token = _jwtTokenGenerator.GenerateToken(user);

            user.RefreshToken = Guid.NewGuid().ToString();
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            var updatedProperties = new List<string>
            {
                nameof(user.LatestLogin),
                nameof(user.RefreshToken),
                nameof(user.RefreshTokenExpiry)
            };

            await base.Update<User>(user, user, updatedProperties);

            return new LoginResponse
            {
                Token = token,
                Role = user.Role.ToString(),
                Name = user.FirstName,
                UserId = user.UserId,
                RefreshToken = user.RefreshToken,
                RefreshTokenExpiry = user.RefreshTokenExpiry,
            };
        }

        public async Task DeactivateUserAsync(int userId)
        {
            if (userId <= 0)
                throw new ApiException(ErrorResponse.ErrorEnum.Validation, LogExtensions.GetLogMessage(nameof(DeactivateUserAsync), null, nameof(userId).GetInvalidIntLog()), null, _logger);

            User user = await base.GetById<User>(userId);

            if (user == null)
                throw new ApiException(ErrorResponse.ErrorEnum.NotFound, LogExtensions.GetLogMessage(nameof(DeactivateUserAsync), null, "User not found"), null, _logger);

            user.IsActive = false;

            var updatedProperties = new List<string>
            {
                nameof(user.IsActive)
            };

            await base.Update<User>(user, user, updatedProperties);
        }

        public async Task NotifyUser(UserSignupModel userSignupModel)
        {
            var emailBody = new StringBuilder();
            emailBody.AppendLine($"<h3>Welcome to LnG, {userSignupModel.FirstName} {userSignupModel.LastName}!</h3>");
            emailBody.AppendLine("<p>Thank you for signing up. We're excited to have you on board!</p>");
            emailBody.AppendLine("<p>LnG is your go-to platform for staying updated on the latest articles tailored to your interests.</p>");
            emailBody.AppendLine("<p>Feel free to explore and customize your news categories anytime.</p>");
            emailBody.AppendLine("<p>We're glad you're here,<br/>– The LnG Team</p>");

            // add login link later

            await _emailService.SendEmailAsync(userSignupModel.UserName, "Welcome to LnG!", emailBody.ToString());
        }

        public async Task ChangePassword(PasswordChangeModel passwordChangeModel, int accountId)
        {
            if (!ValidatePasswordPattern(passwordChangeModel.CurrentPassword) || !ValidatePasswordPattern(passwordChangeModel.NewPassword))
                throw new ApiException(ErrorResponse.ErrorEnum.Validation, "Current Password or New Password is Invalid", null, _logger);

            var user = await base.GetById<User>(accountId);

            var currentPassword = CryptoUtils.HashPassword(passwordChangeModel.CurrentPassword);

            if (currentPassword != user.HashPassword)
                throw new ApiException(ErrorResponse.ErrorEnum.BadRequest, "Entered Current Password is wrong", null, _logger);

            user.HashPassword = CryptoUtils.HashPassword(passwordChangeModel.NewPassword);
            await base.Update<User>(user.UserId, user);
        }
    }
}
