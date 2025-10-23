using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CoworkingIS.Commands;
using CoworkingIS.Helpers;

namespace CoworkingIS.ViewModels
{
    public class ReportsViewModel : INotifyPropertyChanged
    {
        private DateTime? _startDate;
        private DateTime? _endDate;

        public DateTime? StartDate
        {
            get => _startDate;
            set
            {
                _startDate = value;
                OnPropertyChanged();
                RaiseCanExecuteChanged();
            }
        }

        public DateTime? EndDate
        {
            get => _endDate;
            set
            {
                _endDate = value;
                OnPropertyChanged();
                RaiseCanExecuteChanged();
            }
        }

        public ICommand GenerateReportCommand { get; }
        public ICommand ExportBookingsReportCommand { get; }
        public ICommand ExportRevenueReportCommand { get; }
        public ICommand ExportSpacesReportCommand { get; }

        public ReportsViewModel()
        {
            // По умолчанию - текущий месяц
            var now = DateTime.Now;
            StartDate = new DateTime(now.Year, now.Month, 1);
            EndDate = now.Date;

            GenerateReportCommand = new RelayCommand(GenerateReport, CanGenerateReport);
            ExportBookingsReportCommand = new RelayCommand(ExportBookingsReport, CanGenerateReport);
            ExportRevenueReportCommand = new RelayCommand(ExportRevenueReport, CanGenerateReport);
            ExportSpacesReportCommand = new RelayCommand(ExportSpacesReport, CanGenerateReport);
        }

        private void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }

        private bool CanGenerateReport()
        {
            return StartDate.HasValue && EndDate.HasValue && StartDate.Value <= EndDate.Value;
        }

        private void GenerateReport()
        {
            MessageBox.Show(
                $"Отчёт за период:\n{StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}",
                "Генерация отчёта",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void ExportBookingsReport()
        {
            if (!ValidateDates()) return;

            try
            {
                ReportsExporter.ExportBookingsReport(StartDate.Value, EndDate.Value);

                MessageBox.Show(
                    "Отчёт по бронированиям успешно экспортирован!\nФайл сохранён на Рабочем столе.",
                    "Экспорт завершён",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка экспорта отчёта:\n\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ExportRevenueReport()
        {
            if (!ValidateDates()) return;

            try
            {
                ReportsExporter.ExportRevenueReport(StartDate.Value, EndDate.Value);

                MessageBox.Show(
                    "Отчёт по выручке успешно экспортирован!\nФайл сохранён на Рабочем столе.",
                    "Экспорт завершён",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка экспорта отчёта:\n\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ExportSpacesReport()
        {
            if (!ValidateDates()) return;

            try
            {
                ReportsExporter.ExportSpacesReport(StartDate.Value, EndDate.Value);

                MessageBox.Show(
                    "Отчёт по помещениям успешно экспортирован!\nФайл сохранён на Рабочем столе.",
                    "Экспорт завершён",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка экспорта отчёта:\n\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private bool ValidateDates()
        {
            if (!StartDate.HasValue || !EndDate.HasValue)
            {
                MessageBox.Show(
                    "Укажите даты начала и окончания периода",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return false;
            }

            if (StartDate.Value > EndDate.Value)
            {
                MessageBox.Show(
                    "Дата начала не может быть позже даты окончания",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}