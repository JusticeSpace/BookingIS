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
    public class BookingsViewModel : INotifyPropertyChanged
    {
        private readonly CoworkingDBEntities _context;

        private ObservableCollection<BookingItemDto> _bookings;
        private BookingItemDto _selectedBooking;
        private string _searchText;
        private StatusDto _selectedStatus;
        private DateTime? _filterDate;
        private int _currentPage = 1;
        private int _totalCount;
        private const int PageSize = 20;

        // Side Panel
        private bool _isSidePanelVisible;
        private bool _isSidePanelEditMode;
        private string _sidePanelTitle;
        private Booking _editingBooking;
        private ObservableCollection<Client> _availableClients;
        private ObservableCollection<Space> _availableSpaces;
        private ObservableCollection<BookingStatus> _bookingStatuses;

        // ═══════════════════════════════════════════════════════════
        // 📅 СВОЙСТВА ДЛЯ КАЛЕНДАРЯ
        // ═══════════════════════════════════════════════════════════

        private bool _isListView = true;
        private bool _isCalendarView = false;
        private DateTime _selectedDate = DateTime.Today;
        private ObservableCollection<BookingItemDto> _dayBookings;

        public bool IsListView
        {
            get => _isListView;
            set
            {
                _isListView = value;
                OnPropertyChanged();
                if (value) IsCalendarView = false;
            }
        }

        public bool IsCalendarView
        {
            get => _isCalendarView;
            set
            {
                _isCalendarView = value;
                OnPropertyChanged();
                if (value)
                {
                    IsListView = false;
                    LoadDayBookings();
                }
            }
        }

        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged();
                LoadDayBookings();
            }
        }

        public ObservableCollection<BookingItemDto> DayBookings
        {
            get => _dayBookings;
            set
            {
                _dayBookings = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasDayBookings));
                OnPropertyChanged(nameof(HasNoDayBookings));
            }
        }

        public bool HasDayBookings => DayBookings != null && DayBookings.Any();
        public bool HasNoDayBookings => !HasDayBookings;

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
            set { _currentPage = value; OnPropertyChanged(); LoadBookings(); }
        }

        public int TotalCount
        {
            get => _totalCount;
            set { _totalCount = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalPages)); }
        }

        public int TotalPages
        {
            get => TotalCount > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 1;
        }

        // Side Panel Properties
        public bool IsSidePanelVisible
        {
            get => _isSidePanelVisible;
            set { _isSidePanelVisible = value; OnPropertyChanged(); }
        }

        public bool IsSidePanelEditMode
        {
            get => _isSidePanelEditMode;
            set { _isSidePanelEditMode = value; OnPropertyChanged(); }
        }

        public string SidePanelTitle
        {
            get => _sidePanelTitle;
            set { _sidePanelTitle = value; OnPropertyChanged(); }
        }

        public Booking EditingBooking
        {
            get => _editingBooking;
            set { _editingBooking = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Client> AvailableClients
        {
            get => _availableClients;
            set { _availableClients = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Space> AvailableSpaces
        {
            get => _availableSpaces;
            set { _availableSpaces = value; OnPropertyChanged(); }
        }

        public ObservableCollection<BookingStatus> BookingStatuses
        {
            get => _bookingStatuses;
            set { _bookingStatuses = value; OnPropertyChanged(); }
        }

        public ICommand CreateBookingCommand { get; }
        public ICommand ViewDetailsCommand { get; }
        public ICommand EditBookingCommand { get; }
        public ICommand CancelBookingCommand { get; }
        public ICommand SaveBookingCommand { get; }
        public ICommand CloseSidePanelCommand { get; }
        public ICommand ResetFiltersCommand { get; }
        public ICommand PreviousPageCommand { get; }
        public ICommand NextPageCommand { get; }

        #endregion

        public BookingsViewModel()
        {
            _context = new CoworkingDBEntities();

            Bookings = new ObservableCollection<BookingItemDto>();
            Statuses = new ObservableCollection<StatusDto>();
            DayBookings = new ObservableCollection<BookingItemDto>(); // ✅ Инициализация

            // Команды БЕЗ параметров
            CreateBookingCommand = new RelayCommand(OpenCreatePanel);
            ResetFiltersCommand = new RelayCommand(ResetFilters);
            SaveBookingCommand = new RelayCommand(SaveBooking, CanSaveBooking);
            CloseSidePanelCommand = new RelayCommand(CloseSidePanel);
            PreviousPageCommand = new RelayCommand(PreviousPage, () => CurrentPage > 1);
            NextPageCommand = new RelayCommand(NextPage, () => CurrentPage < TotalPages);

            // Команды С параметром
            ViewDetailsCommand = new RelayCommand<BookingItemDto>(ViewDetails);
            EditBookingCommand = new RelayCommand<BookingItemDto>(OpenEditPanel);
            CancelBookingCommand = new RelayCommand<BookingItemDto>(CancelBooking);
        }

        public void LoadData()
        {
            InitializeStatuses();
            LoadBookings();
        }

        private void InitializeStatuses()
        {
            try
            {
                Statuses.Clear();
                Statuses.Add(new StatusDto { ID = 0, Name = "Все статусы" });

                var dbStatuses = _context.BookingStatuses.ToList();
                foreach (var status in dbStatuses)
                {
                    Statuses.Add(new StatusDto { ID = status.StatusID, Name = status.StatusName });
                }

                SelectedStatus = Statuses.First();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статусов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadBookings()
        {
            try
            {
                var query = _context.Bookings
                    .Include(b => b.Client)
                    .Include(b => b.Space)
                    .Include(b => b.BookingStatus)
                    .AsQueryable();

                // Поиск
                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    var search = SearchText.ToLower();
                    query = query.Where(b =>
                        b.BookingCode.ToLower().Contains(search) ||
                        b.Client.FirstName.ToLower().Contains(search) ||
                        b.Client.LastName.ToLower().Contains(search) ||
                        b.Space.SpaceName.ToLower().Contains(search));
                }

                // Фильтр по статусу
                if (SelectedStatus != null && SelectedStatus.ID != 0)
                {
                    query = query.Where(b => b.StatusID == SelectedStatus.ID);
                }

                // Фильтр по дате
                if (FilterDate.HasValue)
                {
                    var filterDate = FilterDate.Value.Date;
                    query = query.Where(b =>
                        DbFunctions.TruncateTime(b.StartDateTime) == filterDate);
                }

                TotalCount = query.Count();

                var bookings = query
                    .OrderByDescending(b => b.CreatedDate)
                    .Skip((CurrentPage - 1) * PageSize)
                    .Take(PageSize)
                    .ToList();

                Bookings = new ObservableCollection<BookingItemDto>(
                    bookings.Select(b => new BookingItemDto
                    {
                        BookingID = b.BookingID,
                        BookingCode = b.BookingCode,
                        ClientName = $"{b.Client.LastName} {b.Client.FirstName}",
                        SpaceName = b.Space.SpaceName,
                        StartDateTime = b.StartDateTime,
                        EndDateTime = b.EndDateTime,
                        TotalPrice = b.TotalPrice,
                        StatusName = b.BookingStatus.StatusName,
                        CreatedDate = b.CreatedDate ?? DateTime.Now
                    }));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки бронирований:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════
        // 📅 ЗАГРУЗКА БРОНИРОВАНИЙ НА ВЫБРАННУЮ ДАТУ
        // ═══════════════════════════════════════════════════════════

        private void LoadDayBookings()
        {
            if (!IsCalendarView) return;

            try
            {
                var dayStart = SelectedDate.Date;
                var dayEnd = dayStart.AddDays(1);

                var bookings = _context.Bookings
                    .Include(b => b.Client)
                    .Include(b => b.Space)
                    .Include(b => b.BookingStatus)
                    .Where(b => b.StartDateTime >= dayStart && b.StartDateTime < dayEnd)
                    .OrderBy(b => b.StartDateTime)
                    .ToList();

                DayBookings = new ObservableCollection<BookingItemDto>(
                    bookings.Select(b => new BookingItemDto
                    {
                        BookingID = b.BookingID,
                        BookingCode = b.BookingCode,
                        ClientName = $"{b.Client.LastName} {b.Client.FirstName}".Trim(),
                        SpaceName = b.Space.SpaceName,
                        StartDateTime = b.StartDateTime,
                        EndDateTime = b.EndDateTime,
                        TotalPrice = b.TotalPrice,
                        StatusName = b.BookingStatus.StatusName,
                        CreatedDate = b.CreatedDate ?? DateTime.Now
                    }));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                DayBookings = new ObservableCollection<BookingItemDto>();
            }
        }

        #region Side Panel Methods

        private void OpenCreatePanel()
        {
            LoadReferences();

            EditingBooking = new Booking
            {
                BookingCode = GenerateBookingCode(),
                StartDateTime = DateTime.Now.Date.AddHours(9),
                EndDateTime = DateTime.Now.Date.AddHours(10),
                StatusID = 1, // Подтверждено
                IsPaid = false,
                CreatedDate = DateTime.Now,
                CreatedByUserID = GetCurrentUserId()
            };

            SidePanelTitle = "Новое бронирование";
            IsSidePanelEditMode = true;
            IsSidePanelVisible = true;
        }

        private void OpenEditPanel(BookingItemDto bookingDto)
        {
            if (bookingDto == null) return;

            LoadReferences();

            var dbBooking = _context.Bookings.Find(bookingDto.BookingID);
            if (dbBooking == null)
            {
                MessageBox.Show("Бронирование не найдено", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            EditingBooking = dbBooking;
            SidePanelTitle = "Редактирование бронирования";
            IsSidePanelEditMode = true;
            IsSidePanelVisible = true;
        }

        private void ViewDetails(BookingItemDto bookingDto)
        {
            if (bookingDto == null) return;

            var dbBooking = _context.Bookings
                .Include(b => b.Client)
                .Include(b => b.Space)
                .Include(b => b.BookingStatus)
                .FirstOrDefault(b => b.BookingID == bookingDto.BookingID);

            if (dbBooking == null) return;

            EditingBooking = dbBooking;
            SidePanelTitle = "Детали бронирования";
            IsSidePanelEditMode = false;
            IsSidePanelVisible = true;
        }

        private void CloseSidePanel()
        {
            if (EditingBooking != null)
            {
                var entry = _context.Entry(EditingBooking);
                if (entry.State == System.Data.Entity.EntityState.Modified)
                {
                    entry.Reload();
                }
            }

            IsSidePanelVisible = false;
            EditingBooking = null;
        }

        private void LoadReferences()
        {
            try
            {
                AvailableClients = new ObservableCollection<Client>(
                    _context.Clients.Where(c => c.IsActive == true).OrderBy(c => c.LastName).ToList());

                AvailableSpaces = new ObservableCollection<Space>(
                    _context.Spaces.Where(s => s.IsActive == true).OrderBy(s => s.SpaceName).ToList());

                BookingStatuses = new ObservableCollection<BookingStatus>(
                    _context.BookingStatuses.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanSaveBooking()
        {
            if (EditingBooking == null) return false;

            return EditingBooking.ClientID > 0 &&
                   EditingBooking.SpaceID > 0 &&
                   EditingBooking.StartDateTime < EditingBooking.EndDateTime;
        }

        private void SaveBooking()
        {
            if (EditingBooking == null || !CanSaveBooking())
            {
                MessageBox.Show("Заполните все обязательные поля!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Расчет стоимости
                var hours = (EditingBooking.EndDateTime - EditingBooking.StartDateTime).TotalHours;
                var space = _context.Spaces.Find(EditingBooking.SpaceID);
                if (space != null)
                {
                    EditingBooking.TotalPrice = (decimal)(space.HourlyRate * (decimal)hours);
                }

                if (EditingBooking.BookingID == 0)
                {
                    // Создание
                    EditingBooking.BookingCode = GenerateBookingCode();
                    EditingBooking.CreatedDate = DateTime.Now;
                    EditingBooking.CreatedByUserID = GetCurrentUserId();
                    _context.Bookings.Add(EditingBooking);
                }
                else
                {
                    // Обновление
                    var existingBooking = _context.Bookings.Find(EditingBooking.BookingID);
                    if (existingBooking != null)
                    {
                        existingBooking.ClientID = EditingBooking.ClientID;
                        existingBooking.SpaceID = EditingBooking.SpaceID;
                        existingBooking.StartDateTime = EditingBooking.StartDateTime;
                        existingBooking.EndDateTime = EditingBooking.EndDateTime;
                        existingBooking.StatusID = EditingBooking.StatusID;
                        existingBooking.Purpose = EditingBooking.Purpose;
                        existingBooking.GuestCount = EditingBooking.GuestCount;
                        existingBooking.TotalPrice = EditingBooking.TotalPrice;
                        existingBooking.ModifiedDate = DateTime.Now;
                        existingBooking.ModifiedByUserID = GetCurrentUserId();
                    }
                }

                _context.SaveChanges();

                MessageBox.Show("Бронирование успешно сохранено!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                LoadBookings();
                CloseSidePanel();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelBooking(BookingItemDto bookingDto)
        {
            if (bookingDto == null) return;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите отменить бронирование {bookingDto.BookingCode}?\n\nЭто действие нельзя отменить!",
                "Подтверждение отмены",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var dbBooking = _context.Bookings.Find(bookingDto.BookingID);
                    if (dbBooking != null)
                    {
                        // Находим ID статуса "Отменено" (обычно 4)
                        var cancelledStatus = _context.BookingStatuses.FirstOrDefault(s => s.StatusName == "Отменено");
                        if (cancelledStatus != null)
                        {
                            dbBooking.StatusID = cancelledStatus.StatusID;
                            dbBooking.CancelledDate = DateTime.Now;
                            dbBooking.CancelReason = "Отменено пользователем";
                            dbBooking.ModifiedDate = DateTime.Now;
                            dbBooking.ModifiedByUserID = GetCurrentUserId();

                            _context.SaveChanges();

                            MessageBox.Show("Бронирование отменено!", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);

                            LoadBookings();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при отмене:\n{ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

        #region Helper Methods

        private string GenerateBookingCode()
        {
            var lastBooking = _context.Bookings
                .OrderByDescending(b => b.BookingID)
                .FirstOrDefault();

            int nextNumber = (lastBooking?.BookingID ?? 0) + 1;
            return $"BK-{DateTime.Now:yyyyMMdd}-{nextNumber:D4}";
        }

        private int GetCurrentUserId()
        {
            // В реальном приложении берем из сессии
            // Пока возвращаем ID админа
            return 1;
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
                CurrentPage--;
        }

        private void NextPage()
        {
            if (CurrentPage < TotalPages)
                CurrentPage++;
        }

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    // ═══════════════════════════════════════════════════════════
    // 📦 DTO КЛАССЫ
    // ═══════════════════════════════════════════════════════════

    public class BookingItemDto : INotifyPropertyChanged
    {
        private string _statusName;

        public int BookingID { get; set; }
        public string BookingCode { get; set; }
        public string ClientName { get; set; }
        public string SpaceName { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public decimal? TotalPrice { get; set; }

        public string StatusName
        {
            get => _statusName;
            set
            {
                _statusName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusColor));
            }
        }

        public DateTime CreatedDate { get; set; }

        public string StatusColor
        {
            get
            {
                switch (StatusName)
                {
                    case "Подтверждено": return "#22C55E";
                    case "Ожидает оплаты": return "#F59E0B";
                    case "Оплачено": return "#06B6D4";
                    case "Отменено": return "#EF4444";
                    case "Завершено": return "#6366F1";
                    default: return "#94A3B8";
                }
            }
        }

        // ✅ ДОБАВЛЕНО: Свойство Duration для календаря
        public string Duration
        {
            get
            {
                var duration = EndDateTime - StartDateTime;
                if (duration.TotalDays >= 1)
                    return $"{(int)duration.TotalDays} дн.";
                if (duration.TotalHours >= 1)
                    return $"{(int)duration.TotalHours} ч.";
                return $"{(int)duration.TotalMinutes} мин.";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class StatusDto
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }
}