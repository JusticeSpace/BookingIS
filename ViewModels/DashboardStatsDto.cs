namespace CoworkingIS.ViewModels
{
    public class DashboardStatsDto
    {
        public int TotalSpaces { get; set; }
        public int CurrentlyOccupiedSpaces { get; set; }
        public int TotalClients { get; set; }
        public int ActiveBookingsNow { get; set; }
        public int BookingsToday { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public decimal PaidRevenueThisMonth { get; set; }

        public int NewClientsThisMonth { get; set; }        // Новые клиенты за месяц
        public double OccupancyPercentage { get; set; }     // Процент загрузки помещений
        public int BookingsYesterday { get; set; }          // Бронирования вчера (для сравнения)
    }
}