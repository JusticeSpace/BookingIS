namespace CoworkingIS.ViewModels
{
    public class DashboardStatsDto
    {
        public int TotalSpaces { get; set; }
        public int CurrentlyOccupiedSpaces { get; set; }
        public int TotalClients { get; set; }
        public int ActiveBookingsNow { get; set; }
        public int BookingsToday { get; set; }
        public int BookingsYesterday { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public decimal PaidRevenueThisMonth { get; set; }
        public int NewClientsThisMonth { get; set; }
        public double OccupancyPercentage { get; set; }
        public int TotalBookingsAllTime { get; set; }
        public int TotalBookingsThisMonth { get; set; }
    }
}