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
        private ObservableCollection<Space> _spaces;
        private ObservableCollection<SpaceType> _spaceTypes;
        private SpaceType _selectedSpaceType;
        private string _searchText;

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
            set { _selectedSpaceType = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public ICommand AddSpaceCommand { get; }
        public ICommand ClearFiltersCommand { get; }

        public SpacesViewModel()
        {
            // ✅ ИСПРАВЛЕНО: убраны лямбды с "_"
            AddSpaceCommand = new RelayCommand(() =>
                MessageBox.Show("Функция добавления в разработке."));

            ClearFiltersCommand = new RelayCommand(() =>
            {
                SelectedSpaceType = null;
                SearchText = string.Empty;
            });

            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                using (var context = new CoworkingDBEntities())
                {
                    var types = await context.SpaceTypes.OrderBy(t => t.TypeName).ToListAsync();
                    types.Insert(0, new SpaceType { TypeID = 0, TypeName = "Все типы" });
                    SpaceTypes = new ObservableCollection<SpaceType>(types);

                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ApplyFilters()
        {
            try
            {
                using (var context = new CoworkingDBEntities())
                {
                    var query = context.Spaces.Include(s => s.SpaceType).AsQueryable();

                    if (SelectedSpaceType != null && SelectedSpaceType.TypeID != 0)
                    {
                        query = query.Where(s => s.TypeID == SelectedSpaceType.TypeID);
                    }

                    if (!string.IsNullOrWhiteSpace(SearchText))
                    {
                        var search = SearchText.Trim().ToLower();
                        query = query.Where(s => s.SpaceName.ToLower().Contains(search) ||
                                                s.SpaceCode.ToLower().Contains(search));
                    }

                    var result = await query.OrderBy(s => s.SpaceName).ToListAsync();
                    Spaces = new ObservableCollection<Space>(result);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}