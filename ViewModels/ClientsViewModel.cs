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
    public class ClientsViewModel : INotifyPropertyChanged
    {
        private readonly CoworkingDBEntities _context;

        private ObservableCollection<Client> _clients;
        private ObservableCollection<MembershipType> _membershipTypes;
        private Client _selectedClient;
        private Client _editingClient;
        private MembershipType _selectedMembershipType;
        private string _searchText;
        private int _clientTypeFilterIndex;
        private int _statusFilterIndex;
        private int _currentPage = 1;
        private const int PageSize = 20;
        private int _totalCount;
        private int _activeCount;
        private int _membershipCount;
        private int _filteredCount;

        // Side Panel
        private bool _isSidePanelVisible;
        private bool _isSidePanelEditMode;
        private string _sidePanelTitle;
        private string _sidePanelSubtitle;
        private bool _canDeleteClient;

        #region Properties

        public ObservableCollection<Client> Clients
        {
            get => _clients;
            set { _clients = value; OnPropertyChanged(); }
        }

        public ObservableCollection<MembershipType> MembershipTypes
        {
            get => _membershipTypes;
            set { _membershipTypes = value; OnPropertyChanged(); }
        }

        public Client SelectedClient
        {
            get => _selectedClient;
            set { _selectedClient = value; OnPropertyChanged(); }
        }

        public Client EditingClient
        {
            get => _editingClient;
            set
            {
                _editingClient = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsLegalEntity));
            }
        }

        public MembershipType SelectedMembershipType
        {
            get => _selectedMembershipType;
            set
            {
                _selectedMembershipType = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public int ClientTypeFilterIndex
        {
            get => _clientTypeFilterIndex;
            set
            {
                _clientTypeFilterIndex = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public int StatusFilterIndex
        {
            get => _statusFilterIndex;
            set
            {
                _statusFilterIndex = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                OnPropertyChanged();
                LoadClients();
            }
        }

        public int TotalCount
        {
            get => _totalCount;
            set { _totalCount = value; OnPropertyChanged(); }
        }

        public int ActiveCount
        {
            get => _activeCount;
            set { _activeCount = value; OnPropertyChanged(); }
        }

        public int MembershipCount
        {
            get => _membershipCount;
            set { _membershipCount = value; OnPropertyChanged(); }
        }

        public int FilteredCount
        {
            get => _filteredCount;
            set { _filteredCount = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalPages)); }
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

        public string SidePanelSubtitle
        {
            get => _sidePanelSubtitle;
            set { _sidePanelSubtitle = value; OnPropertyChanged(); }
        }

        public bool CanDeleteClient
        {
            get => _canDeleteClient;
            set { _canDeleteClient = value; OnPropertyChanged(); }
        }

        public bool IsLegalEntity
        {
            get => EditingClient?.ClientType == "Company"; // ✅ ИСПРАВЛЕНО
        }

        public int TotalPages
        {
            get => FilteredCount > 0 ? (int)Math.Ceiling((double)FilteredCount / PageSize) : 1;
        }

        #endregion

        #region Commands

        public ICommand OpenCreatePanelCommand { get; }
        public ICommand OpenEditPanelCommand { get; }
        public ICommand OpenViewPanelCommand { get; }
        public ICommand CloseSidePanelCommand { get; }
        public ICommand SaveClientCommand { get; }
        public ICommand DeleteClientCommand { get; }
        public ICommand ResetFiltersCommand { get; }
        public ICommand PreviousPageCommand { get; }
        public ICommand NextPageCommand { get; }

        #endregion

        public ClientsViewModel()
        {
            _context = new CoworkingDBEntities();

            // Команды
            OpenCreatePanelCommand = new RelayCommand(OpenCreatePanel);
            OpenEditPanelCommand = new RelayCommand<Client>(OpenEditPanel);
            OpenViewPanelCommand = new RelayCommand<Client>(OpenViewPanel);
            CloseSidePanelCommand = new RelayCommand(CloseSidePanel);
            SaveClientCommand = new RelayCommand(SaveClient, CanSaveClient);
            DeleteClientCommand = new RelayCommand<Client>(DeleteClient); // ← ИСПРАВЛЕНО
            ResetFiltersCommand = new RelayCommand(ResetFilters);
            PreviousPageCommand = new RelayCommand(PreviousPage, () => CurrentPage > 1);
            NextPageCommand = new RelayCommand(NextPage, () => CurrentPage < TotalPages);
        }

        // ✅ Обработчик изменения свойств EditingClient
        private void EditingClient_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Client.ClientType))
            {
                OnPropertyChanged(nameof(IsLegalEntity));
            }
        }

        public void LoadData()
        {
            LoadMembershipTypes();
            LoadStatistics();
            LoadClients();
        }

        private void LoadMembershipTypes()
        {
            try
            {
                var types = _context.MembershipTypes.ToList();
                var allTypes = new ObservableCollection<MembershipType>
                {
                    new MembershipType { MembershipTypeID = 0, TypeName = "Все абонементы" }
                };

                foreach (var type in types)
                {
                    allTypes.Add(type);
                }

                MembershipTypes = allTypes;
                SelectedMembershipType = allTypes.First();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов абонементов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                TotalCount = _context.Clients.Count();
                ActiveCount = _context.Clients.Count(c => c.IsActive == true);
                MembershipCount = _context.Clients.Count(c => c.MembershipTypeID != null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadClients()
        {
            try
            {
                var query = _context.Clients.AsQueryable();
                query = ApplyFiltersToQuery(query);

                FilteredCount = query.Count();

                var clients = query
                    .OrderByDescending(c => c.RegistrationDate)
                    .Skip((CurrentPage - 1) * PageSize)
                    .Take(PageSize)
                    .ToList();

                Clients = new ObservableCollection<Client>(clients);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private System.Linq.IQueryable<Client> ApplyFiltersToQuery(System.Linq.IQueryable<Client> query)
        {
            // Поиск
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var search = SearchText.ToLower();
                query = query.Where(c =>
                    c.FirstName.ToLower().Contains(search) ||
                    c.LastName.ToLower().Contains(search) ||
                    (c.MiddleName != null && c.MiddleName.ToLower().Contains(search)) ||
                    c.Email.ToLower().Contains(search) ||
                    c.Phone.Contains(search) ||
                    (c.CompanyName != null && c.CompanyName.ToLower().Contains(search)) ||
                    (c.INN != null && c.INN.Contains(search)));
            }

            // Тип клиента
            if (ClientTypeFilterIndex == 1)
                query = query.Where(c => c.ClientType == "Физическое лицо");
            else if (ClientTypeFilterIndex == 2)
                query = query.Where(c => c.ClientType == "Юридическое лицо");

            // Статус
            if (StatusFilterIndex == 1)
                query = query.Where(c => c.IsActive == true);
            else if (StatusFilterIndex == 2)
                query = query.Where(c => c.IsActive == false);

            // Абонемент
            if (SelectedMembershipType != null && SelectedMembershipType.MembershipTypeID > 0)
                query = query.Where(c => c.MembershipTypeID == SelectedMembershipType.MembershipTypeID);

            return query;
        }

        private void ApplyFilters()
        {
            CurrentPage = 1;
            LoadClients();
        }

        public void ResetFilters()
        {
            SearchText = string.Empty;
            ClientTypeFilterIndex = 0;
            StatusFilterIndex = 0;
            SelectedMembershipType = MembershipTypes?.FirstOrDefault();
            CurrentPage = 1;
            LoadClients();
        }

        public void PreviousPage()
        {
            if (CurrentPage > 1)
                CurrentPage--;
        }

        public void NextPage()
        {
            if (CurrentPage < TotalPages)
                CurrentPage++;
        }

        #region Side Panel Methods

        private void OpenCreatePanel()
        {
            EditingClient = new Client
            {
                ClientType = "Individual", // ✅ ИСПРАВЛЕНО
                IsActive = true,
                RegistrationDate = DateTime.Now
            };

            SidePanelTitle = "Новый клиент";
            SidePanelSubtitle = "Создание нового клиента";
            IsSidePanelEditMode = true;
            CanDeleteClient = false;
            IsSidePanelVisible = true;
        }

        private void OpenEditPanel(Client client)
        {
            if (client == null) return;

            // ✅ Получаем свежую копию из БД
            var dbClient = _context.Clients.Find(client.ClientID);
            if (dbClient == null)
            {
                MessageBox.Show("Клиент не найден в базе данных", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Клонируем для безопасного редактирования
            EditingClient = CloneClient(dbClient);
            SidePanelTitle = "Редактирование";
            SidePanelSubtitle = $"{client.LastName} {client.FirstName}";
            IsSidePanelEditMode = true;
            CanDeleteClient = true;
            IsSidePanelVisible = true;
        }



        private Client CloneClient(Client source)
        {
            return new Client
            {
                ClientID = source.ClientID,
                FirstName = source.FirstName,
                LastName = source.LastName,
                MiddleName = source.MiddleName,
                Email = source.Email,
                Phone = source.Phone,
                ClientType = source.ClientType,
                CompanyName = source.CompanyName,
                INN = source.INN,
                IsActive = source.IsActive,
                RegistrationDate = source.RegistrationDate,
                MembershipTypeID = source.MembershipTypeID
            };
        }

        private void OpenViewPanel(Client client)
        {
            if (client == null) return;

            // ✅ Получаем свежую копию для просмотра
            var dbClient = _context.Clients.Find(client.ClientID);
            if (dbClient == null) return;

            EditingClient = dbClient;
            SidePanelTitle = "Просмотр клиента";
            SidePanelSubtitle = $"{client.LastName} {client.FirstName}";
            IsSidePanelEditMode = false;
            CanDeleteClient = false;
            IsSidePanelVisible = true;
        }

        private void CloseSidePanel()
        {
            IsSidePanelVisible = false;
            EditingClient = null;
        }

        // ✅ Валидация перед сохранением
        private bool CanSaveClient()
        {
            if (EditingClient == null) return false;

            if (string.IsNullOrWhiteSpace(EditingClient.FirstName) ||
                string.IsNullOrWhiteSpace(EditingClient.LastName) ||
                string.IsNullOrWhiteSpace(EditingClient.Email) ||
                string.IsNullOrWhiteSpace(EditingClient.Phone))
                return false;

            // Для юрлиц
            if (EditingClient.ClientType == "Company") // ✅ ИСПРАВЛЕНО
            {
                if (string.IsNullOrWhiteSpace(EditingClient.CompanyName) ||
                    string.IsNullOrWhiteSpace(EditingClient.INN))
                    return false;
            }

            return true;
        }

        private void SaveClient()
        {
            if (EditingClient == null || !CanSaveClient())
            {
                MessageBox.Show("Заполните все обязательные поля!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Очищаем поля юрлица для физлиц
                if (EditingClient.ClientType == "Individual") // ✅ ИСПРАВЛЕНО
                {
                    EditingClient.CompanyName = null;
                    EditingClient.INN = null;
                }

                if (EditingClient.ClientID == 0)
                {
                    EditingClient.RegistrationDate = DateTime.Now;
                    _context.Clients.Add(EditingClient);
                }
                else
                {
                    var existingClient = _context.Clients.Find(EditingClient.ClientID);
                    if (existingClient != null)
                    {
                        existingClient.FirstName = EditingClient.FirstName;
                        existingClient.LastName = EditingClient.LastName;
                        existingClient.MiddleName = EditingClient.MiddleName;
                        existingClient.Email = EditingClient.Email;
                        existingClient.Phone = EditingClient.Phone;
                        existingClient.ClientType = EditingClient.ClientType;
                        existingClient.CompanyName = EditingClient.CompanyName;
                        existingClient.INN = EditingClient.INN;
                        existingClient.IsActive = EditingClient.IsActive;
                        existingClient.MembershipTypeID = EditingClient.MembershipTypeID;
                    }
                }

                _context.SaveChanges();

                MessageBox.Show("Клиент успешно сохранён!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                LoadStatistics();
                LoadClients();
                CloseSidePanel();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var errorMessages = new System.Text.StringBuilder();
                errorMessages.AppendLine("Ошибки валидации:");
                errorMessages.AppendLine();

                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        errorMessages.AppendLine($"• {validationError.PropertyName}: {validationError.ErrorMessage}");
                    }
                }

                MessageBox.Show(errorMessages.ToString(),
                    "Ошибка валидации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                var innerException = ex.InnerException?.InnerException?.Message ?? ex.Message;

                if (innerException.Contains("UQ__") || innerException.Contains("unique"))
                {
                    MessageBox.Show("Email или телефон уже используется другим клиентом!",
                        "Дублирование данных",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show($"Ошибка базы данных:\n{innerException}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ Универсальное удаление (из таблицы и из панели)
        private void DeleteClient(Client client)
        {
            var clientToDelete = client ?? EditingClient;
            if (clientToDelete == null || clientToDelete.ClientID == 0) return;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить клиента:\n{clientToDelete.LastName} {clientToDelete.FirstName}?\n\nЭто действие нельзя отменить!",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var hasBookings = _context.Bookings.Any(b => b.ClientID == clientToDelete.ClientID);

                    if (hasBookings)
                    {
                        var confirmResult = MessageBox.Show(
                            "У этого клиента есть бронирования. Всё равно удалить?",
                            "Внимание",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Warning);

                        if (confirmResult != MessageBoxResult.Yes)
                            return;

                        // Удаляем связанные бронирования
                        var bookings = _context.Bookings.Where(b => b.ClientID == clientToDelete.ClientID).ToList();
                        _context.Bookings.RemoveRange(bookings);
                    }

                    // Находим клиента в контексте
                    var dbClient = _context.Clients.Find(clientToDelete.ClientID);
                    if (dbClient != null)
                    {
                        _context.Clients.Remove(dbClient);
                        _context.SaveChanges();

                        MessageBox.Show("Клиент успешно удалён!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);

                        LoadStatistics();
                        LoadClients();

                        if (IsSidePanelVisible)
                            CloseSidePanel();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении:\n{ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}