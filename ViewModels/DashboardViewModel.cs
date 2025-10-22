using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CoworkingIS.Commands;

namespace CoworkingIS.ViewModels
{
    public class DashboardViewModel : INotifyPropertyChanged
    {
        private DashboardStatsDto _stats;
        private ObservableCollection<BookingDto> _recentBookings;
        private bool _isLoading;

        public DashboardStatsDto Stats
        {
            get => _stats;
            set
            {
                _stats = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(OccupiedText));
                OnPropertyChanged(nameof(ActiveNowText));
            }
        }

        public ObservableCollection<BookingDto> RecentBookings
        {
            get => _recentBookings;
            set
            {
                _recentBookings = value;
                OnPropertyChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public string OccupiedText => Stats != null
            ? $"Занято сейчас: {Stats.CurrentlyOccupiedSpaces}"
            : "Загрузка...";

        public string ActiveNowText => Stats != null
            ? $"Активных сейчас: {Stats.ActiveBookingsNow}"
            : "Загрузка...";

        public ICommand RefreshCommand { get; }

        public DashboardViewModel()
        {
            Stats = new DashboardStatsDto();
            RecentBookings = new ObservableCollection<BookingDto>();

            // ✅ ИСПРАВЛЕНО: убрана лямбда "_"
            RefreshCommand = new RelayCommand(LoadData);

            LoadData();
        }

        private async void LoadData()
        {
            IsLoading = true;

            try
            {
                using (var context = new CoworkingDBEntities())
                {
                    var now = DateTime.Now;
                    var today = now.Date;
                    var startOfMonth = new DateTime(now.Year, now.Month, 1);

                    var totalSpaces = await context.Spaces.CountAsync();
                    var totalClients = await context.Clients.CountAsync();

                    var occupiedSpaces = await context.Bookings
                        .Where(b => now >= b.StartDateTime && now <= b.EndDateTime)
                        .Select(b => b.SpaceID)
                        .Distinct()
                        .CountAsync();

                    var activeBookings = await context.Bookings
                        .CountAsync(b => now >= b.StartDateTime && now <= b.EndDateTime);

                    var bookingsToday = await context.Bookings
                        .CountAsync(b => DbFunctions.TruncateTime(b.StartDateTime) == today);

                    var revenueThisMonth = await context.Bookings
                        .Where(b => b.StartDateTime >= startOfMonth)
                        .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

                    var paidRevenue = await context.Bookings
                        .Where(b => b.StartDateTime >= startOfMonth && b.IsPaid == true)
                        .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

                    Stats = new DashboardStatsDto
                    {
                        TotalSpaces = totalSpaces,
                        CurrentlyOccupiedSpaces = occupiedSpaces,
                        TotalClients = totalClients,
                        ActiveBookingsNow = activeBookings,
                        BookingsToday = bookingsToday,
                        RevenueThisMonth = revenueThisMonth,
                        PaidRevenueThisMonth = paidRevenue
                    };

                    var bookingsQuery = await context.Bookings
                        .Include(b => b.Client)
                        .Include(b => b.Space)
                        .Include(b => b.BookingStatus)
                        .OrderByDescending(b => b.CreatedDate)
                        .Take(10)
                        .ToListAsync();

                    var bookingsList = bookingsQuery.Select(b => new BookingDto
                    {
                        BookingID = b.BookingID,
                        BookingCode = b.BookingCode,
                        ClientName = b.Client.FirstName + " " + b.Client.LastName,
                        SpaceName = b.Space.SpaceName,
                        StartDateTime = b.StartDateTime,
                        EndDateTime = b.EndDateTime, // ✅ ДОБАВЛЕНО
                        TotalPrice = b.TotalPrice,
                        StatusName = b.BookingStatus.StatusName,
                        CreatedDate = b.CreatedDate ?? DateTime.Now
                    }).ToList();

                    RecentBookings = new ObservableCollection<BookingDto>(bookingsList);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки данных:\n\n{ex.Message}\n\nInner: {ex.InnerException?.Message}",
                    "ПУЛЬС - Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                SetEmptyData();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void SetEmptyData()
        {
            Stats = new DashboardStatsDto();
            RecentBookings = new ObservableCollection<BookingDto>();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    // DTO классы
    public class DashboardStatsDto
    {
        public int TotalSpaces { get; set; }
        public int CurrentlyOccupiedSpaces { get; set; }
        public int TotalClients { get; set; }
        public int ActiveBookingsNow { get; set; }
        public int BookingsToday { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public decimal PaidRevenueThisMonth { get; set; }
    }

    public class BookingDto
    {
        public int BookingID { get; set; }
        public string BookingCode { get; set; }
        public string ClientName { get; set; }
        public string SpaceName { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; } // ✅ ДОБАВЛЕНО
        public decimal? TotalPrice { get; set; }
        public string StatusName { get; set; }
        public DateTime CreatedDate { get; set; }

        public string StatusColor
        {
            get
            {
                if (StatusName == "Подтверждено") return "#22C55E";
                if (StatusName == "Ожидание") return "#F59E0B";
                if (StatusName == "Отменено") return "#EF4444";
                if (StatusName == "Завершено") return "#6366F1";
                if (StatusName == "Оплачено") return "#10B981";
                return "#94A3B8";
            }
        }
    }
}