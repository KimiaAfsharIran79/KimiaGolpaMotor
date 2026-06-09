using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Services
{
    public interface IDateUtilityRepository
    {
        DateTime ConvertPersianToGregorian(string persianDate);
        string ConvertGregorianToPersian(DateTime gregorianDate);
        string ConvertGregorianToPersianYearOnly(DateTime gregorianDate);
        string ConvertGregorianToPersianWithTime(DateTime gregorianDate, bool includeTime = false);
    }
}
