using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Play.Identity.Service.Entities;
using Play.Identity.Service.Settings;

namespace Play.Identity.Service.HostedServices;

public class IdentitySeedHostedService : IHostedService
{
    private readonly IServiceScopeFactory serviceScopeFactory;
    private readonly IdentitySettings identitySettings;

    public IdentitySeedHostedService(IServiceScopeFactory serviceScopeFactory, IOptions<IdentitySettings> identityOtions)
    {
        this.serviceScopeFactory = serviceScopeFactory;
        identitySettings = identityOtions.Value;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await CreateRoleIfNotExist(Roles.Admin, roleManager);
        await CreateRoleIfNotExist(Roles.Player, roleManager);

        var adminUser = await userManager.FindByEmailAsync(identitySettings.AdminUserEmail);
        if (adminUser is null)
        {
            adminUser = new ApplicationUser()
            {
                UserName = identitySettings.AdminUserEmail,
                Email = identitySettings.AdminUserEmail,
            };

            await userManager.CreateAsync(adminUser, identitySettings.AdminUserPassword);
            await userManager.AddToRoleAsync(adminUser, Roles.Admin);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private static async Task CreateRoleIfNotExist(string role, RoleManager<ApplicationRole> roleManager)
    {
        var isRoleExists = await roleManager.RoleExistsAsync(role);

        if (!isRoleExists)
        {
            await roleManager.CreateAsync(new ApplicationRole() { Name = role });
        }
    }
}