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
    public class SpacesViewModel : INotifyPropertyChanged
    {
        private readonly CoworkingDBEntities _context;

        private ObservableCollection<Space> _spaces;
        private ObservableCollection<SpaceType> _spaceTypes;
        private SpaceType _selectedSpaceType;
        private string _searchText;
        private Space _editingSpace;

        // Side Panel
        private bool _isSidePanelVisible;
        private bool _isSidePanelEditMode;
        private string _sidePanelTitle;
        private string _sidePanelSubtitle;
        private bool _canDeleteSpace;

        // Статистика
        private int _totalCount;
        private int _activeCount;

        #region Properties

        public ObservableCollection<Space> Spaces
        {
            get => _spaces;
            set { _spaces = value; OnPropertyChanged(); }
        }

        public ObservableCollection<SpaceType> SpaceTypes
        {
            get => _spaceTypes;
            set { _spaceTypes = value; OnPropertyChanged(); }
        }

        public SpaceType SelectedSpaceType
        {
            get => _selectedSpaceType;
            set
            {
                _selectedSpaceType = value;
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

        public Space EditingSpace
        {
            get => _editingSpace;
            set
            {
                _editingSpace = value;
                OnPropertyChanged();
            }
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

        public bool CanDeleteSpace
        {
            get => _canDeleteSpace;
            set { _canDeleteSpace = value; OnPropertyChanged(); }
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

        #endregion

        #region Commands

        public ICommand AddSpaceCommand { get; }
        public ICommand ViewSpaceCommand { get; }
        public ICommand EditSpaceCommand { get; }
        public ICommand DeleteSpaceCommand { get; }
        public ICommand SaveSpaceCommand { get; }
        public ICommand CloseSidePanelCommand { get; }
        public ICommand ClearFiltersCommand { get; }

        #endregion

        public SpacesViewModel()
        {
            _context = new CoworkingDBEntities();

            // Команды
            AddSpaceCommand = new RelayCommand(OpenCreatePanel);
            ViewSpaceCommand = new RelayCommand<Space>(OpenViewPanel);
            EditSpaceCommand = new RelayCommand<Space>(OpenEditPanel);
            DeleteSpaceCommand = new RelayCommand<Space>(DeleteSpace);
            SaveSpaceCommand = new RelayCommand(SaveSpace, CanSaveSpace);
            CloseSidePanelCommand = new RelayCommand(CloseSidePanel);
            ClearFiltersCommand = new RelayCommand(ClearFilters);
        }

        public void LoadData()
        {
            LoadSpaceTypes();
            LoadStatistics();
            ApplyFilters();
        }

        private void LoadSpaceTypes()
        {
            try
            {
                var types = _context.SpaceTypes.OrderBy(t => t.TypeName).ToList();
                var allTypes = new ObservableCollection<SpaceType>
                {
                    new SpaceType { TypeID = 0, TypeName = "Все типы" }
                };

                foreach (var type in types)
                {
                    allTypes.Add(type);
                }

                SpaceTypes = allTypes;
                SelectedSpaceType = allTypes.First();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                TotalCount = _context.Spaces.Count();
                ActiveCount = _context.Spaces.Count(s => s.IsActive == true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            try
            {
                var query = _context.Spaces.Include(s => s.SpaceType).AsQueryable();

                // Фильтр по типу
                if (SelectedSpaceType != null && SelectedSpaceType.TypeID != 0)
                {
                    query = query.Where(s => s.TypeID == SelectedSpaceType.TypeID);
                }

                // Поиск
                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    var search = SearchText.Trim().ToLower();
                    query = query.Where(s =>
                        s.SpaceName.ToLower().Contains(search) ||
                        s.SpaceCode.ToLower().Contains(search));
                }

                var result = query.OrderBy(s => s.SpaceName).ToList();
                Spaces = new ObservableCollection<Space>(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearFilters()
        {
            SearchText = string.Empty;
            SelectedSpaceType = SpaceTypes?.FirstOrDefault();
        }

        #region Side Panel Methods

        private void OpenCreatePanel()
        {
            EditingSpace = new Space
            {
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            SidePanelTitle = "Новое помещение";
            SidePanelSubtitle = "Создание нового помещения";
            IsSidePanelEditMode = true;
            CanDeleteSpace = false;
            IsSidePanelVisible = true;
        }

        private void OpenViewPanel(Space space)
        {
            if (space == null) return;

            var dbSpace = _context.Spaces.Include(s => s.SpaceType).FirstOrDefault(s => s.SpaceID == space.SpaceID);
            if (dbSpace == null) return;

            EditingSpace = dbSpace;
            SidePanelTitle = "Просмотр помещения";
            SidePanelSubtitle = dbSpace.SpaceName;
            IsSidePanelEditMode = false;
            CanDeleteSpace = false;
            IsSidePanelVisible = true;
        }

        private void OpenEditPanel(Space space)
        {
            if (space == null) return;

            var dbSpace = _context.Spaces.Include(s => s.SpaceType).FirstOrDefault(s => s.SpaceID == space.SpaceID);
            if (dbSpace == null)
            {
                MessageBox.Show("Помещение не найдено", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            EditingSpace = dbSpace;
            SidePanelTitle = "Редактирование";
            SidePanelSubtitle = dbSpace.SpaceName;
            IsSidePanelEditMode = true;
            CanDeleteSpace = true;
            IsSidePanelVisible = true;
        }

        private void CloseSidePanel()
        {
            // Отменяем изменения
            if (EditingSpace != null)
            {
                var entry = _context.Entry(EditingSpace);
                if (entry.State == System.Data.Entity.EntityState.Modified)
                {
                    entry.Reload();
                }
            }

            IsSidePanelVisible = false;
            EditingSpace = null;
        }

        private bool CanSaveSpace()
        {
            if (EditingSpace == null) return false;

            return !string.IsNullOrWhiteSpace(EditingSpace.SpaceName) &&
                   !string.IsNullOrWhiteSpace(EditingSpace.SpaceCode) &&
                   EditingSpace.TypeID > 0 &&
                   EditingSpace.Capacity > 0 &&
                   EditingSpace.HourlyRate > 0;
        }

        private void SaveSpace()
        {
            if (EditingSpace == null || !CanSaveSpace())
            {
                MessageBox.Show("Заполните все обязательные поля!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (EditingSpace.SpaceID == 0)
                {
                    // Создание
                    EditingSpace.CreatedDate = DateTime.Now;
                    _context.Spaces.Add(EditingSpace);
                }
                else
                {
                    // Обновление
                    var existingSpace = _context.Spaces.Find(EditingSpace.SpaceID);
                    if (existingSpace != null)
                    {
                        existingSpace.SpaceName = EditingSpace.SpaceName;
                        existingSpace.SpaceCode = EditingSpace.SpaceCode;
                        existingSpace.TypeID = EditingSpace.TypeID;
                        existingSpace.Capacity = EditingSpace.Capacity;
                        existingSpace.Floor = EditingSpace.Floor;
                        existingSpace.HourlyRate = EditingSpace.HourlyRate;
                        existingSpace.Description = EditingSpace.Description;
                        existingSpace.IsActive = EditingSpace.IsActive;
                    }
                }

                _context.SaveChanges();

                MessageBox.Show("Помещение успешно сохранено!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                LoadStatistics();
                ApplyFilters();
                CloseSidePanel();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteSpace(Space space)
        {
            var spaceToDelete = space ?? EditingSpace;
            if (spaceToDelete == null || spaceToDelete.SpaceID == 0) return;

            var result = MessageBox.Show(
                $"Удалить помещение '{spaceToDelete.SpaceName}'?\n\nЭто действие нельзя отменить!",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Проверяем наличие бронирований
                    var hasBookings = _context.Bookings.Any(b => b.SpaceID == spaceToDelete.SpaceID);

                    if (hasBookings)
                    {
                        var confirmResult = MessageBox.Show(
                            "У этого помещения есть бронирования. Всё равно удалить?",
                            "Внимание",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Warning);

                        if (confirmResult != MessageBoxResult.Yes)
                            return;

                        // Удаляем связанные бронирования
                        var bookings = _context.Bookings.Where(b => b.SpaceID == spaceToDelete.SpaceID).ToList();
                        _context.Bookings.RemoveRange(bookings);
                    }

                    var dbSpace = _context.Spaces.Find(spaceToDelete.SpaceID);
                    if (dbSpace != null)
                    {
                        _context.Spaces.Remove(dbSpace);
                        _context.SaveChanges();

                        MessageBox.Show("Помещение успешно удалено!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);

                        LoadStatistics();
                        ApplyFilters();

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
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}