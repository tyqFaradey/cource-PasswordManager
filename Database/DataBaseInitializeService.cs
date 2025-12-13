using Database;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Database;

public class DataBaseInitializeService(MyDbContext dbContext)
{
    public void Initialize()
    {
        dbContext.Database.Migrate();
        
        if (dbContext.Categories.Any()) return;
        
        dbContext.Categories.Add(new Category { Name = "Без категории" });
        dbContext.SaveChanges();
    }
    
    public void SeedData()
    {
        if (dbContext.Categories.Any() || dbContext.Entries.Any()) return;
        
        var catSocial = new Category { Name = "Соцсети" };
        var catWork = new Category { Name = "Работа" };
        var catStream = new Category { Name = "Стриминг" };
        
        var entries = new List<Entry>()
        {
            new()
            { 
                Name = "Instagram", 
                Username = "my_insta", 
                Password = "secret_pass", 
                Email = "me@gmail.com", 
                URL = "instagram.com", 
                CategoryId = 0,
                AddingDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-10)),
            },
            new()
            { 
                Name = "GitHub", 
                Username = "dev_user", 
                Password = "git_password", 
                Email = "work@company.com", 
                URL = "github.com", 
                Category = catWork,
                AddingDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-5)),
            },
            new()
            { 
                Name = "Netflix", 
                Username = "movie_fan", 
                Password = "123", 
                Email = "home@gmail.com", 
                URL = "netflix.com", 
                Category = catStream,
                AddingDate = DateOnly.FromDateTime(DateTime.Now),
            }
        };
        
        var payments = new List<Payment>
        {
            new Payment { Amount = 9.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Completed, Date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-1)) },
            new Payment { Amount = 99.00m, Tariff = TariffType.Annual, Status = PaymentStatus.Pending, Date = DateOnly.FromDateTime(DateTime.Now) },
            new Payment { Amount = 19.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Failed, Date = DateOnly.FromDateTime(DateTime.Now.AddDays(-15)) },
            new Payment { Amount = 149.00m, Tariff = TariffType.Annual, Status = PaymentStatus.Completed, Date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-3)) },
            new Payment { Amount = 14.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Pending, Date = DateOnly.FromDateTime(DateTime.Now.AddDays(-5)) },
            new Payment { Amount = 79.99m, Tariff = TariffType.Annual, Status = PaymentStatus.Refunded, Date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-6)) },
            new Payment { Amount = 29.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Completed, Date = DateOnly.FromDateTime(DateTime.Now.AddDays(-45)) },
            new Payment { Amount = 199.00m, Tariff = TariffType.Annual, Status = PaymentStatus.Completed, Date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-12)) },
            new Payment { Amount = 9.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Failed, Date = DateOnly.FromDateTime(DateTime.Now.AddDays(-2)) },
            new Payment { Amount = 89.00m, Tariff = TariffType.Annual, Status = PaymentStatus.Pending, Date = DateOnly.FromDateTime(DateTime.Now.AddDays(3)) },
            new Payment { Amount = 24.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Completed, Date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-2)) },
            new Payment { Amount = 129.00m, Tariff = TariffType.Annual, Status = PaymentStatus.Completed, Date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-9)) },
            new Payment { Amount = 12.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Refunded, Date = DateOnly.FromDateTime(DateTime.Now.AddDays(-30)) },
            new Payment { Amount = 69.99m, Tariff = TariffType.Annual, Status = PaymentStatus.Failed, Date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-4)) },
            new Payment { Amount = 39.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Completed, Date = DateOnly.FromDateTime(DateTime.Now.AddDays(-60)) },
            new Payment { Amount = 249.00m, Tariff = TariffType.Annual, Status = PaymentStatus.Pending, Date = DateOnly.FromDateTime(DateTime.Now.AddDays(7)) },
            new Payment { Amount = 7.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Completed, Date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-5)) },
            new Payment { Amount = 179.00m, Tariff = TariffType.Annual, Status = PaymentStatus.Completed, Date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-15)) },
            new Payment { Amount = 49.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Failed, Date = DateOnly.FromDateTime(DateTime.Now.AddDays(-10)) },
            new Payment { Amount = 109.00m, Tariff = TariffType.Annual, Status = PaymentStatus.Refunded, Date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-8)) },
            new Payment { Amount = 17.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Completed, Date = DateOnly.FromDateTime(DateTime.Now.AddDays(-75)) },
            new Payment { Amount = 299.00m, Tariff = TariffType.Annual, Status = PaymentStatus.Completed, Date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-18)) },
            new Payment { Amount = 5.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Pending, Date = DateOnly.FromDateTime(DateTime.Now.AddDays(1)) },
            new Payment { Amount = 159.00m, Tariff = TariffType.Annual, Status = PaymentStatus.Failed, Date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-7)) },
            new Payment { Amount = 34.99m, Tariff = TariffType.Monthly, Status = PaymentStatus.Completed, Date = DateOnly.FromDateTime(DateTime.Now.AddDays(-90)) }
        };
        
        dbContext.Categories.AddRange(catSocial, catWork, catStream);
        dbContext.Entries.AddRange(entries);
        dbContext.Payments.AddRange(payments);

        dbContext.SaveChanges();
    }

}