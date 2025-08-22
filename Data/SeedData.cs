using Microsoft.EntityFrameworkCore;
using RentalManagementApp.Entities;

namespace RentalManagementApp.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = new RentalManagementDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<RentalManagementDbContext>>());

            // Check if data already exists
            if (await context.Properties.AnyAsync())
                return;

            // Seed Properties
            var properties = new List<Property>
            {
                new Property
                {
                    Name = "Sunset Apartments",
                    Address = "123 Sunset Blvd, Los Angeles, CA 90210",
                    PropertyType = "Apartment Complex",
                    TotalUnits = 24,
                    OccupiedUnits = 22,
                    Status = "active",
                    EstimatedValue = 2500000,
                    YearBuilt = 2010,
                    Amenities = "Pool, Gym, Parking, Security",
                    CreatedDate = DateTime.Now.AddDays(-365),
                    LastUpdated = DateTime.Now
                },
                new Property
                {
                    Name = "Garden View Complex",
                    Address = "456 Garden St, San Francisco, CA 94102",
                    PropertyType = "Apartment Complex",
                    TotalUnits = 18,
                    OccupiedUnits = 16,
                    Status = "active",
                    EstimatedValue = 3200000,
                    YearBuilt = 2008,
                    Amenities = "Garden, BBQ Area, Bike Storage",
                    CreatedDate = DateTime.Now.AddDays(-365),
                    LastUpdated = DateTime.Now
                },
                new Property
                {
                    Name = "Executive Townhomes",
                    Address = "789 Executive Dr, San Diego, CA 92101",
                    PropertyType = "Townhouse Complex",
                    TotalUnits = 12,
                    OccupiedUnits = 10,
                    Status = "active",
                    EstimatedValue = 1800000,
                    YearBuilt = 2015,
                    Amenities = "Private Garage, Patio, Security System",
                    CreatedDate = DateTime.Now.AddDays(-365),
                    LastUpdated = DateTime.Now
                },
                new Property
                {
                    Name = "Riverside Lofts",
                    Address = "321 Riverside Ave, Sacramento, CA 95814",
                    PropertyType = "Loft Complex",
                    TotalUnits = 16,
                    OccupiedUnits = 14,
                    Status = "active",
                    EstimatedValue = 2200000,
                    YearBuilt = 2012,
                    Amenities = "River View, Rooftop Deck, Storage",
                    CreatedDate = DateTime.Now.AddDays(-365),
                    LastUpdated = DateTime.Now
                }
            };

            context.Properties.AddRange(properties);
            await context.SaveChangesAsync();

            // Seed Units
            var units = new List<Unit>();
            foreach (var property in properties)
            {
                for (int i = 1; i <= property.TotalUnits; i++)
                {
                    var unitNumber = i.ToString("D3");
                    var isOccupied = i <= property.OccupiedUnits;
                    
                    units.Add(new Unit
                    {
                        PropertyId = property.Id,
                        UnitNumber = unitNumber,
                        Type = GetUnitType(i),
                        SquareFootage = GetRandomSquareFootage(),
                        Bedrooms = GetRandomBedrooms(),
                        Bathrooms = GetRandomBathrooms(),
                        MonthlyRent = GetRandomRent(),
                        Status = isOccupied ? "occupied" : "vacant",
                        Features = GetUnitFeatures(),
                        CreatedDate = DateTime.Now.AddDays(-365),
                        LastUpdated = DateTime.Now
                    });
                }
            }

            context.Units.AddRange(units);
            await context.SaveChangesAsync();

            // Seed Tenants
            var tenants = new List<Tenant>
            {
                new Tenant
                {
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@email.com",
                    Phone = "(555) 123-4567",
                    DateOfBirth = new DateTime(1985, 3, 15),
                    EmploymentStatus = "employed",
                    AnnualIncome = 75000,
                    CreditScore = 720,
                    Status = "active",
                    CreatedDate = DateTime.Now.AddDays(-300),
                    LastUpdated = DateTime.Now
                },
                new Tenant
                {
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@email.com",
                    Phone = "(555) 987-6543",
                    DateOfBirth = new DateTime(1990, 7, 22),
                    EmploymentStatus = "employed",
                    AnnualIncome = 68000,
                    CreditScore = 690,
                    Status = "active",
                    CreatedDate = DateTime.Now.AddDays(-280),
                    LastUpdated = DateTime.Now
                },
                new Tenant
                {
                    FirstName = "Mike",
                    LastName = "Johnson",
                    Email = "mike.johnson@email.com",
                    Phone = "(555) 456-7890",
                    DateOfBirth = new DateTime(1988, 11, 8),
                    EmploymentStatus = "employed",
                    AnnualIncome = 92000,
                    CreditScore = 750,
                    Status = "notice",
                    CreatedDate = DateTime.Now.AddDays(-250),
                    LastUpdated = DateTime.Now
                },
                new Tenant
                {
                    FirstName = "Sarah",
                    LastName = "Wilson",
                    Email = "sarah.wilson@email.com",
                    Phone = "(555) 321-0987",
                    DateOfBirth = new DateTime(1992, 4, 12),
                    EmploymentStatus = "employed",
                    AnnualIncome = 61000,
                    CreditScore = 680,
                    Status = "active",
                    CreatedDate = DateTime.Now.AddDays(-220),
                    LastUpdated = DateTime.Now
                }
            };

            context.Tenants.AddRange(tenants);
            await context.SaveChangesAsync();

            // Seed Leases
            var leases = new List<Lease>();
            var occupiedUnits = units.Where(u => u.Status == "occupied").ToList();
            
            for (int i = 0; i < Math.Min(tenants.Count, occupiedUnits.Count); i++)
            {
                var startDate = DateTime.Now.AddDays(-Random.Shared.Next(30, 365));
                leases.Add(new Lease
                {
                    UnitId = occupiedUnits[i].Id,
                    TenantId = tenants[i].Id,
                    StartDate = startDate,
                    EndDate = startDate.AddYears(1),
                    MonthlyRent = occupiedUnits[i].MonthlyRent,
                    SecurityDeposit = occupiedUnits[i].MonthlyRent,
                    Status = "active",
                    Terms = "Standard 12-month lease",
                    CreatedDate = startDate,
                    LastUpdated = DateTime.Now
                });
            }

            context.Leases.AddRange(leases);
            await context.SaveChangesAsync();

            // Seed Payments
            var payments = new List<Payment>();
            foreach (var lease in leases)
            {
                var startDate = lease.StartDate;
                var currentDate = DateTime.Now;
                
                while (startDate <= currentDate)
                {
                    var dueDate = startDate;
                    var paidDate = startDate.AddDays(Random.Shared.Next(0, 5));
                    var status = paidDate <= startDate ? "paid" : 
                               startDate.AddDays(30) < DateTime.Now ? "overdue" : "pending";
                    
                    payments.Add(new Payment
                    {
                        LeaseId = lease.Id,
                        UnitId = lease.UnitId,
                        TenantId = lease.TenantId,
                        Amount = lease.MonthlyRent,
                        DueDate = dueDate,
                        PaidDate = status == "paid" ? paidDate : null,
                        Status = status,
                        PaymentMethod = status == "paid" ? GetRandomPaymentMethod() : null,
                        DaysLate = status == "overdue" ? (int)(DateTime.Now - dueDate).TotalDays : 0,
                        CreatedDate = startDate,
                        LastUpdated = DateTime.Now
                    });
                    
                    startDate = startDate.AddMonths(1);
                }
            }

            context.Payments.AddRange(payments);
            await context.SaveChangesAsync();

            // Seed Contractors
            var contractors = new List<Contractor>
            {
                new Contractor
                {
                    CompanyName = "ABC HVAC Services",
                    ContactPerson = "Bob Smith",
                    Phone = "(555) 123-4567",
                    Email = "info@abchvac.com",
                    Specialty = "HVAC",
                    LicenseNumber = "HVAC-12345",
                    InsuranceExpiry = DateTime.Now.AddYears(1),
                    Rating = 4.8m,
                    TotalJobs = 156,
                    AverageResponseTime = 3,
                    Status = "active",
                    CreatedDate = DateTime.Now.AddDays(-200),
                    LastUpdated = DateTime.Now
                },
                new Contractor
                {
                    CompanyName = "City Glass Co.",
                    ContactPerson = "Alice Johnson",
                    Phone = "(555) 987-6543",
                    Email = "service@cityglass.com",
                    Specialty = "Glass & Windows",
                    LicenseNumber = "GLASS-67890",
                    InsuranceExpiry = DateTime.Now.AddMonths(8),
                    Rating = 4.2m,
                    TotalJobs = 89,
                    AverageResponseTime = 4,
                    Status = "active",
                    CreatedDate = DateTime.Now.AddDays(-180),
                    LastUpdated = DateTime.Now
                },
                new Contractor
                {
                    CompanyName = "Quick Electric",
                    ContactPerson = "Charlie Brown",
                    Phone = "(555) 456-7890",
                    Email = "service@quickelectric.com",
                    Specialty = "Electrical",
                    LicenseNumber = "ELEC-11223",
                    InsuranceExpiry = DateTime.Now.AddMonths(6),
                    Rating = 4.6m,
                    TotalJobs = 203,
                    AverageResponseTime = 3,
                    Status = "active",
                    CreatedDate = DateTime.Now.AddDays(-160),
                    LastUpdated = DateTime.Now
                }
            };

            context.Contractors.AddRange(contractors);
            await context.SaveChangesAsync();

            // Seed Maintenance Requests
            var maintenanceRequests = new List<MaintenanceRequest>
            {
                new MaintenanceRequest
                {
                    UnitId = units.First(u => u.UnitNumber == "204").Id,
                    TenantId = tenants.First(t => t.FirstName == "John").Id,
                    Title = "Water Leak - Unit 204",
                    Description = "Major water leak from ceiling, potential damage to electrical",
                    Priority = "urgent",
                    Status = "pending",
                    RequestDate = DateTime.Now.AddHours(-2),
                    EstimatedCost = 500,
                    CreatedDate = DateTime.Now.AddHours(-2),
                    LastUpdated = DateTime.Now
                },
                new MaintenanceRequest
                {
                    UnitId = units.First(u => u.UnitNumber == "101").Id,
                    TenantId = tenants.First(t => t.FirstName == "Jane").Id,
                    Title = "Heating System Failure - Unit 101",
                    Description = "No heat, temperature dropping, elderly tenant",
                    Priority = "urgent",
                    Status = "assigned",
                    RequestDate = DateTime.Now.AddHours(-4),
                    EstimatedCost = 800,
                    ContractorId = contractors.First(c => c.CompanyName == "ABC HVAC Services").Id,
                    CreatedDate = DateTime.Now.AddHours(-4),
                    LastUpdated = DateTime.Now
                },
                new MaintenanceRequest
                {
                    UnitId = units.First(u => u.UnitNumber == "305").Id,
                    TenantId = tenants.First(t => t.FirstName == "Mike").Id,
                    Title = "Broken Window - Unit 305",
                    Description = "Cracked window pane, needs replacement",
                    Priority = "medium",
                    Status = "in_progress",
                    RequestDate = DateTime.Now.AddDays(-1),
                    EstimatedCost = 300,
                    ContractorId = contractors.First(c => c.CompanyName == "City Glass Co.").Id,
                    CreatedDate = DateTime.Now.AddDays(-1),
                    LastUpdated = DateTime.Now
                },
                new MaintenanceRequest
                {
                    UnitId = units.First(u => u.UnitNumber == "102").Id,
                    TenantId = tenants.First(t => t.FirstName == "Sarah").Id,
                    Title = "Light Fixture Replacement - Unit 102",
                    Description = "Kitchen light fixture not working",
                    Priority = "low",
                    Status = "completed",
                    RequestDate = DateTime.Now.AddDays(-2),
                    EstimatedCost = 150,
                    ActualCost = 140,
                    ContractorId = contractors.First(c => c.CompanyName == "Quick Electric").Id,
                    CompletionDate = DateTime.Now.AddDays(-1),
                    CreatedDate = DateTime.Now.AddDays(-2),
                    LastUpdated = DateTime.Now
                }
            };

            context.MaintenanceRequests.AddRange(maintenanceRequests);
            await context.SaveChangesAsync();

            // Seed Documents
            var documents = new List<Document>();
            foreach (var lease in leases)
            {
                var unit = units.First(u => u.Id == lease.UnitId);
                var property = properties.First(p => p.Id == unit.PropertyId);
                
                documents.Add(new Document
                {
                    PropertyId = unit.PropertyId,
                    UnitId = lease.UnitId,
                    TenantId = lease.TenantId,
                    Type = "Lease Agreement",
                    Title = $"Lease Agreement - {property.Name} Unit {unit.UnitNumber}",
                    FileName = $"lease_{lease.Id}.pdf",
                    FileSize = Random.Shared.Next(500000, 2000000),
                    Status = "active",
                    ExpirationDate = lease.EndDate,
                    CreatedDate = lease.CreatedDate,
                    LastUpdated = DateTime.Now
                });
            }

            context.Documents.AddRange(documents);
            await context.SaveChangesAsync();

            // Seed Messages
            var messages = new List<Message>
            {
                new Message
                {
                    SenderId = tenants.First(t => t.FirstName == "John").Id,
                    RecipientId = tenants.First(t => t.FirstName == "Jane").Id,
                    Subject = "Welcome to the building!",
                    Content = "Hi Jane, welcome to the building! I'm John from Unit 204. Let me know if you need anything!",
                    Status = "read",
                    SentDate = DateTime.Now.AddDays(-5),
                    ReadDate = DateTime.Now.AddDays(-4),
                    CreatedDate = DateTime.Now.AddDays(-5),
                    LastUpdated = DateTime.Now
                }
            };

            context.Messages.AddRange(messages);
            await context.SaveChangesAsync();

            // Seed Notifications
            var notifications = new List<Notification>
            {
                new Notification
                {
                    PropertyId = properties.First().Id,
                    UnitId = units.First(u => u.UnitNumber == "204").Id,
                    TenantId = tenants.First(t => t.FirstName == "John").Id,
                    Type = "maintenance",
                    Title = "Maintenance Request Received",
                    Message = "Your maintenance request for Unit 204 has been received and is being processed.",
                    Priority = "medium",
                    Status = "read",
                    CreatedDate = DateTime.Now.AddHours(-2),
                    ReadDate = DateTime.Now.AddHours(-1)
                },
                new Notification
                {
                    PropertyId = properties.First().Id,
                    UnitId = units.First(u => u.UnitNumber == "101").Id,
                    TenantId = tenants.First(t => t.FirstName == "Jane").Id,
                    Type = "maintenance",
                    Title = "Contractor Assigned",
                    Message = "ABC HVAC Services has been assigned to your heating system repair.",
                    Priority = "high",
                    Status = "unread",
                    CreatedDate = DateTime.Now.AddHours(-1)
                }
            };

            context.Notifications.AddRange(notifications);
            await context.SaveChangesAsync();
        }

        private static string GetUnitType(int unitNumber)
        {
            return unitNumber % 3 == 0 ? "Studio" : 
                   unitNumber % 2 == 0 ? "1 Bedroom" : "2 Bedroom";
        }

        private static int GetRandomSquareFootage()
        {
            var options = new[] { 650, 750, 850, 950, 1100, 1250, 1400 };
            return options[Random.Shared.Next(options.Length)];
        }

        private static int GetRandomBedrooms()
        {
            return Random.Shared.Next(0, 3);
        }

        private static decimal GetRandomRent()
        {
            var baseRents = new[] { 1200, 1400, 1600, 1800, 2000, 2200, 2400 };
            return baseRents[Random.Shared.Next(baseRents.Length)];
        }

        private static int GetRandomBathrooms()
        {
            return Random.Shared.Next(1, 3);
        }

        private static string GetUnitFeatures()
        {
            var features = new[] { "Balcony", "Walk-in Closet", "Hardwood Floors", "In-Unit Laundry", "Dishwasher" };
            var selectedFeatures = features.OrderBy(x => Random.Shared.Next()).Take(Random.Shared.Next(2, 4));
            return string.Join(", ", selectedFeatures);
        }

        private static string GetRandomPaymentMethod()
        {
            var methods = new[] { "Online", "Check", "Bank Transfer", "Credit Card" };
            return methods[Random.Shared.Next(methods.Length)];
        }
    }
}
