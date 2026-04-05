using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
    public static class DateTimeExtensions
    {
        public static bool IsNew(this DateTime date)
        {
            return (DateTime.Now - date).TotalDays <= 7;
        }
    }
}
