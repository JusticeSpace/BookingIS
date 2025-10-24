using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CoworkingIS.Commands;
using CoworkingIS.Helpers;
using LiveCharts;
using LiveCharts.Wpf;
using System.Globalization;

namespace CoworkingIS.ViewModels
{
    public class DashboardViewModel : INotifyPropertyChanged
    {
        private DashboardStatsDto _stats;
        private ObservableCollection<BookingDto> _recentBookings;
        private bool _isLoading;
        private SeriesCollection _chartSeries;
        private string[] _chartLabels;
        private Func<double, string> _chartFormatter;
        private string _selectedPeriod = "Неделя";
        private string _selectedChartType = "Выручка";
        private string _selectedChartStyle = "GradientColumns";
        private bool _showOnlyPaid = false; // ✅ НОВОЕ

        // ═══════════════════════════════════════════════════════════
        // 📊 СВОЙСТВА
        // ═══════════════════════════════════════════════════════════

        public DashboardStatsDto Stats
        {
            get => _stats;
            set
            {
                _stats = value;
                OnPropertyChanged();

                OnPropertyChanged(nameof(OccupiedText));
                OnPropertyChanged(nameof(ActiveNowText));
                OnPropertyChanged(nameof(NewClientsText));
                OnPropertyChanged(nameof(OccupancyText));
                OnPropertyChanged(nameof(BookingsTrendText));
                OnPropertyChanged(nameof(RevenueFormatted));
                OnPropertyChanged(nameof(PaidRevenueFormatted));
                OnPropertyChanged(nameof(UnpaidRevenueFormatted));
                OnPropertyChanged(nameof(CurrentRevenueValueText));
                OnPropertyChanged(nameof(CurrentRevenueLabelText));
            }
        }

        public ObservableCollection<BookingDto> RecentBookings
        {
            get => _recentBookings;
            set
            {
                _recentBookings = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasBookings));
                OnPropertyChanged(nameof(HasNoBookings));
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

        // ✅ НОВОЕ: Переключатель "Только оплаченные"
        public bool ShowOnlyPaid
        {
            get => _showOnlyPaid;
            set
            {
                _showOnlyPaid = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentRevenueLabelText)); // Меняем текст
                OnPropertyChanged(nameof(CurrentRevenueValueText)); // Меняем значение
            }
        }

        // ✅ НОВОЕ: Динамическая надпись
        public string CurrentRevenueLabelText => ShowOnlyPaid ? "Оплачено" : "Вся выручка";
        public string CurrentRevenueValueText => ShowOnlyPaid
            ? PaidRevenueFormatted
            : RevenueFormatted;

        public SeriesCollection ChartSeries
        {
            get => _chartSeries;
            set
            {
                _chartSeries = value;
                OnPropertyChanged();
            }
        }

        public string[] ChartLabels
        {
            get => _chartLabels;
            set
            {
                _chartLabels = value;
                OnPropertyChanged();
            }
        }

        public Func<double, string> ChartFormatter
        {
            get => _chartFormatter;
            set
            {
                _chartFormatter = value;
                OnPropertyChanged();
            }
        }

        public string SelectedPeriod
        {
            get => _selectedPeriod;
            set
            {
                _selectedPeriod = value;
                OnPropertyChanged();
                LoadChartDataAsync();
            }
        }

        public string SelectedChartType
        {
            get => _selectedChartType;
            set
            {
                _selectedChartType = value;
                OnPropertyChanged();
                LoadChartDataAsync();
            }
        }

        public string SelectedChartStyle
        {
            get => _selectedChartStyle;
            set
            {
                _selectedChartStyle = value;
                OnPropertyChanged();
                LoadChartDataAsync();
            }
        }

        // ═══════════════════════════════════════════════════════════
        // 🎯 ВЫЧИСЛЯЕМЫЕ СВОЙСТВА
        // ═══════════════════════════════════════════════════════════

        public string RevenueFormatted => Stats != null
            ? FormatNumber(Stats.RevenueThisMonth)
            : "0";

        // ✅ ДОБАВЛЕНО
        public string PaidRevenueFormatted => Stats != null
            ? FormatNumber(Stats.PaidRevenueThisMonth)
            : "0";

        public string UnpaidRevenueFormatted => Stats != null
            ? FormatNumber(Stats.RevenueThisMonth - Stats.PaidRevenueThisMonth)
            : "0";

        public string OccupiedText => Stats != null
            ? $"{Stats.CurrentlyOccupiedSpaces} из {Stats.TotalSpaces} занято"
            : "Загрузка...";

        public string ActiveNowText => Stats != null
            ? Stats.ActiveBookingsNow > 0
                ? $"{Stats.ActiveBookingsNow} активных сейчас"
                : "Нет активных"
            : "Загрузка...";

        public string NewClientsText
        {
            get
            {
                if (Stats == null) return "Загрузка...";
                if (Stats.NewClientsThisMonth == 0)
                    return "Новых клиентов нет";
                return $"+{Stats.NewClientsThisMonth} новых за месяц";
            }
        }

        public string OccupancyText
        {
            get
            {
                if (Stats == null) return "Загрузка...";
                if (Stats.OccupancyPercentage == 0)
                    return "Все свободны";
                return $"Загрузка: {Math.Round(Stats.OccupancyPercentage):F0}%";
            }
        }

        public string BookingsTrendText
        {
            get
            {
                if (Stats == null) return "Загрузка...";
                if (Stats.BookingsYesterday == 0)
                    return "Первый день";

                int diff = Stats.BookingsToday - Stats.BookingsYesterday;

                if (diff > 0)
                    return $"↑ На {diff} больше, чем вчера";
                else if (diff < 0)
                    return $"↓ На {Math.Abs(diff)} меньше, чем вчера";
                else
                    return "Как вчера";
            }
        }

        public bool HasBookings => RecentBookings != null && RecentBookings.Any();
        public bool HasNoBookings => !HasBookings;

        // Команды
        public ICommand RefreshCommand { get; }
        public ICommand ExportToExcelCommand { get; }
        public ICommand ExportToPdfCommand { get; }

        // ═══════════════════════════════════════════════════════════
        // 🛠️ ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // ═══════════════════════════════════════════════════════════

        private string FormatNumber(decimal value)
        {
            return value.ToString("N0", CultureInfo.InvariantCulture).Replace(",", " ");
        }

        private string FormatChartValue(double value, bool addCurrency = false)
        {
            string formatted = value.ToString("N0", CultureInfo.InvariantCulture).Replace(",", " ");
            return addCurrency ? formatted + " ₽" : formatted;
        }

        // ═══════════════════════════════════════════════════════════
        // 🏗️ КОНСТРУКТОР
        // ═══════════════════════════════════════════════════════════

        public DashboardViewModel()
        {
            Stats = new DashboardStatsDto();
            RecentBookings = new ObservableCollection<BookingDto>();

            ChartFormatter = value => FormatChartValue(value, addCurrency: true);

            RefreshCommand = new RelayCommand(LoadDataAsync, () => !IsLoading);
            ExportToExcelCommand = new RelayCommand(ExportToExcel, () => HasBookings && !IsLoading);
            ExportToPdfCommand = new RelayCommand(ExportToPdf, () => HasBookings && !IsLoading);

            if (IsInDesignMode())
            {
                LoadDesignTimeData();
            }
            else
            {
                LoadDataAsync();
            }
        }

        private bool IsInDesignMode()
        {
            return DesignerProperties.GetIsInDesignMode(new DependencyObject());
        }

        // ═══════════════════════════════════════════════════════════
        // 🎨 ДИЗАЙН-ТАЙМ ДАННЫЕ
        // ═══════════════════════════════════════════════════════════

        private void LoadDesignTimeData()
        {
            Stats = new DashboardStatsDto
            {
                TotalSpaces = 24,
                CurrentlyOccupiedSpaces = 12,
                TotalClients = 156,
                ActiveBookingsNow = 5,
                BookingsToday = 8,
                RevenueThisMonth = 245600,
                PaidRevenueThisMonth = 189400,
                NewClientsThisMonth = 12,
                OccupancyPercentage = 50.0,
                BookingsYesterday = 6,
                TotalBookingsAllTime = 156,
                TotalBookingsThisMonth = 42
            };

            RecentBookings = new ObservableCollection<BookingDto>
            {
                new BookingDto
                {
                    BookingID = 1,
                    BookingCode = "BK-20240115-0001",
                    ClientName = "Иванов Иван Петрович",
                    SpaceName = "Конференц-зал А",
                    StartDateTime = DateTime.Now,
                    EndDateTime = DateTime.Now.AddHours(2),
                    TotalPrice = 2500,
                    StatusName = "Подтверждено",
                    CreatedDate = DateTime.Now
                }
            };

            LoadDesignTimeChart();
        }

        private void LoadDesignTimeChart()
        {
            ChartLabels = new[] { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

            ChartSeries = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Выручка",
                    Values = new ChartValues<double> { 12500, 18700, 15300, 22400, 19800, 25600, 21300 },
                    Fill = new System.Windows.Media.LinearGradientBrush
                    {
                        StartPoint = new System.Windows.Point(0, 0),
                        EndPoint = new System.Windows.Point(0, 1),
                        GradientStops = new System.Windows.Media.GradientStopCollection
                        {
                            new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(34, 211, 238), 0),
                            new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(6, 182, 212), 1)
                        }
                    },
                    MaxColumnWidth = 40,
                    DataLabels = true,
                    LabelPoint = point => FormatChartValue(point.Y, addCurrency: true)
                }
            };
        }

        // ═══════════════════════════════════════════════════════════
        // 📥 ЗАГРУЗКА ДАННЫХ
        // ═══════════════════════════════════════════════════════════

        private async void LoadDataAsync()
        {
            IsLoading = true;

            try
            {
                using (var context = new CoworkingDBEntities())
                {
                    var now = DateTime.Now;
                    var today = now.Date;
                    var yesterday = today.AddDays(-1);
                    var firstDayOfMonth = new DateTime(now.Year, now.Month, 1);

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

                    var bookingsYesterday = await context.Bookings
                        .CountAsync(b => DbFunctions.TruncateTime(b.StartDateTime) == yesterday);

                    // ✅ Вся выручка за месяц
                    var revenueThisMonth = await context.Bookings
                        .Where(b => b.StartDateTime >= firstDayOfMonth)
                        .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

                    // ✅ Только оплаченная выручка
                    var paidRevenue = await context.Bookings
                        .Where(b => b.StartDateTime >= firstDayOfMonth && b.IsPaid == true)
                        .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

                    var newClientsThisMonth = await context.Clients
                        .CountAsync(c => c.RegistrationDate >= firstDayOfMonth);

                    var occupancyPercentage = totalSpaces > 0
                        ? Math.Round((double)occupiedSpaces / totalSpaces * 100, 0)
                        : 0;

                    var totalBookingsAllTime = await context.Bookings.CountAsync();
                    var totalBookingsThisMonth = await context.Bookings
                        .CountAsync(b => b.StartDateTime >= firstDayOfMonth);

                    Stats = new DashboardStatsDto
                    {
                        TotalSpaces = totalSpaces,
                        CurrentlyOccupiedSpaces = occupiedSpaces,
                        TotalClients = totalClients,
                        ActiveBookingsNow = activeBookings,
                        BookingsToday = bookingsToday,
                        BookingsYesterday = bookingsYesterday,
                        RevenueThisMonth = revenueThisMonth,
                        PaidRevenueThisMonth = paidRevenue, // ✅ ИСПРАВЛЕНО
                        NewClientsThisMonth = newClientsThisMonth,
                        OccupancyPercentage = occupancyPercentage,
                        TotalBookingsAllTime = totalBookingsAllTime,
                        TotalBookingsThisMonth = totalBookingsThisMonth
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
                        ClientName = $"{b.Client.FirstName} {b.Client.LastName}".Trim(),
                        SpaceName = b.Space.SpaceName,
                        StartDateTime = b.StartDateTime,
                        EndDateTime = b.EndDateTime,
                        TotalPrice = b.TotalPrice,
                        StatusName = b.BookingStatus.StatusName,
                        CreatedDate = b.CreatedDate ?? DateTime.Now
                    }).ToList();

                    RecentBookings = new ObservableCollection<BookingDto>(bookingsList);

                    await LoadChartDataAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки данных:\n\n{ex.Message}\n\n{ex.InnerException?.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                SetEmptyData();
            }
            finally
            {
                IsLoading = false;
            }
        }

        // ═══════════════════════════════════════════════════════════
        // 📊 ЗАГРУЗКА ГРАФИКОВ
        // ═══════════════════════════════════════════════════════════

        private async System.Threading.Tasks.Task LoadChartDataAsync()
        {
            if (IsInDesignMode()) return;

            try
            {
                using (var context = new CoworkingDBEntities())
                {
                    switch (SelectedChartType)
                    {
                        case "Выручка":
                            await LoadRevenueChartAsync(context);
                            break;

                        case "Бронирования":
                            await LoadBookingsChartAsync(context);
                            break;

                        case "Помещения":
                            await LoadSpacesChartAsync(context);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки графика:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadRevenueChartAsync(CoworkingDBEntities context)
        {
            var now = DateTime.Now;
            double[] data;
            string[] labels;

            switch (SelectedPeriod)
            {
                case "Неделя":
                    var startOfWeek = now.Date.AddDays(-(int)now.DayOfWeek + 1);
                    data = new double[7];
                    labels = new[] { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

                    for (int i = 0; i < 7; i++)
                    {
                        var day = startOfWeek.AddDays(i);
                        var nextDay = day.AddDays(1);

                        // ✅ Показываем ВСЮ выручку (не только оплаченную)
                        var revenue = await context.Bookings
                            .Where(b => b.StartDateTime >= day && b.StartDateTime < nextDay)
                            .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;
                        data[i] = (double)revenue;
                    }
                    break;

                case "Месяц":
                    var startOfMonth = new DateTime(now.Year, now.Month, 1);
                    var daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
                    var weekCount = (daysInMonth / 7) + 1;
                    data = new double[weekCount];
                    labels = Enumerable.Range(1, weekCount).Select(i => $"Нед {i}").ToArray();

                    for (int i = 0; i < weekCount; i++)
                    {
                        var weekStart = startOfMonth.AddDays(i * 7);
                        var weekEnd = weekStart.AddDays(7);
                        var revenue = await context.Bookings
                            .Where(b => b.StartDateTime >= weekStart && b.StartDateTime < weekEnd)
                            .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;
                        data[i] = (double)revenue;
                    }
                    break;

                case "Год":
                default:
                    data = new double[12];
                    labels = new[] { "Янв", "Фев", "Мар", "Апр", "Май", "Июн", "Июл", "Авг", "Сен", "Окт", "Ноя", "Дек" };

                    for (int i = 0; i < 12; i++)
                    {
                        var monthStart = new DateTime(now.Year, i + 1, 1);
                        var monthEnd = monthStart.AddMonths(1);
                        var revenue = await context.Bookings
                            .Where(b => b.StartDateTime >= monthStart && b.StartDateTime < monthEnd)
                            .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;
                        data[i] = (double)revenue;
                    }
                    break;
            }

            ChartLabels = labels;
            ChartFormatter = value => FormatChartValue(value, addCurrency: true);
            ChartSeries = CreateChartSeries(data, SelectedChartStyle);
        }

        private async System.Threading.Tasks.Task LoadBookingsChartAsync(CoworkingDBEntities context)
        {
            var now = DateTime.Now;
            double[] data;
            string[] labels;

            switch (SelectedPeriod)
            {
                case "Неделя":
                    var startOfWeek = now.Date.AddDays(-(int)now.DayOfWeek + 1);
                    data = new double[7];
                    labels = new[] { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

                    for (int i = 0; i < 7; i++)
                    {
                        var day = startOfWeek.AddDays(i);
                        var nextDay = day.AddDays(1);
                        var count = await context.Bookings
                            .CountAsync(b => b.StartDateTime >= day && b.StartDateTime < nextDay);
                        data[i] = count;
                    }
                    break;

                case "Месяц":
                    var startOfMonth = new DateTime(now.Year, now.Month, 1);
                    var daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
                    var weekCount = (daysInMonth / 7) + 1;
                    data = new double[weekCount];
                    labels = Enumerable.Range(1, weekCount).Select(i => $"Нед {i}").ToArray();

                    for (int i = 0; i < weekCount; i++)
                    {
                        var weekStart = startOfMonth.AddDays(i * 7);
                        var weekEnd = weekStart.AddDays(7);
                        var count = await context.Bookings
                            .CountAsync(b => b.StartDateTime >= weekStart && b.StartDateTime < weekEnd);
                        data[i] = count;
                    }
                    break;

                case "Год":
                default:
                    data = new double[12];
                    labels = new[] { "Янв", "Фев", "Мар", "Апр", "Май", "Июн", "Июл", "Авг", "Сен", "Окт", "Ноя", "Дек" };

                    for (int i = 0; i < 12; i++)
                    {
                        var monthStart = new DateTime(now.Year, i + 1, 1);
                        var monthEnd = monthStart.AddMonths(1);
                        var count = await context.Bookings
                            .CountAsync(b => b.StartDateTime >= monthStart && b.StartDateTime < monthEnd);
                        data[i] = count;
                    }
                    break;
            }

            ChartLabels = labels;
            ChartFormatter = value => FormatChartValue(value, addCurrency: false);
            ChartSeries = CreateBookingsChartSeries(data, SelectedChartStyle);
        }

        private async System.Threading.Tasks.Task LoadSpacesChartAsync(CoworkingDBEntities context)
        {
            var startDate = DateTime.Now.AddDays(-30);

            var topSpaces = await context.Bookings
                .Where(b => b.StartDateTime >= startDate)
                .GroupBy(b => b.Space.SpaceName)
                .Select(g => new
                {
                    SpaceName = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToListAsync();

            ChartLabels = topSpaces.Select(x => x.SpaceName).ToArray();
            var data = topSpaces.Select(x => (double)x.Count).ToArray();
            ChartFormatter = value => FormatChartValue(value, addCurrency: false);
            ChartSeries = CreateBookingsChartSeries(data, SelectedChartStyle);
        }

        private SeriesCollection CreateChartSeries(double[] data, string style)
        {
            var labelFormatter = new Func<ChartPoint, string>(point =>
                FormatChartValue(point.Y, addCurrency: true));

            switch (style)
            {
                case "GradientColumns":
                    return new SeriesCollection
                    {
                        new ColumnSeries
                        {
                            Title = "Выручка",
                            Values = new ChartValues<double>(data),
                            Fill = new System.Windows.Media.LinearGradientBrush
                            {
                                StartPoint = new System.Windows.Point(0, 0),
                                EndPoint = new System.Windows.Point(0, 1),
                                GradientStops = new System.Windows.Media.GradientStopCollection
                                {
                                    new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(34, 211, 238), 0),
                                    new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(59, 130, 246), 0.5),
                                    new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(147, 51, 234), 1)
                                }
                            },
                            Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0, 0, 0, 0)),
                            StrokeThickness = 0,
                            MaxColumnWidth = 50,
                            DataLabels = true,
                            LabelPoint = labelFormatter,
                            FontSize = 12,
                            FontWeight = System.Windows.FontWeights.Bold,
                            Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 23, 42))
                        }
                    };

                case "SmoothLine":
                    return new SeriesCollection
                    {
                        new LineSeries
                        {
                            Title = "Выручка",
                            Values = new ChartValues<double>(data),
                            Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(34, 211, 238)),
                            StrokeThickness = 4,
                            Fill = new System.Windows.Media.LinearGradientBrush
                            {
                                StartPoint = new System.Windows.Point(0, 0),
                                EndPoint = new System.Windows.Point(0, 1),
                                GradientStops = new System.Windows.Media.GradientStopCollection
                                {
                                    new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromArgb(120, 34, 211, 238), 0),
                                    new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromArgb(20, 34, 211, 238), 1)
                                }
                            },
                            PointGeometry = DefaultGeometries.Circle,
                            PointGeometrySize = 10,
                            PointForeground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.White),
                            LineSmoothness = 0.7,
                            DataLabels = true,
                            LabelPoint = labelFormatter,
                            FontSize = 11,
                            FontWeight = System.Windows.FontWeights.SemiBold
                        }
                    };

                case "Mixed":
                    return new SeriesCollection
                    {
                        new ColumnSeries
                        {
                            Title = "Выручка",
                            Values = new ChartValues<double>(data),
                            Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 34, 211, 238)),
                            Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(6, 182, 212)),
                            StrokeThickness = 2,
                            MaxColumnWidth = 40,
                            DataLabels = false
                        },
                        new LineSeries
                        {
                            Title = "Тренд",
                            Values = new ChartValues<double>(data),
                            Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(251, 146, 60)),
                            StrokeThickness = 3,
                            Fill = System.Windows.Media.Brushes.Transparent,
                            PointGeometry = DefaultGeometries.Circle,
                            PointGeometrySize = 8,
                            PointForeground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(251, 146, 60)),
                            LineSmoothness = 0.5,
                            DataLabels = true,
                            LabelPoint = labelFormatter,
                            FontSize = 11,
                            FontWeight = System.Windows.FontWeights.SemiBold
                        }
                    };

                default:
                    return CreateChartSeries(data, "GradientColumns");
            }
        }

        private SeriesCollection CreateBookingsChartSeries(double[] data, string style)
        {
            var labelFormatter = new Func<ChartPoint, string>(point =>
                FormatChartValue(point.Y, addCurrency: false));

            switch (style)
            {
                case "GradientColumns":
                    return new SeriesCollection
                    {
                        new ColumnSeries
                        {
                            Title = "Бронирования",
                            Values = new ChartValues<double>(data),
                            Fill = new System.Windows.Media.LinearGradientBrush
                            {
                                StartPoint = new System.Windows.Point(0, 0),
                                EndPoint = new System.Windows.Point(0, 1),
                                GradientStops = new System.Windows.Media.GradientStopCollection
                                {
                                    new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(167, 139, 250), 0),
                                    new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(139, 92, 246), 0.5),
                                    new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromRgb(109, 40, 217), 1)
                                }
                            },
                            Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0, 0, 0, 0)),
                            StrokeThickness = 0,
                            MaxColumnWidth = 50,
                            DataLabels = true,
                            LabelPoint = labelFormatter,
                            FontSize = 12,
                            FontWeight = System.Windows.FontWeights.Bold
                        }
                    };

                case "SmoothLine":
                    return new SeriesCollection
                    {
                        new LineSeries
                        {
                            Title = "Бронирования",
                            Values = new ChartValues<double>(data),
                            Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(167, 139, 250)),
                            StrokeThickness = 4,
                            Fill = new System.Windows.Media.LinearGradientBrush
                            {
                                StartPoint = new System.Windows.Point(0, 0),
                                EndPoint = new System.Windows.Point(0, 1),
                                GradientStops = new System.Windows.Media.GradientStopCollection
                                {
                                    new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromArgb(120, 167, 139, 250), 0),
                                    new System.Windows.Media.GradientStop(System.Windows.Media.Color.FromArgb(20, 167, 139, 250), 1)
                                }
                            },
                            PointGeometry = DefaultGeometries.Circle,
                            PointGeometrySize = 10,
                            PointForeground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.White),
                            LineSmoothness = 0.7,
                            DataLabels = true,
                            LabelPoint = labelFormatter,
                            FontSize = 11,
                            FontWeight = System.Windows.FontWeights.SemiBold
                        }
                    };

                case "Mixed":
                    return new SeriesCollection
                    {
                        new ColumnSeries
                        {
                            Title = "Бронирования",
                            Values = new ChartValues<double>(data),
                            Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 167, 139, 250)),
                            Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(139, 92, 246)),
                            StrokeThickness = 2,
                            MaxColumnWidth = 40,
                            DataLabels = false
                        },
                        new LineSeries
                        {
                            Title = "Тренд",
                            Values = new ChartValues<double>(data),
                            Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(34, 211, 238)),
                            StrokeThickness = 3,
                            Fill = System.Windows.Media.Brushes.Transparent,
                            PointGeometry = DefaultGeometries.Circle,
                            PointGeometrySize = 8,
                            PointForeground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(34, 211, 238)),
                            LineSmoothness = 0.5,
                            DataLabels = true,
                            LabelPoint = labelFormatter,
                            FontSize = 11,
                            FontWeight = System.Windows.FontWeights.SemiBold
                        }
                    };

                default:
                    return CreateBookingsChartSeries(data, "GradientColumns");
            }
        }

        private void ExportToExcel()
        {
            try
            {
                ExcelExporter.ExportDashboard(Stats, RecentBookings.ToList());
                MessageBox.Show("Отчёт успешно экспортирован в Excel!", "Экспорт завершён", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта в Excel:\n\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportToPdf()
        {
            try
            {
                PdfExporter.ExportDashboard(Stats, RecentBookings.ToList());
                MessageBox.Show("Отчёт успешно экспортирован в PDF!", "Экспорт завершён", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта в PDF:\n\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
}