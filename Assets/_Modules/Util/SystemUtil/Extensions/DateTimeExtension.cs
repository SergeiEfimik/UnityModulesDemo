using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Modules.Util.SystemUtil.Extensions
{
    public static class DateTimeExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime ToDateTimeFromSeconds(this long seconds) =>
            DateTime.UnixEpoch.AddSeconds(seconds);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime ToDateTimeFromMilliseconds(this long unixTimeStamp) =>
            DateTime.UnixEpoch.AddMilliseconds(unixTimeStamp);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long ToTimeStampTotalMilliseconds(this DateTime dateTime) =>
            (long)(dateTime.ToUniversalTime() - DateTime.UnixEpoch).TotalMilliseconds;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long ToTimeStampTotalSeconds(this DateTime dateTime) =>
            (long)(dateTime.ToUniversalTime() - DateTime.UnixEpoch).TotalSeconds;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime GetStartOfWeek(this DateTime dateTime)
        {
            int deltaDays = (7 + (dateTime.DayOfWeek - CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek)) % 7;
            return dateTime.AddDays(-deltaDays).Date;
        }
    }
}