namespace RentalManagementApp.Models
{
    public class DashboardModel
    {
        public int TotalProperties { get; set; }
        public int TotalTenants { get; set; }
        public int TotalPayments { get; set; }
        public int TotalMaintenanceRequests { get; set; }

        public List<MonthlyPaymentModel> PaymentsOverTime { get; set; } = new();
    }
    public class MonthlyPaymentModel
    {
        public string Month { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
