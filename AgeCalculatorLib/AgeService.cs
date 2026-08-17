using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgeCalculatorLib
{
    public class AgeResult
    {
        public DateTime DateOfBirth { get; set; }
        public int AgeInYears { get; set; }
        public int DaysUntilNextBirthday { get; set; }
    }

    public class AgeService
    {
        public AgeResult Calculate(DateTime dob, DateTime today)
        {
            int age = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-age))
            {
                age--;
            }

            DateTime nextBirthday = GetSafeDate(today.Year, dob.Month, dob.Day);
            if (nextBirthday < today)
            {
                nextBirthday = GetSafeDate(today.Year + 1, dob.Month, dob.Day);
            }

            int daysUntilNextBirthday = (nextBirthday - today).Days;

            return new AgeResult
            {
                DateOfBirth = dob,
                AgeInYears = age,
                DaysUntilNextBirthday = daysUntilNextBirthday
            };
        }

        private DateTime GetSafeDate(int year, int month, int day)
        {
            try
            {
                return new DateTime(year, month, day);
            }
            catch (ArgumentOutOfRangeException)
            {
                return new DateTime(year, 2, 28);
            }
        }
    }
}
