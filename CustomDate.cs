using System;
using System.Collections.Generic;
using System.Text;

namespace LAB06
{
    public class CustomDate
    {
        private int year;
        private int month;
        private int day;

        public int Year
        {
            get { return year; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Год должен быть больше 0.");

                if (month != 0 && day > DaysInMonth(value, month))
                    throw new ArgumentException("Некорректный день для указанного года.");

                year = value;
            }
        }

        public int Month
        {
            get { return month; }
            set
            {
                if (value < 1 || value > 12)
                    throw new ArgumentException("Месяц должен быть от 1 до 12.");

                if (day != 0 && day > DaysInMonth(year, value))
                    throw new ArgumentException("Некорректный день для указанного месяца.");

                month = value;
            }
        }

        public int Day
        {
            get { return day; }
            set
            {
                if (value < 1 || value > DaysInMonth(year, month))
                    throw new ArgumentException("Некорректный день.");

                day = value;
            }
        }

        public CustomDate(int year, int month, int day)
        {
            if (year <= 0)
                throw new ArgumentException("Год должен быть больше 0.");

            if (month < 1 || month > 12)
                throw new ArgumentException("Месяц должен быть от 1 до 12.");

            if (day < 1 || day > DaysInMonth(year, month))
                throw new ArgumentException("Некорректный день.");

            this.year = year;
            this.month = month;
            this.day = day;
        }

        public CustomDate(int year)
            :this(year, 1, 1)
        {
        }

        private static bool IsLeapYear(int year)
        {
            return year % 400 == 0 ||
                   (year % 4 == 0 && year % 100 != 0);
        }

        private static int DaysInMonth(int year, int month)
        {
            switch (month)
            {
                case 2:
                    return IsLeapYear(year) ? 29 : 28;

                case 4:
                case 6:
                case 9:
                case 11:
                    return 30;

                default:
                    return 31;
            }
        }

        private static long DaysBeforeYear(int year)
        {
            long y = year - 1;

            return 365 * y + y / 4 - y / 100 + y / 400;
        }

        private long ToDayNumber()
        {
            long result = DaysBeforeYear(year);

            for (int i = 1; i < month; i++)
            {
                result = result + DaysInMonth(year, i);
            }

            return result + day - 1;
        }

        private static CustomDate FromDayNumber(long number)
        {
            if (number < 0)
                throw new ArgumentException("Дата не может быть раньше 01.01.0001.");

            long left = 1;
            long right = int.MaxValue;

            while (left < right)
            {
                long middle = left + (right - left + 1) / 2;

                if (DaysBeforeYear((int)middle) <= number)
                    left = middle;
                else
                    right = middle - 1;
            }

            int year = (int)left;
            long remaining = number - DaysBeforeYear(year);

            int month = 1;

            while (remaining >= DaysInMonth(year, month))
            {
                remaining = remaining - DaysInMonth(year, month);
                month++;
            }

            int day = (int)remaining + 1;

            return new CustomDate(year, month, day);
        }

        public static CustomDate operator + (CustomDate date, int days)
        {
            return FromDayNumber(date.ToDayNumber() + days);
        }

        public static CustomDate operator - (CustomDate date, int days)
        {
            return FromDayNumber(date.ToDayNumber() - days);
        }

        public static int operator - (CustomDate date1, CustomDate date2)
        {
            return checked((int)(date1.ToDayNumber() - date2.ToDayNumber()));
        }

        public override string ToString()
        {
            return $"{Year:D4} / {Month:D2} / {Day:D2}";
        }
    }
}
