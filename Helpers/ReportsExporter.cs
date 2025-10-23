using System;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Linq;
using ClosedXML.Excel;

namespace CoworkingIS.Helpers
{
    public static class ReportsExporter
    {
        public static void ExportBookingsReport(DateTime startDate, DateTime endDate)
        {
            using (var context = new CoworkingDBEntities())
            {
                var bookings = context.Bookings
                    .Include(b => b.Client)
                    .Include(b => b.Space)
                    .Include(b => b.BookingStatus)
                    .Where(b => b.StartDateTime >= startDate && b.StartDateTime <= endDate)
                    .OrderBy(b => b.StartDateTime)
                    .ToList();

                using (var workbook = new XLWorkbook())
                {
                    var sheet = workbook.Worksheets.Add("Бронирования");

                    // Заголовок
                    sheet.Cell(1, 1).Value = "ОТЧЁТ ПО БРОНИРОВАНИЯМ";
                    sheet.Cell(1, 1).Style.Font.Bold = true;
                    sheet.Cell(1, 1).Style.Font.FontSize = 18;
                    sheet.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#0EA5E9");
                    sheet.Cell(1, 1).Style.Font.FontColor = XLColor.White;
                    sheet.Range(1, 1, 1, 8).Merge();
                    sheet.Range(1, 1, 1, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    sheet.Cell(2, 1).Value = $"Период: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}";
                    sheet.Range(2, 1, 2, 8).Merge();
                    sheet.Range(2, 1, 2, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // Шапка
                    var headers = new[] { "Код", "Клиент", "Помещение", "Начало", "Окончание", "Сумма", "Статус", "Оплачено" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = sheet.Cell(4, i + 1);
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#E0F2FE");
                    }

                    // Данные
                    int row = 5;
                    foreach (var booking in bookings)
                    {
                        sheet.Cell(row, 1).Value = booking.BookingCode;
                        var clientName = $"{booking.Client.FirstName} {booking.Client.LastName}".Trim();
                        if (string.IsNullOrEmpty(clientName))
                            clientName = booking.Client.CompanyName;
                        sheet.Cell(row, 2).Value = clientName;
                        sheet.Cell(row, 3).Value = booking.Space.SpaceName;
                        sheet.Cell(row, 4).Value = booking.StartDateTime.ToString("dd.MM.yyyy HH:mm");
                        sheet.Cell(row, 5).Value = booking.EndDateTime.ToString("dd.MM.yyyy HH:mm");
                        sheet.Cell(row, 6).Value = $"{booking.TotalPrice:N0} ₽";
                        sheet.Cell(row, 7).Value = booking.BookingStatus.StatusName;
                        sheet.Cell(row, 8).Value = booking.IsPaid == true ? "Да" : "Нет";
                        row++;
                    }

                    // Итоги
                    row++;
                    sheet.Cell(row, 5).Value = "ИТОГО:";
                    sheet.Cell(row, 5).Style.Font.Bold = true;
                    sheet.Cell(row, 6).Value = $"{bookings.Sum(b => b.TotalPrice):N0} ₽";
                    sheet.Cell(row, 6).Style.Font.Bold = true;
                    sheet.Cell(row, 6).Style.Fill.BackgroundColor = XLColor.FromHtml("#D1FAE5");

                    sheet.Columns().AdjustToContents();

                    var fileName = $"Bookings_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);
                    workbook.SaveAs(filePath);
                    Process.Start(filePath);
                }
            }
        }

        public static void ExportRevenueReport(DateTime startDate, DateTime endDate)
        {
            using (var context = new CoworkingDBEntities())
            {
                var bookings = context.Bookings
                    .Where(b => b.StartDateTime >= startDate && b.StartDateTime <= endDate)
                    .ToList();

                using (var workbook = new XLWorkbook())
                {
                    var sheet = workbook.Worksheets.Add("Выручка");

                    sheet.Cell(1, 1).Value = "ФИНАНСОВЫЙ ОТЧЁТ";
                    sheet.Cell(1, 1).Style.Font.Bold = true;
                    sheet.Cell(1, 1).Style.Font.FontSize = 18;
                    sheet.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#10B981");
                    sheet.Cell(1, 1).Style.Font.FontColor = XLColor.White;
                    sheet.Range(1, 1, 1, 3).Merge();

                    sheet.Cell(2, 1).Value = $"Период: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}";
                    sheet.Range(2, 1, 2, 3).Merge();

                    int row = 4;
                    sheet.Cell(row, 1).Value = "Общая выручка:";
                    sheet.Cell(row, 1).Style.Font.Bold = true;
                    sheet.Cell(row, 2).Value = $"{bookings.Sum(b => b.TotalPrice):N0} ₽";
                    sheet.Cell(row, 2).Style.Font.Bold = true;
                    sheet.Cell(row, 2).Style.Fill.BackgroundColor = XLColor.FromHtml("#D1FAE5");
                    row++;

                    sheet.Cell(row, 1).Value = "Оплачено:";
                    var paidAmount = bookings.Where(b => b.IsPaid == true).Sum(b => b.TotalPrice);
                    sheet.Cell(row, 2).Value = $"{paidAmount:N0} ₽";
                    sheet.Cell(row, 2).Style.Fill.BackgroundColor = XLColor.FromHtml("#A7F3D0");
                    row++;

                    sheet.Cell(row, 1).Value = "Ожидает оплаты:";
                    var unpaidAmount = bookings.Where(b => b.IsPaid != true).Sum(b => b.TotalPrice);
                    sheet.Cell(row, 2).Value = $"{unpaidAmount:N0} ₽";
                    sheet.Cell(row, 2).Style.Fill.BackgroundColor = XLColor.FromHtml("#FEF3C7");

                    sheet.Columns().AdjustToContents();

                    var fileName = $"Revenue_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);
                    workbook.SaveAs(filePath);
                    Process.Start(filePath);
                }
            }
        }

        public static void ExportSpacesReport(DateTime startDate, DateTime endDate)
        {
            using (var context = new CoworkingDBEntities())
            {
                var stats = context.Spaces
                    .Include(s => s.SpaceType)
                    .ToList()
                    .Select(s => new
                    {
                        s.SpaceCode,
                        s.SpaceName,
                        TypeName = s.SpaceType?.TypeName ?? "—",
                        s.Capacity,
                        s.HourlyRate,
                        BookingsCount = s.Bookings.Count(b => b.StartDateTime >= startDate && b.StartDateTime <= endDate),
                        Revenue = s.Bookings.Where(b => b.StartDateTime >= startDate && b.StartDateTime <= endDate).Sum(b => (decimal?)b.TotalPrice) ?? 0
                    })
                    .OrderByDescending(s => s.Revenue)
                    .ToList();

                using (var workbook = new XLWorkbook())
                {
                    var sheet = workbook.Worksheets.Add("Помещения");

                    sheet.Cell(1, 1).Value = "ОТЧЁТ ПО ПОМЕЩЕНИЯМ";
                    sheet.Cell(1, 1).Style.Font.Bold = true;
                    sheet.Cell(1, 1).Style.Font.FontSize = 18;
                    sheet.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#9333EA");
                    sheet.Cell(1, 1).Style.Font.FontColor = XLColor.White;
                    sheet.Range(1, 1, 1, 7).Merge();

                    sheet.Cell(2, 1).Value = $"Период: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}";
                    sheet.Range(2, 1, 2, 7).Merge();

                    var headers = new[] { "Код", "Название", "Тип", "Вместимость", "Тариф/час", "Бронирований", "Выручка" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = sheet.Cell(4, i + 1);
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F3E8FF");
                    }

                    int row = 5;
                    foreach (var space in stats)
                    {
                        sheet.Cell(row, 1).Value = space.SpaceCode;
                        sheet.Cell(row, 2).Value = space.SpaceName;
                        sheet.Cell(row, 3).Value = space.TypeName;
                        sheet.Cell(row, 4).Value = space.Capacity;
                        sheet.Cell(row, 5).Value = $"{space.HourlyRate:N0} ₽";
                        sheet.Cell(row, 6).Value = space.BookingsCount;
                        sheet.Cell(row, 7).Value = $"{space.Revenue:N0} ₽";
                        row++;
                    }

                    sheet.Columns().AdjustToContents();

                    var fileName = $"Spaces_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);
                    workbook.SaveAs(filePath);
                    Process.Start(filePath);
                }
            }
        }
    }
}