using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace CoworkingIS.ViewModels
{
    public class ClientsViewModel : INotifyPropertyChanged
    {
        private readonly CoworkingDBEntities _context;

        private ObservableCollection<Client> _clients;
        private ObservableCollection<MembershipType> _membershipTypes;
        private Client _selectedClient;
        private MembershipType _selectedMembershipType;
        private string _searchText;
        private string _clientTypeFilter;
        private bool? _statusFilter;
        private int _currentPage = 1;
        private const int PageSize = 20;
        private int _totalCount;
        private int _activeCount;
        private int _membershipCount;
        private int _filteredCount;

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

        public string ClientTypeFilter
        {
            get => _clientTypeFilter;
            set
            {
                _clientTypeFilter = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public bool? StatusFilter
        {
            get => _statusFilter;
            set
            {
                _statusFilter = value;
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
            set { _filteredCount = value; OnPropertyChanged(); }
        }

        #endregion

        public ClientsViewModel()
        {
            _context = new CoworkingDBEntities();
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

            if (!string.IsNullOrEmpty(ClientTypeFilter))
            {
                query = query.Where(c => c.ClientType == ClientTypeFilter);
            }

            if (StatusFilter.HasValue)
            {
                query = query.Where(c => c.IsActive == StatusFilter.Value);
            }

            if (SelectedMembershipType != null && SelectedMembershipType.MembershipTypeID > 0)
            {
                query = query.Where(c => c.MembershipTypeID == SelectedMembershipType.MembershipTypeID);
            }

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
            ClientTypeFilter = null;
            StatusFilter = null;
            SelectedMembershipType = MembershipTypes?.FirstOrDefault();
            CurrentPage = 1;
            LoadClients();
        }

        public void PreviousPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
            }
        }

        public void NextPage()
        {
            CurrentPage++;
        }

        public void SaveClient(Client client)
        {
            try
            {
                if (client.ClientID == 0)
                {
                    _context.Clients.Add(client);
                }

                _context.SaveChanges();
                LoadStatistics();
                LoadClients();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при сохранении клиента: {ex.Message}");
            }
        }

        public void DeleteClient(Client client)
        {
            try
            {
                var hasBookings = _context.Bookings.Any(b => b.ClientID == client.ClientID);

                if (hasBookings)
                {
                    var result = MessageBox.Show(
                        "У этого клиента есть бронирования. Всё равно удалить?",
                        "Внимание",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result != MessageBoxResult.Yes)
                        return;
                }

                _context.Clients.Remove(client);
                _context.SaveChanges();

                MessageBox.Show("Клиент успешно удалён", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                LoadStatistics();
                LoadClients();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении клиента: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}