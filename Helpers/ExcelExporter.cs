using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using CoworkingIS.ViewModels;

namespace CoworkingIS.Helpers
{
    public static class ExcelExporter
    {
        public static void ExportDashboard(DashboardStatsDto stats, List<BookingDto> bookings)
        {
            using (var workbook = new XLWorkbook())
            {
                // ═══════════════════════════════════════════════════════════
                // 📊 Лист 1: Статистика
                // ═══════════════════════════════════════════════════════════
                var statsSheet = workbook.Worksheets.Add("Статистика");

                // Заголовок
                statsSheet.Cell(1, 1).Value = "DASHBOARD - КОВОРКИНГ";
                statsSheet.Cell(1, 1).Style.Font.Bold = true;
                statsSheet.Cell(1, 1).Style.Font.FontSize = 18;
                statsSheet.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#0EA5E9");
                statsSheet.Cell(1, 1).Style.Font.FontColor = XLColor.White;
                statsSheet.Range(1, 1, 1, 2).Merge();
                statsSheet.Range(1, 1, 1, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                statsSheet.Cell(2, 1).Value = $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}";
                statsSheet.Range(2, 1, 2, 2).Merge();
                statsSheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                statsSheet.Cell(2, 1).Style.Font.Italic = true;

                // Данные
                int row = 4;
                AddStatRow(statsSheet, row++, "Всего помещений", stats.TotalSpaces.ToString(), "#0EA5E9");
                AddStatRow(statsSheet, row++, "Занято сейчас", stats.CurrentlyOccupiedSpaces.ToString(), "#0EA5E9");
                AddStatRow(statsSheet, row++, "Всего клиентов", stats.TotalClients.ToString(), "#9333EA");
                AddStatRow(statsSheet, row++, "Активных бронирований сейчас", stats.ActiveBookingsNow.ToString(), "#06B6D4");
                AddStatRow(statsSheet, row++, "Бронирований сегодня", stats.BookingsToday.ToString(), "#06B6D4");
                AddStatRow(statsSheet, row++, "Выручка за месяц", $"{stats.RevenueThisMonth:N0} ₽", "#10B981");
                AddStatRow(statsSheet, row++, "Оплачено за месяц", $"{stats.PaidRevenueThisMonth:N0} ₽", "#10B981");

                statsSheet.Column(1).Width = 35;
                statsSheet.Column(2).Width = 25;

                // ═══════════════════════════════════════════════════════════
                // 📋 Лист 2: Последние бронирования
                // ═══════════════════════════════════════════════════════════
                var bookingsSheet = workbook.Worksheets.Add("Последние бронирования");

                // Заголовок
                bookingsSheet.Cell(1, 1).Value = "ПОСЛЕДНИЕ БРОНИРОВАНИЯ";
                bookingsSheet.Cell(1, 1).Style.Font.Bold = true;
                bookingsSheet.Cell(1, 1).Style.Font.FontSize = 16;
                bookingsSheet.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#06B6D4");
                bookingsSheet.Cell(1, 1).Style.Font.FontColor = XLColor.White;
                bookingsSheet.Range(1, 1, 1, 7).Merge();
                bookingsSheet.Range(1, 1, 1, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Заголовки столбцов
                var headers = new[] { "Код", "Клиент", "Помещение", "Начало", "Окончание", "Сумма", "Статус" };
                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = bookingsSheet.Cell(3, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#E0F2FE");
                    cell.Style.Border.BottomBorder = XLBorderStyleValues.Thick;
                    cell.Style.Border.BottomBorderColor = XLColor.FromHtml("#06B6D4");
                }

                // Данные
                row = 4;
                foreach (var booking in bookings)
                {
                    bookingsSheet.Cell(row, 1).Value = booking.BookingCode;
                    bookingsSheet.Cell(row, 1).Style.Font.FontName = "Consolas";

                    bookingsSheet.Cell(row, 2).Value = booking.ClientName;
                    bookingsSheet.Cell(row, 3).Value = booking.SpaceName;

                    bookingsSheet.Cell(row, 4).Value = booking.StartDateTime.ToString("dd.MM.yyyy HH:mm");
                    bookingsSheet.Cell(row, 5).Value = booking.EndDateTime.ToString("dd.MM.yyyy HH:mm");

                    bookingsSheet.Cell(row, 6).Value = $"{booking.TotalPrice:N0} ₽";
                    bookingsSheet.Cell(row, 6).Style.Font.Bold = true;
                    bookingsSheet.Cell(row, 6).Style.Fill.BackgroundColor = XLColor.FromHtml("#F0FDF4");

                    bookingsSheet.Cell(row, 7).Value = booking.StatusName;
                    bookingsSheet.Cell(row, 7).Style.Fill.BackgroundColor = XLColor.FromHtml(booking.StatusColor);
                    bookingsSheet.Cell(row, 7).Style.Font.FontColor = XLColor.White;
                    bookingsSheet.Cell(row, 7).Style.Font.Bold = true;
                    bookingsSheet.Cell(row, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    row++;
                }

                // Автоширина
                bookingsSheet.Columns().AdjustToContents();

                // Сохранение
                var fileName = $"Dashboard_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                var filePath = Path.Combine(desktopPath, fileName);

                workbook.SaveAs(filePath);

                // Открыть файл
                Process.Start(filePath);
            }
        }

        private static void AddStatRow(IXLWorksheet sheet, int row, string label, string value, string color)
        {
            sheet.Cell(row, 1).Value = label;
            sheet.Cell(row, 1).Style.Font.Bold = true;
            sheet.Cell(row, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#F8FAFC");

            sheet.Cell(row, 2).Value = value;
            sheet.Cell(row, 2).Style.Font.Bold = true;
            sheet.Cell(row, 2).Style.Font.FontSize = 14;
            sheet.Cell(row, 2).Style.Fill.BackgroundColor = XLColor.FromHtml(color);
            sheet.Cell(row, 2).Style.Font.FontColor = XLColor.White;
            sheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }
    }
}