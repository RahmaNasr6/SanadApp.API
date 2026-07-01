using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.Core.Helpers
{
   
        public static class TimeAgoHelper
        {
            public static string ToArabicTimeAgo(DateTime utcDateTime)
            {
                var now = DateTime.UtcNow;
                var diff = now - utcDateTime;

                if (diff.TotalSeconds < 0)
                    diff = TimeSpan.Zero;

                if (diff.TotalSeconds < 10) return "منذ لحظات";
                if (diff.TotalSeconds < 60) return $"منذ {(int)diff.TotalSeconds} ثانية";
                if (diff.TotalMinutes < 2) return "منذ دقيقة";
                if (diff.TotalMinutes < 11) return $"منذ {(int)diff.TotalMinutes} دقائق";
                if (diff.TotalMinutes < 60) return $"منذ {(int)diff.TotalMinutes} دقيقة";
                if (diff.TotalHours < 2) return "منذ ساعة";
                if (diff.TotalHours < 11) return $"منذ {(int)diff.TotalHours} ساعات";
                if (diff.TotalHours < 24) return $"منذ {(int)diff.TotalHours} ساعة";
                if (diff.TotalDays < 2) return "منذ يوم";
                if (diff.TotalDays < 11) return $"منذ {(int)diff.TotalDays} أيام";
                if (diff.TotalDays < 30) return $"منذ {(int)diff.TotalDays} يوم";

                var months = (int)(diff.TotalDays / 30);
                if (months < 2) return "منذ شهر";
                if (months < 11) return $"منذ {months} شهور";
                if (months < 24) return $"منذ {months} شهر";

                var years = (int)(diff.TotalDays / 365);
                if (years < 2) return "منذ سنة";
                if (years < 11) return $"منذ {years} سنوات";
                return $"منذ {years} سنة";
            }
        }
    
}
