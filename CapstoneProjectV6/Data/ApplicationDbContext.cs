using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using CapstoneProjectV6.Entity;
using CapstoneProjectV6.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace CapstoneProjectV6.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Workspace> Workspaces { get; set; }
        public DbSet<WorkspaceUser> WorkspaceUsers { get; set; }
        public DbSet<Board> Boards { get; set; }
        public DbSet<BoardUser> BoardUsers { get; set; }
        public DbSet<List> Lists { get; set; }
        public DbSet<Card> Cards { get; set; }
        //public DbSet<IdentityUser> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<WorkspaceUser>()
                .HasKey(wu => new { wu.WorkspaceId, wu.UserId });

            modelBuilder.Entity<WorkspaceUser>()
                .HasOne(wu => wu.Workspace)
                .WithMany(w => w.WorkspaceUsers)
                .HasForeignKey(wu => wu.WorkspaceId);

            modelBuilder.Entity<WorkspaceUser>()
                .HasOne(wu => wu.User)
                .WithMany()
                .HasForeignKey(wu => wu.UserId);

            modelBuilder.Entity<WorkspaceUser>()
                .HasOne(wu => wu.User)
                .WithMany()
                .HasForeignKey(wu => wu.UserId)
                .HasPrincipalKey(u => u.Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BoardUser>()
                .HasKey(bu => new { bu.BoardId, bu.UserId });

            //modelBuilder.Entity<BoardUser>()
            //    .HasOne(bu => bu.Board)
            //    .WithMany(b => b.BoardUsers)
            //    .HasForeignKey(bu => bu.BoardId);

            //modelBuilder.Entity<BoardUser>()
            //    .HasOne(bu => bu.User)
            //    .WithMany()
            //    .HasForeignKey(bu => bu.UserId);

            //modelBuilder.Entity<BoardUser>()
            //    .HasOne(bu => bu.User)
            //    .WithMany()
            //    .HasForeignKey(bu => bu.UserId)
            //    .HasPrincipalKey(u => u.Id)
            //    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CardUser>()
                .HasKey(cu => new { cu.CardId, cu.UserId });
        }

        //public DbSet<Workspace> Workspaces { get; set; }
        //public DbSet<WorkspaceUser> WorkspaceUsers { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);


        //    modelBuilder.Entity<WorkspaceUser>()
        //        .HasKey(wu => new { wu.WorkspaceId, wu.UserId });

        //    modelBuilder.Entity<WorkspaceUser>()
        //        .HasOne(wu => wu.Workspace)
        //        .WithMany(w => w.WorkspaceUsers)
        //        .HasForeignKey(wu => wu.WorkspaceId);

        //    modelBuilder.Entity<WorkspaceUser>()
        //        .HasOne(wu => wu.User)
        //        .WithMany()
        //        .HasForeignKey(wu => wu.UserId);

        //    modelBuilder.Entity<CardUser>()
        //        .HasKey(cu => new { cu.CardId, cu.UserId });
        //}



        //public DbSet<Workspace> Workspaces { get; set; } // Add Workspace DbSet

        //protected override void OnModelCreating(ModelBuilder builder)
        //{
        //    base.OnModelCreating(builder);

        //    // Configure Workspace relationship
        //    builder.Entity<Workspace>()
        //        .HasOne(w => w.User)
        //        .WithMany()
        //        .HasForeignKey(w => w.UserId)
        //        .OnDelete(DeleteBehavior.Cascade);
        //}
    }
}
