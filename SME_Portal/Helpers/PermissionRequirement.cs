using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace SME_Portal.Helpers
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string Permission { get; }
        public PermissionRequirement(string permission) => Permission = permission;
    }

    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            // "Permission" is the claim type used in your JWT
            if (context.User.HasClaim("Permission", requirement.Permission))
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }
    public class DynamicPermissionPolicyProvider : DefaultAuthorizationPolicyProvider
    {
        public DynamicPermissionPolicyProvider(IOptions<AuthorizationOptions> options) : base(options) { }

        public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            // Use a registered policy if one exists
            var policy = await base.GetPolicyAsync(policyName);
            if (policy != null) return policy;

            // Otherwise build one for any "Permission.*" name
            if (policyName.StartsWith("Permission.", StringComparison.OrdinalIgnoreCase))
            {
                return new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .AddRequirements(new PermissionRequirement(policyName))
                    .Build();
            }

            return null;
        }
    }
}
