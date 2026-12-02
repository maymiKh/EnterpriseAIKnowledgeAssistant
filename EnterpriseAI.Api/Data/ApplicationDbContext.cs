using EnterpriseAI.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace EnterpriseAI.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ChatSession> ChatSessions => Set<ChatSession>();

        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ChatSession>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Title)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.HasMany(x => x.Messages)
                    .WithOne(x => x.ChatSession)
                    .HasForeignKey(x => x.ChatSessionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Role)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(x => x.Content)
                    .IsRequired();

                entity.HasIndex(x => new
                {
                    x.ChatSessionId,
                    x.CreatedAt
                });
            });
        }
    }
}