using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoworkingIS
{
    /// <summary>
    /// Представление для статистики дашборда
    /// </summary>
    [Table("vw_DashboardStats")]
    public partial class vw_DashboardStats
    {
        [Key]
        [Column(Order = 0)]
        public int TotalSpaces { get; set; }

        [Key]
        [Column(Order = 1)]
        public int CurrentlyOccupiedSpaces { get; set; }

        [Key]
        [Column(Order = 2)]
        public int TotalClients { get; set; }

        [Key]
        [Column(Order = 3)]
        public int ActiveBookingsNow { get; set; }

        [Key]
        [Column(Order = 4)]
        public int BookingsToday { get; set; }

        public decimal? RevenueThisMonth { get; set; }
        public decimal? PaidRevenueThisMonth { get; set; }
    }

    public partial class vw_UsersInfo
    {
        [Key]
        public int UserID { get; set; }

        public string Username { get; set; }
        public string EmployeeName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Position { get; set; }
        public string RoleName { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }
}