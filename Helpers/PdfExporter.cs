using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using CoworkingIS.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CoworkingIS.Helpers
{
    public static class PdfExporter
    {
        public static void ExportDashboard(DashboardStatsDto stats, List<BookingDto> bookings)
        {
            // Лицензия (для некоммерческого использования)
            QuestPDF.Settings.License = LicenseType.Community;

            var fileName = $"Dashboard_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var filePath = Path.Combine(desktopPath, fileName);

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    // Заголовок
                    page.Header()
                        .Height(100)
                        .Background(Colors.Blue.Lighten2)
                        .Padding(20)
                        .Column(column =>
                        {
                            column.Item().Text("DASHBOARD - КОВОРКИНГ")
                                .FontSize(24)
                                .Bold()
                                .FontColor(Colors.White);

                            column.Item().Text($"Дата формирования: {DateTime.Now:dd MMMM yyyy, HH:mm}")
                                .FontSize(12)
                                .Italic()
                                .FontColor(Colors.White);
                        });

                    // Контент
                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            // Статистика
                            column.Item().Text("📊 Общая статистика")
                                .FontSize(18)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);

                            column.Item().PaddingTop(10).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1);
                                });

                                // Строки статистики
                                AddStatRow(table, "Всего помещений", stats.TotalSpaces.ToString(), Colors.Blue.Lighten3);
                                AddStatRow(table, "Занято сейчас", stats.CurrentlyOccupiedSpaces.ToString(), Colors.Blue.Lighten3);
                                AddStatRow(table, "Всего клиентов", stats.TotalClients.ToString(), Colors.Purple.Lighten3);
                                AddStatRow(table, "Активных бронирований", stats.ActiveBookingsNow.ToString(), Colors.Cyan.Lighten3);
                                AddStatRow(table, "Бронирований сегодня", stats.BookingsToday.ToString(), Colors.Cyan.Lighten3);
                                AddStatRow(table, "Выручка за месяц", $"{stats.RevenueThisMonth:N0} ₽", Colors.Green.Lighten3);
                                AddStatRow(table, "Оплачено за месяц", $"{stats.PaidRevenueThisMonth:N0} ₽", Colors.Green.Lighten3);
                            });

                            // Последние бронирования
                            column.Item().PaddingTop(30).Text("📋 Последние бронирования")
                                .FontSize(18)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);

                            column.Item().PaddingTop(10).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(1.5f); // Код
                                    columns.RelativeColumn(2);    // Клиент
                                    columns.RelativeColumn(2);    // Помещение
                                    columns.RelativeColumn(1.5f); // Дата
                                    columns.RelativeColumn(1);    // Сумма
                                    columns.RelativeColumn(1.2f); // Статус
                                });

                                // Заголовки
                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Код").Bold();
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Клиент").Bold();
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Помещение").Bold();
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Начало").Bold();
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Сумма").Bold();
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Статус").Bold();
                                });

                                // Данные
                                foreach (var booking in bookings)
                                {
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                                        .Text(booking.BookingCode).FontFamily("Consolas").FontSize(9);

                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                                        .Text(booking.ClientName);

                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                                        .Text(booking.SpaceName);

                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                                        .Text(booking.StartDateTime.ToString("dd.MM.yyyy HH:mm")).FontSize(9);

                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                                        .Text($"{booking.TotalPrice:N0} ₽").Bold().FontColor(Colors.Green.Darken1);

                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                                        .Background(GetStatusColor(booking.StatusName))
                                        .Text(booking.StatusName).FontSize(9).Bold().FontColor(Colors.White);
                                }
                            });
                        });

                    // Футер
                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Страница ");
                            x.CurrentPageNumber();
                            x.Span(" из ");
                            x.TotalPages();
                        });
                });
            }).GeneratePdf(filePath);

            // Открыть файл
            Process.Start(filePath);
        }

        private static void AddStatRow(TableDescriptor table, string label, string value, string color)
        {
            table.Cell().Background(Colors.Grey.Lighten4).Padding(8).Text(label).Bold();
            table.Cell().Background(color).Padding(8).Text(value).Bold().FontSize(13).AlignCenter();
        }

        private static string GetStatusColor(string statusName)
        {
            return statusName switch
            {
                "Подтверждено" => Colors.Green.Medium,
                "Ожидание" => Colors.Orange.Medium,
                "Ожидает оплаты" => Colors.Orange.Medium,
                "Отменено" => Colors.Red.Medium,
                "Завершено" => Colors.Indigo.Medium,
                "Оплачено" => Colors.Teal.Medium,
                _ => Colors.Grey.Medium
            };
        }
    }
}