using System.Security.Claims;
using ApiApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ApiApp.Authorization
{
    public class PermissionBasedAuthorizationFilter(ApplicationDbContext dbContext,ILogger<PermissionBasedAuthorizationFilter> logger) : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var attribute = (CheckPermissionAttribute)context.ActionDescriptor.EndpointMetadata
                .FirstOrDefault(x => x is CheckPermissionAttribute);

            if (attribute == null)
                return;

            var identity = context.HttpContext.User.Identity as ClaimsIdentity;
            if (identity == null || !identity.IsAuthenticated)
            {
                context.Result = new ForbidResult();
                return;
            }

            var userId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

            // ✅ Get all permissions for this user
            var userPermissions = dbContext.Set<UserPermission>()
                .Where(x => x.id == userId)
                .Select(x => x.permissionId)
                .ToList();

            // ✅ Convert them to readable names
            var permissionNames = string.Join(", ", userPermissions);

            // ✅ Log the full list
            logger.LogInformation($"User {userId} has permissions: {permissionNames}");

            // ✅ Check if the user has the required permission
            var hasPermission =  dbContext.Set<UserPermission>()
    .Any(x => x.id == userId && x.permissionId == attribute.Permission); ;

            logger.LogInformation($"Checking for permission {attribute.Permission}: {hasPermission}");

            if (!hasPermission)
            {
                context.Result = new ForbidResult();
            }
        }
    }
}
