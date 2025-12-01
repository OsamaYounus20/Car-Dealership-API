using CarDealership.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CarDealership.Infrastructure.Data;

public class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, ILogger logger)
    {
        try
        {
            // Ensure database can connect
            var canConnect = await context.Database.CanConnectAsync();
            if (!canConnect)
            {
                logger.LogInformation("Database does not exist. Creating database...");
                await context.Database.EnsureCreatedAsync();
                logger.LogInformation("Database and schema created successfully");
            }
            else
            {
                logger.LogInformation("Database connection verified");
                
                // Check if schema (tables) exists by trying to query Users table
                bool schemaExists = false;
                try
                {
                    // Try to query Users table to verify schema exists
                    var testQuery = await context.Database.ExecuteSqlRawAsync("SELECT 1 FROM \"Users\" LIMIT 1");
                    schemaExists = true;
                    logger.LogInformation("Database schema already exists");
                }
                catch (Exception ex)
                {
                    // Tables don't exist - create schema
                    logger.LogInformation("Database schema not found (error: {Error}). Creating schema...", ex.Message);
                    await context.Database.EnsureCreatedAsync();
                    logger.LogInformation("Database schema created successfully using EnsureCreated");
                    schemaExists = true;
                }
                
                // If we still don't have schema, try migrations as last resort
                if (!schemaExists)
                {
                    try
                    {
                        logger.LogInformation("Attempting to apply migrations as fallback...");
                        var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
                        if (pendingMigrations.Any())
                        {
                            logger.LogInformation("Applying {Count} pending migration(s)", pendingMigrations.Count());
                            await context.Database.MigrateAsync();
                            logger.LogInformation("Migrations applied successfully");
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Failed to create database schema. Please check database permissions and connection.");
                        throw; // Re-throw to prevent seeding with invalid schema
                    }
                }
            }

            // Check if data already exists
            if (await context.Users.AnyAsync())
            {
                logger.LogInformation("Database already seeded");
                return;
            }

            // Seed Admin User
            var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
            var adminUser = new User
            {
                Username = "admin",
                Email = "admin@dealership.com",
                PasswordHash = adminPasswordHash,
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            };
            context.Users.Add(adminUser);
            await context.SaveChangesAsync();
            logger.LogInformation("Admin user created: admin@dealership.com / Admin@123");

            // Seed Sample Vehicles
            var vehicles = new List<Vehicle>
            {
                new Vehicle
                {
                    Make = "Toyota",
                    Model = "Corolla",
                    Year = 2023,
                    Price = 8850000.00m,
                    Color = "Silver",
                    Mileage = 5000,
                    Chassis = "1HGBH41JXMN109186",
                    Description = "Reliable sedan with excellent fuel economy",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Make = "Honda",
                    Model = "Civic",
                    Year = 2024,
                    Price = 1024500.00m,
                    Color = "Silver",
                    Mileage = 20000,
                    Chassis = "2HGBH41JXMN109187",
                    Description = "Sporty compact car with modern features",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Make = "Ford",
                    Model = "F-150",
                    Year = 2023,
                    Price = 11450000.00m,
                    Color = "Black",
                    Mileage = 800,
                    Chassis = "3HGBH41JXMN109188",
                    Description = "Powerful pickup truck with premium look",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Make = "BMW",
                    Model = "3 Series",
                    Year = 2025,
                    Price = 82000000.00m,
                    Color = "White",
                    Mileage = 500,
                    Chassis = "4HGBH41JXMN109189",
                    Description = "Luxury sedan with premium features",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Make = "Mercedes-Benz",
                    Model = "C-Class",
                    Year = 2023,
                    Price = 44097000.00m,
                    Color = "Black",
                    Mileage = 17000,
                    Chassis = "5HGBH41JXMN109190",
                    Description = "Elegant luxury vehicle with advanced technology",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Make = "Tesla",
                    Model = "Model 3",
                    Year = 2024,
                    Price = 38951000.00m,
                    Color = "Red",
                    Mileage = 1000,
                    Chassis = "6HGBH41JXMN109191",
                    Description = "Electric vehicle with autopilot features",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Make = "Audi",
                    Model = "A4",
                    Year = 2022,
                    Price = 39000000.00m,
                    Color = "Gray",
                    Mileage = 70,
                    Chassis = "7HGBH41JXMN109192",
                    Description = "Premium sedan with all-wheel drive",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Make = "Suzuki",
                    Model = "Mehran",
                    Year = 2003,
                    Price = 730000.00m,
                    Color = "Black",
                    Mileage = 199000,
                    Chassis = "8HGBH41JXMN109193",
                    Description = "Most popular car in Pakistan",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Make = "Suzuki",
                    Model = "Swift",
                    Year = 2024,
                    Price = 4270000.00m,
                    Color = "White",
                    Mileage = 3000,
                    Chassis = "9HGBH41JXMN109194",
                    Description = "Comfortable midsize sedan with great value",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    Make = "Daihatsu",
                    Model = "Mira",
                    Year = 2021,
                    Price = 3220000.00m,
                    Color = "Maroon",
                    Mileage = 5500,
                    Chassis = "AHGBH41JXMN109195",
                    Description = "Compact Hatchback with excelent mileage",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Vehicles.AddRange(vehicles);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} vehicles", vehicles.Count);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }
}

