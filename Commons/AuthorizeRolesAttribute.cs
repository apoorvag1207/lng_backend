using lng_api.Commons.Enums;
using Microsoft.AspNetCore.Authorization;

namespace lng_api.Commons
{
    public class AuthorizeRolesAttribute : AuthorizeAttribute
    {
        public AuthorizeRolesAttribute(params Role[] roles)
        {
            var extendedRoles = new List<Role>();

            foreach (var role in roles)
            {
                switch (role)
                {
                    case Role.AnyUserRole:
                        extendedRoles.Add(Role.Admin);
                        extendedRoles.Add(Role.User);
                        break;
                    default:
                        extendedRoles.Add(role);
                        break;
                }
            }

            Roles = string.Join(',', extendedRoles.Distinct().Select(r => r.ToString()));
        }
    }
}
