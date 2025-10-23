using System;

namespace CoworkingIS.ViewModels
{
    public class BookingDto
    {
        public int BookingID { get; set; }
        public string BookingCode { get; set; }
        public string ClientName { get; set; }
        public string SpaceName { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public decimal? TotalPrice { get; set; }
        public string StatusName { get; set; }
        public DateTime CreatedDate { get; set; }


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
        public string StatusColor
        {
            get => StatusName switch
            {
                "Подтверждено" => "#22C55E",
                "Ожидание" => "#F59E0B",
                "Ожидает оплаты" => "#F59E0B",
                "Отменено" => "#EF4444",
                "Завершено" => "#6366F1",
                "Оплачено" => "#10B981",
                _ => "#94A3B8"
            };
        }
    }
}