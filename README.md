# RentManager Pro - Rental Management Application

A comprehensive Blazor Server application for managing rental properties, tenants, payments, and maintenance requests.

## Features

### 🏠 Property Management
- **Property Overview**: Track multiple properties with detailed information
- **Unit Management**: Manage individual units within properties
- **Property Analytics**: View occupancy rates, estimated values, and amenities
- **Property Status Tracking**: Monitor active, inactive, and maintenance properties

### 👥 Tenant Management
- **Tenant Profiles**: Comprehensive tenant information and history
- **Lease Management**: Track lease agreements, start/end dates, and terms
- **Tenant Status**: Monitor active, inactive, and notice periods
- **Communication Tools**: Built-in messaging system for tenant communication

### 💰 Financial Management
- **Rent Collection**: Track monthly rent payments and due dates
- **Payment History**: Complete payment records with status tracking
- **Overdue Monitoring**: Automatic detection and alerts for late payments
- **Financial Reports**: Revenue tracking and collection rate analysis

### 🔧 Maintenance Management
- **Request Tracking**: Submit and monitor maintenance requests
- **Priority Management**: Urgent, high, medium, and low priority levels
- **Contractor Management**: Track contractors, ratings, and response times
- **Cost Tracking**: Monitor estimated vs. actual maintenance costs

### 📋 Document Management
- **Lease Agreements**: Digital storage of lease documents
- **Property Documents**: Store property-related files and contracts
- **Document Expiration**: Track document renewal dates
- **File Organization**: Categorized document storage system

### 📅 Appointment & Scheduling
- **Property Viewings**: Schedule and manage property showings
- **Maintenance Appointments**: Coordinate contractor visits
- **Calendar Integration**: Visual scheduling interface
- **Reminder System**: Automated appointment notifications

### 💬 Communication System
- **Internal Messaging**: Secure communication between staff
- **Tenant Notifications**: Automated alerts and updates
- **Message History**: Complete conversation tracking
- **Status Updates**: Real-time communication status

### 📊 Reporting & Analytics
- **Dashboard Overview**: Key metrics and performance indicators
- **Financial Reports**: Revenue, occupancy, and collection analytics
- **Maintenance Reports**: Request tracking and cost analysis
- **Property Performance**: Individual property analytics

## Technology Stack

- **Frontend**: Blazor Server with Razor Components
- **Backend**: ASP.NET Core 6.0
- **Database**: Entity Framework Core with MySQL
- **Authentication**: ASP.NET Core Identity
- **UI Framework**: Bootstrap 5 with custom CSS
- **Icons**: Open Iconic icon set
- **Charts**: Syncfusion Blazor Components

## Project Structure

```
RentalManagementApp/
├── Data/                           # Data access layer
│   ├── RentalManagementDbContext.cs
│   ├── SeedData.cs
│   └── TokenProvider.cs
├── Entities/                       # Domain models
│   ├── Property.cs
│   ├── Unit.cs
│   ├── Tenant.cs
│   ├── Lease.cs
│   ├── Payment.cs
│   ├── MaintenanceRequest.cs
│   ├── Contractor.cs
│   ├── Document.cs
│   ├── Appointment.cs
│   ├── Message.cs
│   └── Notification.cs
├── Services/                       # Business logic layer
│   ├── Contracts/                 # Service interfaces
│   └── Implementations/           # Service implementations
├── Pages/                         # Blazor pages
│   ├── Dashboard.razor
│   ├── Properties.razor
│   ├── Tenants.razor
│   ├── Payments.razor
│   └── Maintenance.razor
├── Shared/                        # Shared components
│   ├── MainLayout.razor
│   ├── NavMenu.razor
│   └── LoginDisplay.razor
└── wwwroot/                       # Static assets
    ├── css/
    └── Images/
```

## Getting Started

### Prerequisites
- .NET 6.0 SDK
- MySQL Server
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd RentalManagementApp
   ```

2. **Configure the database connection**
   - Update `appsettings.json` with your MySQL connection string
   - Ensure the database server is running

3. **Install dependencies**
   ```bash
   dotnet restore
   ```

4. **Run database migrations**
   ```bash
   dotnet ef database update
   ```

5. **Build and run the application**
   ```bash
   dotnet build
   dotnet run
   ```

6. **Access the application**
   - Navigate to `https://localhost:5001` or `http://localhost:5000`
   - The application will automatically seed initial data

## Database Schema

### Core Entities

- **Properties**: Main property information and metadata
- **Units**: Individual rental units within properties
- **Tenants**: Tenant information and contact details
- **Leases**: Rental agreements and terms
- **Payments**: Rent payment tracking
- **MaintenanceRequests**: Property maintenance needs
- **Contractors**: Service provider information
- **Documents**: File storage and management
- **Appointments**: Scheduling and viewings
- **Messages**: Internal communication
- **Notifications**: System alerts and updates

### Key Relationships

- Properties contain multiple Units
- Units can have multiple Leases over time
- Tenants are associated with Leases
- Payments are linked to Leases and Units
- MaintenanceRequests are associated with Units and Tenants
- Documents can be linked to Properties, Units, or Tenants

## Features in Detail

### Dashboard
- **Key Metrics**: Property count, unit occupancy, tenant count, monthly revenue
- **Quick Actions**: Add property, tenant, maintenance request, record payment
- **Recent Activity**: Latest system events and updates
- **Property Overview**: Summary cards for each property

### Properties Page
- **Property Grid**: Visual display of all properties
- **Search & Filter**: Find properties by location, type, or status
- **Property Details**: Comprehensive property information
- **Unit Management**: View and manage units within properties

### Tenants Page
- **Tenant Cards**: Visual tenant profiles with key information
- **Status Tracking**: Monitor tenant status and lease information
- **Payment Status**: View rent payment history and current status
- **Communication**: Direct messaging with tenants

### Payments Page
- **Financial Summary**: Monthly revenue, outstanding amounts, collection rates
- **Payment Table**: Detailed payment records and status
- **Overdue Alerts**: Highlight late payments requiring attention
- **Payment Actions**: Record new payments and update status

### Maintenance Page
- **Request Overview**: Track all maintenance requests
- **Priority Management**: Handle urgent and routine maintenance
- **Contractor Assignment**: Assign and track contractor work
- **Cost Tracking**: Monitor maintenance expenses

## Security Features

- **Authentication**: ASP.NET Core Identity integration
- **Authorization**: Role-based access control
- **Data Validation**: Input validation and sanitization
- **Secure Communication**: HTTPS enforcement
- **Session Management**: Secure session handling

## Performance Features

- **Async Operations**: Non-blocking database operations
- **Efficient Queries**: Optimized Entity Framework queries
- **Caching**: Strategic data caching for performance
- **Responsive Design**: Mobile-friendly interface
- **Lazy Loading**: On-demand data loading

## Customization

### Adding New Features
1. Create new entities in the `Entities/` folder
2. Add corresponding DbSet to `RentalManagementDbContext`
3. Create service interfaces and implementations
4. Build Blazor pages for the new functionality
5. Update navigation and routing

### Styling
- Custom CSS in component-specific `<style>` blocks
- Bootstrap 5 classes for responsive design
- CSS variables for consistent theming
- Mobile-first responsive design approach

### Database Changes
1. Modify entity models
2. Create new migration: `dotnet ef migrations add <MigrationName>`
3. Update database: `dotnet ef database update`
4. Update seed data if necessary

## Deployment

### Production Considerations
- **Environment Variables**: Secure configuration management
- **Database Security**: Secure database connections
- **HTTPS**: SSL certificate configuration
- **Logging**: Production logging and monitoring
- **Backup**: Regular database backups

### Deployment Options
- **Azure**: Azure App Service deployment
- **AWS**: AWS Elastic Beanstalk
- **Docker**: Containerized deployment
- **On-Premises**: Traditional server deployment

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Support

For support and questions:
- Create an issue in the repository
- Contact the development team
- Check the documentation

## Roadmap

### Future Enhancements
- **Mobile App**: Native mobile application
- **API Integration**: RESTful API for external systems
- **Advanced Analytics**: Business intelligence dashboards
- **Automation**: Automated rent collection and reminders
- **Multi-language**: Internationalization support
- **Cloud Storage**: Document cloud storage integration

---

**RentManager Pro** - Streamlining rental property management for modern landlords and property managers.
