using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using GymManagement.Models;

namespace GymManagement.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<GymMember> GymMembers { get; set; }
        public DbSet<MembershipPlan> MembershipPlans { get; set; }
        public DbSet<MemberMembership> MemberMemberships { get; set; }
        public DbSet<Attendance> Attendance { get; set; }
        public DbSet<BodyProgress> BodyProgress { get; set; }

        public DbSet<UserBusiness> UserBusinesses { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Business> Businesses { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<GymMember>().HasIndex(g => g.Phone).IsUnique(false);

            modelBuilder.Entity<UserBusiness>()
                .HasKey(ub => new { ub.UserID, ub.BusinessID });

            modelBuilder.Entity<UserBusiness>()
                .HasOne(ub => ub.User)
                .WithMany(u => u.UserBusinesses)
                .HasForeignKey(ub => ub.UserID);

            modelBuilder.Entity<UserBusiness>()
                .HasOne(ub => ub.Business)
                .WithMany(b => b.UserBusinesses)
                .HasForeignKey(ub => ub.BusinessID);
        }

    }
}
