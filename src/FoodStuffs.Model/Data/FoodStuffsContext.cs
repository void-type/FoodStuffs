using FoodStuffs.Model.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
using VoidCore.EntityFramework;

namespace FoodStuffs.Model.Data;

/// <summary>
/// Audit properties are set by <see cref="VoidCore.EntityFramework.AuditableSaveChangesInterceptor"/> and soft-delete properties by
/// <see cref="VoidCore.EntityFramework.SoftDeletableSaveChangesInterceptor"/>. Both are added where the context is registered.
/// </summary>
public class FoodStuffsContext : DbContext
{
    [SuppressMessage("Usage", "MA0056:Do not call overridable members in constructor", Justification = "DbContext.ChangeTracker is the standard way to configure change tracking in the constructor; the base ChangeTracker is used.")]
    public FoodStuffsContext(DbContextOptions<FoodStuffsContext> options)
        : base(options)
    {
        ChangeTracker.LazyLoadingEnabled = false;
    }

    public virtual DbSet<Category> Categories { get; set; } = null!;
    public virtual DbSet<Image> Images { get; set; } = null!;
    public virtual DbSet<MealPlan> MealPlans { get; set; } = null!;
    public virtual DbSet<Recipe> Recipes { get; set; } = null!;
    public virtual DbSet<GroceryItem> GroceryItems { get; set; } = null!;
    public virtual DbSet<StorageLocation> StorageLocations { get; set; } = null!;
    public virtual DbSet<GroceryStore> GroceryStores { get; set; } = null!;
    public virtual DbSet<AppUser> AppUsers { get; set; } = null!;
    public virtual DbSet<ApiKey> ApiKeys { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FoodStuffsContext).Assembly);

        // Hide soft-deleted recipes from every query. Must be called after the entity configurations.
        modelBuilder.ApplySoftDeleteQueryFilter();
    }
}
