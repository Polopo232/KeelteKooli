using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace TARpv24KeelteKool.XUnitTesting
{
    public class ApplicationUser : IdentityUser
    {
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            return userIdentity;
        }
    }

    public class AdaptedDbContext : IdentityDbContext<ApplicationUser>
    {
        public AdaptedDbContext() : base ("DefaultConnction", throwIfV1Schema)
        {

        }
    }

    public DbSet<Spaceship> Spaceship { get; set; }
    public DbSet<FileToApi> FileToApi { get; set; }

    protected override void OnModelCreating()
}
