using Framework.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Repository
{
    public class DateUtilityRepository : IDateUtilityRepository
    {
        public DateTime ConvertPersianToGregorian(string persianDate)
        {
            var persianCalendar = new PersianCalendar();
            var parts = persianDate.Split('/');

            if (parts.Length != 3)
            {
                throw new FormatException("فرمت تاریخ وارد شده صحیح نیست.");
            }

            int year = int.Parse(parts[0]);
            int month = int.Parse(parts[1]);
            int day = int.Parse(parts[2]);

            return persianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);
        }

        public string ConvertGregorianToPersian(DateTime gregorianDate)
        {
            if (gregorianDate == null)
                return string.Empty;

            var persianCalendar = new System.Globalization.PersianCalendar();
            var date = gregorianDate;
            return $"{persianCalendar.GetYear(date)}/{persianCalendar.GetMonth(date):00}/{persianCalendar.GetDayOfMonth(date):00}";
        }

        public string ConvertGregorianToPersianYearOnly(DateTime gregorianDate)
        {
            if (gregorianDate == null)
                return string.Empty;

            var persianCalendar = new System.Globalization.PersianCalendar();
            var date = gregorianDate;
            return $"{persianCalendar.GetYear(date)}"; // فقط سال
        }

        public string ConvertGregorianToPersianWithTime(DateTime gregorianDate, bool includeTime = false)
        {
            if (gregorianDate == null)
                return string.Empty;

            var persianCalendar = new System.Globalization.PersianCalendar();
            var date = gregorianDate;

            string persianDate = $"{persianCalendar.GetYear(date)}/{persianCalendar.GetMonth(date):00}/{persianCalendar.GetDayOfMonth(date):00}";

            if (includeTime)
            {
                persianDate += $" {date.Hour:00}:{date.Minute:00}";
            }

            return persianDate;
        }

    }
}
