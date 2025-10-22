using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CoworkingIS.Commands;

namespace CoworkingIS.ViewModels
{
    public class BookingsViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<BookingItemDto> _bookings;
        private BookingItemDto _selectedBooking;
        private string _searchText;
        private StatusDto _selectedStatus;
        private DateTime? _filterDate;
        private int _currentPage = 1;
        private int _totalCount;
        private const int PageSize = 20;

        #region Properties

        public ObservableCollection<BookingItemDto> Bookings
        {
            get => _bookings;
            set { _bookings = value; OnPropertyChanged(); }
        }

        public BookingItemDto SelectedBooking
        {
            get => _selectedBooking;
            set { _selectedBooking = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                CurrentPage = 1;
                LoadBookings();
            }
        }

        public ObservableCollection<StatusDto> Statuses { get; set; }

        public StatusDto SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                _selectedStatus = value;
                OnPropertyChanged();
                CurrentPage = 1;
                LoadBookings();
            }
        }

        public DateTime? FilterDate
        {
            get => _filterDate;
            set
            {
                _filterDate = value;
                OnPropertyChanged();
                CurrentPage = 1;
                LoadBookings();
            }
        }

        public int CurrentPage
        {
            get => _currentPage;
            set { _currentPage = value; OnPropertyChanged(); }
        }

        public int TotalCount
        {
            get => _totalCount;
            set { _totalCount = value; OnPropertyChanged(); }
        }

        public ICommand CreateBookingCommand { get; }
        public ICommand ViewDetailsCommand { get; }
        public ICommand EditBookingCommand { get; }
        public ICommand CancelBookingCommand { get; }
        public ICommand ResetFiltersCommand { get; }
        public ICommand PreviousPageCommand { get; }
        public ICommand NextPageCommand { get; }

        #endregion

        public BookingsViewModel()
        {
            Bookings = new ObservableCollection<BookingItemDto>();
            Statuses = new ObservableCollection<StatusDto>();

            // ✅ Команды БЕЗ параметров
            CreateBookingCommand = new RelayCommand(CreateBooking);
            ResetFiltersCommand = new RelayCommand(ResetFilters);
            PreviousPageCommand = new RelayCommand(PreviousPage, () => CurrentPage > 1);
            NextPageCommand = new RelayCommand(NextPage);

            // ✅ Команды С параметром <Booking>
            ViewDetailsCommand = new RelayCommand<Booking>(ViewDetails);
            EditBookingCommand = new RelayCommand<Booking>(EditBooking);
            CancelBookingCommand = new RelayCommand<Booking>(CancelBooking);

            InitializeStatuses();
            LoadBookings();
        }

        private void InitializeStatuses()
        {
            // Инициализация статусов без обращения к БД
            Statuses.Clear();
            Statuses.Add(new StatusDto { ID = 0, Name = "Все статусы" });
            Statuses.Add(new StatusDto { ID = 1, Name = "Ожидание" });
            Statuses.Add(new StatusDto { ID = 2, Name = "Подтверждено" });
            Statuses.Add(new StatusDto { ID = 3, Name = "Оплачено" });
            Statuses.Add(new StatusDto { ID = 4, Name = "Завершено" });
            Statuses.Add(new StatusDto { ID = 5, Name = "Отменено" });
            SelectedStatus = Statuses.First();
        }

        private void LoadBookings()
        {
            try
            {
                // Создаем тестовые данные для демонстрации
                var testBookings = new ObservableCollection<BookingItemDto>();

                // Генерируем тестовые данные
                var random = new Random();
                var statuses = new[] { "Подтверждено", "Ожидание", "Оплачено", "Завершено", "Отменено" };
                var spaces = new[] { "Конференц-зал А", "Переговорная №1", "Open Space", "Кабинет 205", "Зал презентаций" };
                var clients = new[] { "Иван Петров", "Мария Сидорова", "Александр Козлов", "Елена Новикова", "Дмитрий Смирнов" };

                for (int i = 1; i <= 50; i++)
                {
                    var startDate = DateTime.Now.AddDays(random.Next(-30, 30)).AddHours(random.Next(8, 18));
                    var booking = new BookingItemDto
                    {
                        BookingID = i,
                        BookingCode = $"BK{2025000 + i:D6}",
                        ClientName = clients[random.Next(clients.Length)],
                        SpaceName = spaces[random.Next(spaces.Length)],
                        StartDateTime = startDate,
                        EndDateTime = startDate.AddHours(random.Next(1, 4)),
                        TotalPrice = random.Next(1000, 10000),
                        StatusName = statuses[random.Next(statuses.Length)],
                        CreatedDate = DateTime.Now.AddDays(-random.Next(1, 30))
                    };

                    // Применяем фильтры
                    bool matchesSearch = string.IsNullOrWhiteSpace(SearchText) ||
                        booking.BookingCode.ToLower().Contains(SearchText.ToLower()) ||
                        booking.ClientName.ToLower().Contains(SearchText.ToLower()) ||
                        booking.SpaceName.ToLower().Contains(SearchText.ToLower());

                    bool matchesStatus = SelectedStatus == null || SelectedStatus.ID == 0 ||
                        booking.StatusName == SelectedStatus.Name;

                    bool matchesDate = !FilterDate.HasValue ||
                        booking.StartDateTime.Date == FilterDate.Value.Date;

                    if (matchesSearch && matchesStatus && matchesDate)
                    {
                        testBookings.Add(booking);
                    }
                }

                // Пагинация
                TotalCount = testBookings.Count;
                var paginatedBookings = testBookings
                    .Skip((CurrentPage - 1) * PageSize)
                    .Take(PageSize);

                Bookings = new ObservableCollection<BookingItemDto>(paginatedBookings);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки бронирований:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateBooking()
        {
            MessageBox.Show("Функция создания бронирования в разработке", "ПУЛЬС", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ViewDetails(object parameter)
        {
            if (parameter is BookingItemDto booking)
            {
                MessageBox.Show(
                    $"Детали бронирования:\n\n" +
                    $"Код: {booking.BookingCode}\n" +
                    $"Клиент: {booking.ClientName}\n" +
                    $"Помещение: {booking.SpaceName}\n" +
                    $"Начало: {booking.StartDateTime:dd.MM.yyyy HH:mm}\n" +
                    $"Конец: {booking.EndDateTime:dd.MM.yyyy HH:mm}\n" +
                    $"Статус: {booking.StatusName}\n" +
                    $"Сумма: {booking.TotalPrice:N2} ₽",
                    "Детали бронирования",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void EditBooking(object parameter)
        {
            if (parameter is BookingItemDto booking)
            {
                MessageBox.Show($"Редактирование бронирования {booking.BookingCode} в разработке",
                    "ПУЛЬС", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CancelBooking(object parameter)
        {
            if (parameter is BookingItemDto booking)
            {
                var result = MessageBox.Show(
                    $"Вы действительно хотите отменить бронирование {booking.BookingCode}?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    booking.StatusName = "Отменено";
                    LoadBookings();
                    MessageBox.Show("Бронирование отменено", "ПУЛЬС", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void ResetFilters()
        {
            SearchText = string.Empty;
            SelectedStatus = Statuses.FirstOrDefault();
            FilterDate = null;
            CurrentPage = 1;
        }

        private void PreviousPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                LoadBookings();
            }
        }

        private void NextPage()
        {
            if (Bookings.Count >= PageSize)
            {
                CurrentPage++;
                LoadBookings();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    // ✅ DTO классы (независимые от БД)
    public class BookingItemDto
    {
        public int BookingID { get; set; }
        public string BookingCode { get; set; }
        public string ClientName { get; set; }
        public string SpaceName { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public decimal? TotalPrice { get; set; }
        public string StatusName { get; set; }
        public DateTime CreatedDate { get; set; }

        public string StatusColor
        {
            get
            {
                switch (StatusName)
                {
                    case "Подтверждено": return "#22C55E";
                    case "Ожидание": return "#F59E0B";
                    case "Отменено": return "#EF4444";
                    case "Завершено": return "#6366F1";
                    case "Оплачено": return "#10B981";
                    default: return "#94A3B8";
                }
            }
        }
    }

    public class StatusDto
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }
}