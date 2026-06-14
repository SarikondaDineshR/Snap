using EventMemory.Application.Abstractions;
using EventMemory.Infrastructure.Ai;
using EventMemory.Infrastructure.Data;
using EventMemory.Infrastructure.Downloads;
using EventMemory.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventMemory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var rawConnectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? configuration["DATABASE_URL"]
            ?? configuration["POSTGRES_URL"]
            ?? "Host=localhost;Port=55432;Database=eventmemory;Username=postgres;Password=postgres";
        var connectionString = PostgresConnectionString.FromConfigurationValue(rawConnectionString);

        services.AddDbContext<EventMemoryDbContext>(options => options.UseNpgsql(connectionString));
        services.Configure<CloudStorageOptions>(options =>
        {
            options.Provider = configuration["Storage:Cloud:Provider"] ?? options.Provider;
            options.BucketName = configuration["Storage:Cloud:BucketName"] ?? options.BucketName;
            options.PublicBaseUrl = configuration["Storage:Cloud:PublicBaseUrl"] ?? options.PublicBaseUrl;
            options.ConnectionString = configuration["Storage:Cloud:ConnectionString"] ?? options.ConnectionString;
        });
        services.Configure<SupabaseStorageOptions>(options =>
        {
            options.Url = configuration["Supabase:Url"] ?? options.Url;
            options.ServiceRoleKey = configuration["Supabase:ServiceRoleKey"] ?? options.ServiceRoleKey;
            options.StorageBucket = configuration["Supabase:StorageBucket"] ?? options.StorageBucket;
            if (bool.TryParse(configuration["Supabase:StorageBucketIsPublic"], out var isPublic))
            {
                options.StorageBucketIsPublic = isPublic;
            }

            if (int.TryParse(configuration["Supabase:SignedUrlExpiresInSeconds"], out var expiresInSeconds))
            {
                options.SignedUrlExpiresInSeconds = expiresInSeconds;
            }
        });
        services.Configure<LocalStorageOptions>(options =>
        {
            options.RootPath = configuration["Storage:Local:RootPath"] ?? options.RootPath;
            options.PublicBasePath = configuration["Storage:Local:PublicBasePath"] ?? options.PublicBasePath;
        });
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IMemoryUploadRepository, MemoryUploadRepository>();
        services.AddScoped<IGuestWishRepository, GuestWishRepository>();
        var storageProvider = configuration["Storage:Provider"] ?? "Local";
        if (string.Equals(storageProvider, "Supabase", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<IStorageService, SupabaseStorageService>();
        }
        else if (string.Equals(storageProvider, "Cloud", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<IStorageService, CloudStorageService>();
        }
        else
        {
            services.AddSingleton<IStorageService, LocalStorageService>();
        }
        services.AddScoped<IZipDownloadService, ZipDownloadService>();
        services.AddSingleton<IFaceRecognitionService, NoOpFaceRecognitionService>();
        services.AddSingleton<IAiHighlightService, NoOpAiHighlightService>();
        return services;
    }
}
