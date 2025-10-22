using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using CoworkingIS.ViewModels;

namespace CoworkingIS.Views
{
    public partial class ClientsView : UserControl
    {
        private ClientsViewModel ViewModel => DataContext as ClientsViewModel;
        private Client _currentClient;
        private bool _isEditMode;

        // Ссылки на элементы Side Panel
        private TextBlock _panelTitle;
        private TextBlock _panelSubtitle;
        private MaterialDesignThemes.Wpf.PackIcon _panelIcon;
        private StackPanel _panelContent;
        private Border _panelActions;

        public ClientsView()
        {
            InitializeComponent();
            Loaded += ClientsView_Loaded;
        }

        private void ClientsView_Loaded(object sender, RoutedEventArgs e)
        {
            // Получаем ссылки на элементы из XAML
            _panelTitle = (TextBlock)this.FindName("PanelTitle");
            _panelSubtitle = (TextBlock)this.FindName("PanelSubtitle");
            _panelIcon = (MaterialDesignThemes.Wpf.PackIcon)this.FindName("PanelIcon");
            _panelContent = (StackPanel)this.FindName("PanelContent");
            _panelActions = (Border)this.FindName("PanelActions");

            if (ViewModel != null)
            {
                ViewModel.LoadData();
            }
        }

        #region Фильтры

        private void ClientTypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ViewModel == null) return;

            var combo = sender as ComboBox;
            switch (combo.SelectedIndex)
            {
                case 0: ViewModel.ClientTypeFilter = null; break;
                case 1: ViewModel.ClientTypeFilter = "Физическое лицо"; break;
                case 2: ViewModel.ClientTypeFilter = "Юридическое лицо"; break;
            }
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ViewModel == null) return;

            var combo = sender as ComboBox;
            switch (combo.SelectedIndex)
            {
                case 0: ViewModel.StatusFilter = null; break;
                case 1: ViewModel.StatusFilter = true; break;
                case 2: ViewModel.StatusFilter = false; break;
            }
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            ViewModel?.ResetFilters();
        }

        #endregion

        #region Пагинация

        private void PreviousPage_Click(object sender, RoutedEventArgs e)
        {
            ViewModel?.PreviousPage();
        }

        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
            ViewModel?.NextPage();
        }

        #endregion

        #region Side Panel Events

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            OpenSidePanelForCreate();
        }

        private void EditClient_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Client client)
            {
                OpenSidePanelForEdit(client);
            }
        }

        private void ClientsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ViewModel?.SelectedClient != null)
            {
                OpenSidePanelForView(ViewModel.SelectedClient);
            }
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Client client)
            {
                DeleteClient(client);
            }
        }

        private void CloseSidePanel_Click(object sender, RoutedEventArgs e)
        {
            CloseSidePanel();
        }

        private void SaveClient_Click(object sender, RoutedEventArgs e)
        {
            SaveClient();
        }

        #endregion

        #region Side Panel Logic

        private void OpenSidePanelForCreate()
        {
            _currentClient = new Client
            {
                ClientType = "Физическое лицо",
                IsActive = true,
                RegistrationDate = DateTime.Now
            };
            _isEditMode = true;

            if (_panelTitle != null) _panelTitle.Text = "Новый клиент";
            if (_panelSubtitle != null) _panelSubtitle.Text = "Создание нового клиента";
            if (_panelIcon != null) _panelIcon.Kind = MaterialDesignThemes.Wpf.PackIconKind.AccountPlus;

            LoadEditForm();
            ShowSidePanel();
        }

        private void OpenSidePanelForEdit(Client client)
        {
            _currentClient = client;
            _isEditMode = true;

            if (_panelTitle != null) _panelTitle.Text = "Редактирование";
            if (_panelSubtitle != null) _panelSubtitle.Text = $"{client.LastName} {client.FirstName}";
            if (_panelIcon != null) _panelIcon.Kind = MaterialDesignThemes.Wpf.PackIconKind.AccountEdit;

            LoadEditForm();
            ShowSidePanel();
        }

        private void OpenSidePanelForView(Client client)
        {
            _currentClient = client;
            _isEditMode = false;

            if (_panelTitle != null) _panelTitle.Text = "Просмотр клиента";
            if (_panelSubtitle != null) _panelSubtitle.Text = $"{client.LastName} {client.FirstName}";
            if (_panelIcon != null) _panelIcon.Kind = MaterialDesignThemes.Wpf.PackIconKind.AccountDetails;

            LoadViewForm();
            ShowSidePanel();
        }

        private void ShowSidePanel()
        {
            var widthAnimation = new DoubleAnimation
            {
                From = 0,
                To = 450,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            var scaleAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            SidePanel.BeginAnimation(WidthProperty, widthAnimation);
            ((ScaleTransform)SidePanel.RenderTransform).BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
        }

        private void CloseSidePanel()
        {
            var widthAnimation = new DoubleAnimation
            {
                From = 450,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(250),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            var scaleAnimation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(250),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            widthAnimation.Completed += (s, e) =>
            {
                if (_panelContent != null)
                {
                    _panelContent.Children.Clear();
                }
            };

            SidePanel.BeginAnimation(WidthProperty, widthAnimation);
            ((ScaleTransform)SidePanel.RenderTransform).BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
        }

        #endregion

        #region Form Loading

        private void LoadEditForm()
        {
            if (_panelContent == null || _panelActions == null) return;

            _panelContent.Children.Clear();
            _panelActions.Visibility = Visibility.Visible;

            // Тип клиента
            AddSectionTitle("Тип клиента");

            var typePanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 0, 0, 20)
            };

            var radioIndividual = new RadioButton
            {
                Content = "Физ. лицо",
                GroupName = "ClientType",
                IsChecked = _currentClient.ClientType == "Физическое лицо",
                Margin = new Thickness(0, 0, 20, 0),
                Tag = "individual"
            };
            radioIndividual.Checked += ClientTypeRadio_Changed;

            var radioCompany = new RadioButton
            {
                Content = "Юр. лицо",
                GroupName = "ClientType",
                IsChecked = _currentClient.ClientType == "Юридическое лицо",
                Tag = "company"
            };
            radioCompany.Checked += ClientTypeRadio_Changed;

            typePanel.Children.Add(radioIndividual);
            typePanel.Children.Add(radioCompany);
            _panelContent.Children.Add(typePanel);

            // Персональные данные
            AddSectionTitle("Персональные данные");

            AddTextBox("LastName", "Фамилия *", _currentClient.LastName);
            AddTextBox("FirstName", "Имя *", _currentClient.FirstName);
            AddTextBox("MiddleName", "Отчество", _currentClient.MiddleName);
            AddTextBox("Email", "Email *", _currentClient.Email);
            AddTextBox("Phone", "Телефон *", _currentClient.Phone);

            // Данные компании
            var companyPanel = new StackPanel
            {
                Name = "CompanyPanel",
                Margin = new Thickness(0, 10, 0, 0)
            };

            if (_currentClient.ClientType == "Юридическое лицо")
            {
                AddSectionTitle("Данные компании", companyPanel);
                AddTextBox("CompanyName", "Название компании *", _currentClient.CompanyName, companyPanel);
                AddTextBox("INN", "ИНН *", _currentClient.INN, companyPanel);
            }

            _panelContent.Children.Add(companyPanel);

            // Абонемент
            AddSectionTitle("Абонемент");

            var membershipCombo = new ComboBox
            {
                Name = "MembershipTypeCombo",
                Height = 50,
                Margin = new Thickness(0, 0, 0, 15),
                ItemsSource = ViewModel?.MembershipTypes,
                DisplayMemberPath = "TypeName",
                SelectedValuePath = "MembershipTypeID"
            };

            if (_currentClient.MembershipTypeID.HasValue)
            {
                membershipCombo.SelectedValue = _currentClient.MembershipTypeID.Value;
            }
            else
            {
                membershipCombo.SelectedIndex = 0;
            }

            MaterialDesignThemes.Wpf.HintAssist.SetHint(membershipCombo, "Тип абонемента");
            _panelContent.Children.Add(membershipCombo);

            var dateGrid = new Grid { Margin = new Thickness(0, 0, 0, 15) };
            dateGrid.ColumnDefinitions.Add(new ColumnDefinition());
            dateGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            dateGrid.ColumnDefinitions.Add(new ColumnDefinition());

            var startDate = new DatePicker
            {
                Name = "MembershipStartDate",
                Height = 50,
                SelectedDate = _currentClient.MembershipStartDate
            };
            MaterialDesignThemes.Wpf.HintAssist.SetHint(startDate, "Дата начала");
            Grid.SetColumn(startDate, 0);

            var endDate = new DatePicker
            {
                Name = "MembershipEndDate",
                Height = 50,
                SelectedDate = _currentClient.MembershipEndDate
            };
            MaterialDesignThemes.Wpf.HintAssist.SetHint(endDate, "Дата окончания");
            Grid.SetColumn(endDate, 2);

            dateGrid.Children.Add(startDate);
            dateGrid.Children.Add(endDate);
            _panelContent.Children.Add(dateGrid);

            // Статус
            var activeCheckbox = new CheckBox
            {
                Name = "IsActiveCheckBox",
                Content = "Активный клиент",
                IsChecked = _currentClient.IsActive ?? true,
                Margin = new Thickness(0, 10, 0, 15)
            };
            _panelContent.Children.Add(activeCheckbox);

            // Примечания
            AddSectionTitle("Примечания");

            var notesBox = new TextBox
            {
                Name = "NotesTextBox",
                Text = _currentClient.Notes,
                Height = 80,
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Margin = new Thickness(0, 0, 0, 15)
            };
            MaterialDesignThemes.Wpf.HintAssist.SetHint(notesBox, "Дополнительная информация");
            _panelContent.Children.Add(notesBox);
        }

        private void LoadViewForm()
        {
            if (_panelContent == null || _panelActions == null) return;

            _panelContent.Children.Clear();
            _panelActions.Visibility = Visibility.Collapsed;

            // Основная информация
            AddSectionTitle("Основная информация");

            AddViewField("ФИО", $"{_currentClient.LastName} {_currentClient.FirstName} {_currentClient.MiddleName}".Trim());
            AddViewField("Тип", _currentClient.ClientType);

            var statusBorder = new Border
            {
                Background = _currentClient.IsActive == true
                    ? new SolidColorBrush(Color.FromRgb(16, 185, 129))
                    : new SolidColorBrush(Color.FromRgb(148, 163, 184)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12, 6, 12, 6),
                Margin = new Thickness(0, 0, 0, 15),
                HorizontalAlignment = HorizontalAlignment.Left
            };

            var statusText = new TextBlock
            {
                Text = _currentClient.IsActive == true ? "Активен" : "Неактивен",
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 12
            };

            statusBorder.Child = statusText;
            _panelContent.Children.Add(statusBorder);

            // Контакты
            AddSectionTitle("Контактная информация");
            AddViewField("Email", _currentClient.Email);
            AddViewField("Телефон", _currentClient.Phone);
            AddViewField("Дата регистрации", _currentClient.RegistrationDate?.ToString("dd.MM.yyyy"));

            // Данные компании
            if (!string.IsNullOrEmpty(_currentClient.CompanyName))
            {
                AddSectionTitle("Данные компании");
                AddViewField("Название", _currentClient.CompanyName);
                AddViewField("ИНН", _currentClient.INN);
            }

            // Абонемент
            if (_currentClient.MembershipType != null)
            {
                AddSectionTitle("Абонемент");

                var membershipBorder = new Border
                {
                    Background = new SolidColorBrush(Color.FromRgb(254, 243, 199)),
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(15, 15, 15, 15),
                    Margin = new Thickness(0, 0, 0, 15)
                };

                var membershipStack = new StackPanel();

                AddViewField("Тип", _currentClient.MembershipType.TypeName, membershipStack);
                AddViewField("Дата начала", _currentClient.MembershipStartDate?.ToString("dd.MM.yyyy"), membershipStack);
                AddViewField("Дата окончания", _currentClient.MembershipEndDate?.ToString("dd.MM.yyyy"), membershipStack);

                membershipBorder.Child = membershipStack;
                _panelContent.Children.Add(membershipBorder);
            }

            // Примечания
            if (!string.IsNullOrEmpty(_currentClient.Notes))
            {
                AddSectionTitle("Примечания");

                var notesBorder = new Border
                {
                    Background = new SolidColorBrush(Color.FromRgb(248, 250, 252)),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(15, 15, 15, 15),
                    Margin = new Thickness(0, 0, 0, 15)
                };

                var notesText = new TextBlock
                {
                    Text = _currentClient.Notes,
                    TextWrapping = TextWrapping.Wrap,
                    FontSize = 13
                };

                notesBorder.Child = notesText;
                _panelContent.Children.Add(notesBorder);
            }

            // Кнопка редактирования
            var editButton = new Button
            {
                Content = "Редактировать",
                Height = 44,
                Margin = new Thickness(0, 20, 0, 0),
                Cursor = Cursors.Hand
            };
            editButton.Click += (s, e) => OpenSidePanelForEdit(_currentClient);
            _panelContent.Children.Add(editButton);
        }

        #endregion

        #region Helper Methods

        private void AddSectionTitle(string title, Panel parent = null)
        {
            var titleBlock = new TextBlock
            {
                Text = title,
                FontWeight = FontWeights.SemiBold,
                FontSize = 14,
                Margin = new Thickness(0, 15, 0, 10)
            };

            var targetPanel = parent ?? _panelContent;
            if (targetPanel != null)
            {
                targetPanel.Children.Add(titleBlock);
            }
        }

        private void AddTextBox(string name, string hint, string value, Panel parent = null)
        {
            var textBox = new TextBox
            {
                Name = name,
                Text = value ?? string.Empty,
                Height = 50,
                Margin = new Thickness(0, 0, 0, 15)
            };

            MaterialDesignThemes.Wpf.HintAssist.SetHint(textBox, hint);

            var targetPanel = parent ?? _panelContent;
            if (targetPanel != null)
            {
                targetPanel.Children.Add(textBox);
            }
        }

        private void AddViewField(string label, string value, Panel parent = null)
        {
            if (string.IsNullOrEmpty(value)) return;

            var grid = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            grid.ColumnDefinitions.Add(new ColumnDefinition());

            var labelBlock = new TextBlock
            {
                Text = label + ":",
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139))
            };
            Grid.SetColumn(labelBlock, 0);

            var valueBlock = new TextBlock
            {
                Text = value,
                FontSize = 13,
                FontWeight = FontWeights.Medium,
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetColumn(valueBlock, 1);

            grid.Children.Add(labelBlock);
            grid.Children.Add(valueBlock);

            var targetPanel = parent ?? _panelContent;
            if (targetPanel != null)
            {
                targetPanel.Children.Add(grid);
            }
        }

        private void ClientTypeRadio_Changed(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton radio && radio.Tag is string tag && _panelContent != null)
            {
                var companyPanel = _panelContent.Children.OfType<StackPanel>()
                    .FirstOrDefault(p => p.Name == "CompanyPanel");

                if (companyPanel != null)
                {
                    companyPanel.Children.Clear();

                    if (tag == "company")
                    {
                        AddSectionTitle("Данные компании", companyPanel);
                        AddTextBox("CompanyName", "Название компании *", _currentClient.CompanyName, companyPanel);
                        AddTextBox("INN", "ИНН *", _currentClient.INN, companyPanel);
                    }
                }
            }
        }

        private void SaveClient()
        {
            try
            {
                // Валидация
                var lastName = FindTextBox("LastName");
                var firstName = FindTextBox("FirstName");
                var email = FindTextBox("Email");
                var phone = FindTextBox("Phone");

                if (string.IsNullOrWhiteSpace(lastName?.Text))
                {
                    MessageBox.Show("Введите фамилию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(firstName?.Text))
                {
                    MessageBox.Show("Введите имя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(email?.Text))
                {
                    MessageBox.Show("Введите email", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(phone?.Text))
                {
                    MessageBox.Show("Введите телефон", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Сохранение данных
                var isIndividual = _panelContent?.Children.OfType<StackPanel>()
                    .FirstOrDefault()?.Children.OfType<RadioButton>()
                    .FirstOrDefault(r => r.Tag?.ToString() == "individual")?.IsChecked == true;

                _currentClient.ClientType = isIndividual ? "Физическое лицо" : "Юридическое лицо";
                _currentClient.LastName = lastName.Text.Trim();
                _currentClient.FirstName = firstName.Text.Trim();
                _currentClient.MiddleName = FindTextBox("MiddleName")?.Text?.Trim();
                _currentClient.Email = email.Text.Trim();
                _currentClient.Phone = phone.Text.Trim();

                if (!isIndividual)
                {
                    var companyName = FindTextBox("CompanyName");
                    var inn = FindTextBox("INN");

                    if (string.IsNullOrWhiteSpace(companyName?.Text))
                    {
                        MessageBox.Show("Введите название компании", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(inn?.Text))
                    {
                        MessageBox.Show("Введите ИНН", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    _currentClient.CompanyName = companyName.Text.Trim();
                    _currentClient.INN = inn.Text.Trim();
                }
                else
                {
                    _currentClient.CompanyName = null;
                    _currentClient.INN = null;
                }

                var membershipCombo = FindComboBox("MembershipTypeCombo");
                if (membershipCombo?.SelectedItem is MembershipType membership && membership.MembershipTypeID > 0)
                {
                    _currentClient.MembershipTypeID = membership.MembershipTypeID;
                    _currentClient.MembershipStartDate = FindDatePicker("MembershipStartDate")?.SelectedDate;
                    _currentClient.MembershipEndDate = FindDatePicker("MembershipEndDate")?.SelectedDate;
                }
                else
                {
                    _currentClient.MembershipTypeID = null;
                    _currentClient.MembershipStartDate = null;
                    _currentClient.MembershipEndDate = null;
                }

                _currentClient.IsActive = FindCheckBox("IsActiveCheckBox")?.IsChecked ?? true;
                _currentClient.Notes = FindTextBox("NotesTextBox")?.Text?.Trim();

                // Сохранение в БД
                ViewModel?.SaveClient(_currentClient);

                MessageBox.Show("Клиент успешно сохранён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                CloseSidePanel();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteClient(Client client)
        {
            if (client == null) return;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить клиента:\n{client.LastName} {client.FirstName}?\n\nЭто действие нельзя отменить!",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                ViewModel?.DeleteClient(client);
            }
        }

        private TextBox FindTextBox(string name)
        {
            if (_panelContent == null) return null;

            return _panelContent.Children.OfType<TextBox>().FirstOrDefault(t => t.Name == name) ??
                   _panelContent.Children.OfType<StackPanel>().SelectMany(p => p.Children.OfType<TextBox>()).FirstOrDefault(t => t.Name == name);
        }

        private ComboBox FindComboBox(string name)
        {
            if (_panelContent == null) return null;
            return _panelContent.Children.OfType<ComboBox>().FirstOrDefault(c => c.Name == name);
        }

        private DatePicker FindDatePicker(string name)
        {
            if (_panelContent == null) return null;
            return _panelContent.Children.OfType<Grid>().SelectMany(g => g.Children.OfType<DatePicker>()).FirstOrDefault(d => d.Name == name);
        }

        private CheckBox FindCheckBox(string name)
        {
            if (_panelContent == null) return null;
            return _panelContent.Children.OfType<CheckBox>().FirstOrDefault(c => c.Name == name);
        }

        #endregion
    }
}