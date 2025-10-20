using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace CoworkingIS.ViewModels
{
    public class DashboardViewModel : INotifyPropertyChanged
    {
        private vw_DashboardStats _stats;
        private ObservableCollection<vw_BookingsFullInfo> _recentBookings;
        private bool _isLoading;

        #region Properties

        /// <summary>
        /// Статистика дашборда
        /// </summary>
        public vw_DashboardStats Stats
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

        /// <summary>
        /// Последние бронирования
        /// </summary>
        public ObservableCollection<vw_BookingsFullInfo> RecentBookings
        {
            get => _recentBookings;
            set
            {
                _recentBookings = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Индикатор загрузки
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Текст о занятых помещениях
        /// </summary>
        public string OccupiedText => Stats != null
            ? $"Занято сейчас: {Stats.CurrentlyOccupiedSpaces}"
            : "Загрузка...";

        /// <summary>
        /// Текст об активных бронированиях
        /// </summary>
        public string ActiveNowText => Stats != null
            ? $"Активных сейчас: {Stats.ActiveBookingsNow}"
            : "Загрузка...";

        #endregion

        public DashboardViewModel()
        {
            // Инициализация пустыми данными
            Stats = new vw_DashboardStats();
            RecentBookings = new ObservableCollection<vw_BookingsFullInfo>();

            // Загрузка данных из БД
            LoadData();
        }

        #region Methods

        /// <summary>
        /// Загрузка данных из БД
        /// </summary>
        private async void LoadData()
        {
            IsLoading = true;

            try
            {
                using (var context = new CoworkingDBEntities())
                {
                    // Загружаем статистику
                    var stats = await context.vw_DashboardStats
                        .FirstOrDefaultAsync();

                    if (stats != null)
                    {
                        Stats = stats;
                    }
                    else
                    {
                        // Если View не вернул данные, создаём пустую статистику
                        Stats = new vw_DashboardStats
                        {
                            TotalSpaces = 0,
                            CurrentlyOccupiedSpaces = 0,
                            TotalClients = 0,
                            ActiveBookingsNow = 0,
                            BookingsToday = 0,
                            RevenueThisMonth = 0,
                            PaidRevenueThisMonth = 0
                        };
                    }

                    // Загружаем последние 10 бронирований
                    var bookings = await context.vw_BookingsFullInfo
                        .OrderByDescending(b => b.CreatedDate)
                        .Take(10)
                        .ToListAsync();

                    RecentBookings = new ObservableCollection<vw_BookingsFullInfo>(bookings);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки данных дашборда:\n\n{ex.Message}",
                    "ПУЛЬС - Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                // Устанавливаем пустые данные
                Stats = new vw_DashboardStats();
                RecentBookings = new ObservableCollection<vw_BookingsFullInfo>();
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Обновление данных
        /// </summary>
        public void RefreshData()
        {
            LoadData();
        }

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        #endregion
    }
}