using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RpgWorld.Infrastructure.Models;

namespace RpgWorld.Infrastructure.Data
{
    public class RpgWorldContext : IdentityDbContext<AppUser>
    {
        public DbSet<CharacterModel> Characters { get; set; }
        public DbSet<WarriorModel> Warriors { get; set; }
        public DbSet<MageModel> Mages { get; set; }
        public DbSet<ItemModel> Items { get; set; }
        public DbSet<WeaponModel> Weapons { get; set; }
        public DbSet<InventoryModel> Inventories { get; set; }

        public RpgWorldContext(DbContextOptions<RpgWorldContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table-per-Type (TPT)
            modelBuilder.Entity<CharacterModel>().ToTable("Characters");
            modelBuilder.Entity<WarriorModel>().ToTable("Warriors");
            modelBuilder.Entity<MageModel>().ToTable("Mages");

            // Один-до-одного Character - Inventory
            modelBuilder.Entity<CharacterModel>()
                .HasOne(c => c.Inventory)
                .WithOne(i => i.Character)
                .HasForeignKey<InventoryModel>(i => i.CharacterId)
                .OnDelete(DeleteBehavior.Cascade);

            // Один-до-багатьох Character - Items
            modelBuilder.Entity<ItemModel>()
                .HasOne(i => i.Character)
                .WithMany(c => c.Items)
                .HasForeignKey(i => i.CharacterId)
                .OnDelete(DeleteBehavior.Cascade);

            // Багато-до-багатьох Warrior - Weapons
            modelBuilder.Entity<WarriorModel>()
                .HasMany(w => w.Weapons)
                .WithMany(wp => wp.Warriors)
                .UsingEntity(j => j.ToTable("WarriorWeapons"));

            // Багато-до-багатьох Mage - Weapons
            modelBuilder.Entity<MageModel>()
                .HasMany(m => m.Weapons)
                .WithMany(wp => wp.Mages)
                .UsingEntity(j => j.ToTable("MageWeapons"));

            // Властивості
            modelBuilder.Entity<CharacterModel>()
                .Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<ItemModel>()
                .Property(i => i.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<WeaponModel>()
                .Property(w => w.WeaponType)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<MageModel>()
                .Property(m => m.Spell)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
