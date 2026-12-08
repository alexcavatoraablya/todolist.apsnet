using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebTodoList.Data.Location;
using WebToDoList.Data.Identity;


namespace WebToDoList.Data;

public class AppTodoDbContext : IdentityDbContext<UserEntity, RoleEntity, int>
{
    public AppTodoDbContext(DbContextOptions<AppTodoDbContext> options)
        : base(options)
    {

    }

    public DbSet<TaskEntity> Tasks { get; set; }
    public DbSet<AreaEntity> Areas { get; set; }
    public DbSet<DistrictEntity> Districts { get; set; }
    public DbSet<SettlementEntity> Settlements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        //identity
        modelBuilder.Entity<UserRoleEntity>()
            .HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId);

        modelBuilder.Entity<UserRoleEntity>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId);
    }
}
