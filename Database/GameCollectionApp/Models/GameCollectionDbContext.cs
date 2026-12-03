using Microsoft.EntityFrameworkCore;

namespace GameCollectionApp.Models;

/// <summary>
/// Контекст базы данных для работы с коллекцией игр через Entity Framework Core.
/// </summary>
public class GameCollectionDbContext : DbContext
{
    private readonly string _connectionString;

    /// <summary>
    /// Инициализирует контекст с указанной строкой подключения.
    /// </summary>
    /// <param name="connectionString">Строка подключения к базе данных SQL Server.</param>
    public GameCollectionDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>
    /// Коллекция игр в базе данных.
    /// </summary>
    public DbSet<Game> Games { get; set; }

    /// <summary>
    /// Коллекция разработчиков в базе данных.
    /// </summary>
    public DbSet<Developer> Developers { get; set; }

    /// <summary>
    /// Коллекция жанров в базе данных.
    /// </summary>
    public DbSet<Genre> Genres { get; set; }

    /// <summary>
    /// Коллекция платформ в базе данных.
    /// </summary>
    public DbSet<Platform> Platforms { get; set; }

    /// <summary>
    /// Настраивает параметры подключения к базе данных.
    /// </summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(_connectionString);
    }

    /// <summary>
    /// Определяет имена таблиц, колонок, первичные ключи и связи между сущностями.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Маппинг сущности Game на таблицу Games
        modelBuilder.Entity<Game>(entity =>
        {
            entity.ToTable("Games");
            entity.HasKey(e => e.GameId);

            // DisplayId генерируется автоматически БД
            entity.Property(e => e.DisplayId)
                .HasColumnName("DisplayId")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.GameId).HasColumnName("GameID");
            entity.Property(e => e.Title).HasColumnName("Title");
            entity.Property(e => e.DeveloperId).HasColumnName("DeveloperID");
            entity.Property(e => e.ReleaseDate).HasColumnName("ReleaseDate");
            entity.Property(e => e.Price).HasColumnName("Price").HasColumnType("decimal(10,2)");
            entity.Property(e => e.Rating).HasColumnName("Rating").HasColumnType("decimal(3,2)");
            entity.Property(e => e.IsCompleted).HasColumnName("IsCompleted");
            entity.Property(e => e.LastPlayedDate).HasColumnName("LastPlayedDate");
            entity.Property(e => e.Notes).HasColumnName("Notes");
            entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt");

            // Связь 1:N: один разработчик может иметь много игр
            entity.HasOne(e => e.Developer)
                .WithMany()
                .HasForeignKey(e => e.DeveloperId);
        });

        // Маппинг сущности Developer на таблицу Developers
        modelBuilder.Entity<Developer>(entity =>
        {
            entity.ToTable("Developers");
            entity.HasKey(e => e.DeveloperId);
            entity.Property(e => e.DeveloperId).HasColumnName("DeveloperID");
            entity.Property(e => e.DeveloperName).HasColumnName("DeveloperName");
            entity.Property(e => e.Country).HasColumnName("Country");
            entity.Property(e => e.FoundedYear).HasColumnName("FoundedYear");
            entity.Property(e => e.IsActive).HasColumnName("IsActive");
        });

        // Маппинг сущности Genre на таблицу Genres
        modelBuilder.Entity<Genre>(entity =>
        {
            entity.ToTable("Genres");
            entity.HasKey(e => e.GenreId);
            entity.Property(e => e.GenreId).HasColumnName("GenreID");
            entity.Property(e => e.GenreName).HasColumnName("GenreName");
            entity.Property(e => e.Description).HasColumnName("Description");
        });

        // Маппинг сущности Platform на таблицу Platforms
        modelBuilder.Entity<Platform>(entity =>
        {
            entity.ToTable("Platforms");
            entity.HasKey(e => e.PlatformId);
            entity.Property(e => e.PlatformId).HasColumnName("PlatformID");
            entity.Property(e => e.PlatformName).HasColumnName("PlatformName");
            entity.Property(e => e.Manufacturer).HasColumnName("Manufacturer");
            entity.Property(e => e.ReleaseDate).HasColumnName("ReleaseDate");
        });
    }
}