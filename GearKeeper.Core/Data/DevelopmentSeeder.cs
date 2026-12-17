using GearKeeper.Core.Models;
using Microsoft.EntityFrameworkCore;
namespace GearKeeper.Core.Data;
public static class DevelopmentSeeder
{
    public static async Task SeedAsync(GearKeeperDbContext db, CancellationToken cancellationToken = default)
    {
        if (!await db.Equipment.AnyAsync(cancellationToken))
        {
            db.Equipment.AddRange(
                new Equipment { Name = "Digital Camera", Description = "24MP mirrorless camera with kit lens", Condition = "Good" },
                new Equipment { Name = "Tripod", Description = "Aluminum travel tripod", Condition = "Fair" },
                new Equipment { Name = "Wireless Microphone", Description = "Handheld wireless mic with receiver", Condition = "Excellent" });
        }

        if (!await db.Borrowers.AnyAsync(cancellationToken))
        {
            db.Borrowers.AddRange(
                new Borrower { Name = "Alex Rivera", Email = "alex.rivera@example.com" },
                new Borrower { Name = "Jordan Lee", Email = "jordan.lee@example.com" });
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
