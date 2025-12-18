using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Day1
{
    internal class Duration
    {
        int hours;
        int minutes;
        int seconds;
        

        public Duration(int hours, int minutes, int seconds)
        {
            this.hours = hours;
            this.minutes = minutes;
            this.seconds = seconds;
        }
        public Duration(int total_seconds)
        {
            hours = total_seconds / 3600;
            total_seconds %= 3600;
            minutes = total_seconds / 60;
            seconds = total_seconds % 60;
        }
        public override string ToString()
        {
            return $"Hours: {hours}h, Minutes: {minutes}m, Seconds: {seconds}s";
        }
        public override bool Equals(object? obj)
        {
            if (obj is Duration other)
            {
                return this.ToTotalSeconds() == other.ToTotalSeconds();
            }
            else
            {
                return false;
            }
        }
        public int ToTotalSeconds()
        {
            return hours * 3600 + minutes * 60 + seconds;
        }
        public override int GetHashCode()
        {
            return hours.GetHashCode() ^ minutes.GetHashCode() ^ seconds.GetHashCode();
        }
        public static Duration operator +(Duration d1, Duration d2)
        {
            int total_seconds = d1.ToTotalSeconds() + d2.ToTotalSeconds();
            return new Duration(total_seconds);
        }
        public static Duration operator +(Duration d, int seconds)
        {
            int total_seconds = d.ToTotalSeconds() + seconds;
            return new Duration(total_seconds);
        }
        public static Duration operator +(int seconds, Duration d)
        {
            int total_seconds = d.ToTotalSeconds() + seconds;
            return new Duration(total_seconds);
        }
        public static Duration operator -(Duration d1, Duration d2)
        {
            int total_seconds = d1.ToTotalSeconds() - d2.ToTotalSeconds();
            return new Duration(total_seconds);
        }
        public static Duration operator -(Duration d, int seconds)
        {
            int total_seconds = d.ToTotalSeconds() - seconds;
            return new Duration(total_seconds);
        }
        public static Duration operator -(int seconds, Duration d)
        {
            int total_seconds = seconds - d.ToTotalSeconds();
            return new Duration(total_seconds);
        }
        public static Duration operator -(Duration duration)
        {
            int total_seconds = -duration.ToTotalSeconds();
            return new Duration(total_seconds);
        }
        public static Duration operator ++(Duration d)
        {
            int total_seconds = d.ToTotalSeconds() + 60;
            return new Duration(total_seconds);
        }
        public static Duration operator --(Duration d)
        {
            int total_seconds = d.ToTotalSeconds() - 60;
            return new Duration(total_seconds);
        }
        public static bool operator ==(Duration d1, Duration d2)
        {
            return d1.Equals(d2);
        }
        public static bool operator !=(Duration d1, Duration d2)
        {
            return !d1.Equals(d2);
        }
        public static bool operator >(Duration d1, Duration d2)
        {
            return d1.ToTotalSeconds() > d2.ToTotalSeconds();
        }
        public static bool operator <(Duration d1, Duration d2)
        {
            return d1.ToTotalSeconds() < d2.ToTotalSeconds();
        }
        public static bool operator >=(Duration d1, Duration d2)
        {
            return d1.ToTotalSeconds() >= d2.ToTotalSeconds();
        }
        public static bool operator <=(Duration d1, Duration d2)
        {
            return d1.ToTotalSeconds() <= d2.ToTotalSeconds();
        }
        public static bool operator true(Duration d)
        {
            return d.ToTotalSeconds() != 0;
        }
        public static bool operator false(Duration d)
        {
            return d.ToTotalSeconds() == 0;
        }

        public static explicit operator DateTime(Duration d)
        {
            DateTime now = DateTime.Now;
            return new DateTime(now.Year, now.Month, now.Day, d.hours, d.minutes, d.seconds);
        }

    }
}
