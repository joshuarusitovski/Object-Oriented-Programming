using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyDate
{
    internal class MyDate
    {
        private int _year;
        private int _month;
        private int _day;

        public static readonly string[] MONTHS = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
        public static readonly string[] DAYS = { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
        public static readonly int[] DAYS_IN_MONTHS = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        public MyDate(int day, int month, int year)
        {
            SetDate(day, month, year);
        }

        public void SetYear(int year)
        {
            if (year >= 1 && year <= 9999)
            {
                _year = year;
            }
            else
            {
                throw new ArgumentOutOfRangeException("Invalid year!");
            }
        }

        public void SetMonth(int month)
        {
            if (month >= 1 && month <= 12)
            {
                _month = month;
            }
            else
            {
                throw new ArgumentOutOfRangeException("Invalid month!");
            }
        }

        public void SetDay(int day)
        {
            int dayMax = DAYS_IN_MONTHS[_month - 1];
            if (_month == 2 && IsLeapYear(_year))
            {
                dayMax = 29;
            }

            if (day >= 1 && day <= dayMax)
            {
                _day = day;
            }
            else
            {
                throw new ArgumentOutOfRangeException("Invalid day!");
            }
        }

        public void SetDate(int day, int month, int year)
        {
            if (IsValidDate(year, month, day))
            {
                SetYear(year);
                SetMonth(month);
                SetDay(day);
            }
            else
            {
                throw new ArgumentOutOfRangeException("Invalid year, month, or day!");
            }
        }

        public int GetYear()
        {
            return _year;
        }

        public int GetMonth()
        {
            return _month;
        }

        public int GetDay()
        {
            return _day;
        }

        public MyDate NextDay()
        {
            int nextDay = _day + 1;
            int nextMonth = _month;
            int nextYear = _year;

            if (nextDay > DAYS_IN_MONTHS[_month - 1])
            {
                nextDay = 1;
                nextMonth++;
                if (nextMonth > 12)
                {
                    nextMonth = 1;
                    nextYear++;
                }
            }

            return new MyDate(nextDay, nextMonth, nextYear);
        }

        public MyDate NextMonth()
        {
            int nextMonth = _month + 1;
            int nextYear = _year;

            if (nextMonth > 12)
            {
                nextMonth = 1;
                nextYear++;
            }

            return new MyDate(_day, nextMonth, nextYear);
        }

        public MyDate NextYear()
        {
            int nextYear = _year + 1;
            if (nextYear > 9999)
            {
                throw new InvalidOperationException("Year out of range!");
            }
            return new MyDate(_day, _month, nextYear);
        }

        public MyDate PreviousDay()
        {
            int prevDay = _day - 1;
            int prevMonth = _month;
            int prevYear = _year;

            if (prevDay == 0)
            {
                prevMonth--;
                if (prevMonth == 0)
                {
                    prevMonth = 12;
                    prevYear--;
                }
                prevDay = DAYS_IN_MONTHS[prevMonth - 1];
            }

            return new MyDate(prevDay, prevMonth, prevYear);
        }

        public MyDate PreviousMonth()
        {
            int prevMonth = _month - 1;
            int prevYear = _year;

            if (prevMonth == 0)
            {
                prevMonth = 12;
                prevYear--;
            }

            return new MyDate(_day, prevMonth, prevYear);
        }

        public MyDate PreviousYear()
        {
            int prevYear = _year - 1;
            if (prevYear < 1)
            {
                throw new InvalidOperationException("Year out of range!");
            }
            return new MyDate(_day, _month, prevYear);
        }

        public static bool IsLeapYear(int year)
        {
            return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
        }

        public static bool IsValidDate(int year, int month, int day)
        {
            if (year >= 1 && year <= 9999 && month >= 1 && month <= 12)
            {
                int dayMax = DAYS_IN_MONTHS[month - 1];
                if (month == 2 && IsLeapYear(year))
                {
                    dayMax = 29;
                }
                if (day >= 1 && day <= dayMax)
                {
                    return true;
                }
            }
            return false;
        }

        public static int GetDayOfWeek(int day, int month, int year)
        {
            if (IsValidDate(year, month, day))
            {
                int h;
                if (month < 3)
                {
                    month += 12;
                    year--;
                }
                int k = year % 100;
                int j = year / 100;
                h = (day + ((13 * (month + 1)) / 5) + k + (k / 4) + (j / 4) - (2 * j)) % 7;
                return h;
            }
            throw new ArgumentException("Invalid date!");
        }

        public override string ToString()
        {
            int dayOfWeekIndex = GetDayOfWeek(_day, _month, _year);
            string dayOfWeek = DAYS[dayOfWeekIndex];
            string monthName = MONTHS[_month - 1];
            return $"{dayOfWeek} {_day} {monthName} {_year}";
        }
    }

}

