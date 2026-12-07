using System;
using System.Collections.Generic;
using System.Linq;

namespace Station_System
{
    internal static class GridTextPresentation
    {
        internal static readonly string[] Alignments = { "Right", "Center", "Left" };
        internal static readonly string[] Labels = { "يمين", "وسط", "يسار" };
        internal static bool Automatic(Type type,string key,string caption,bool readOnly)
        {
            if(!readOnly)return false;
            type=Nullable.GetUnderlyingType(type ?? typeof(object)) ?? type;
            string name=(key ?? "")+" "+(caption ?? "");
            bool time=System.Text.RegularExpressions.Regex.IsMatch(name,"time|created|modified|وقت|ساعة|ساعه|توقيت|تاريخ.?الإدخال|تاريخ.?الادخال",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if(time)return false;
            return GridNumbers.NumericType(type) || dataAcess.DisplayNumbers.IsQuantity(name) || type==typeof(DateTime) ||
                System.Text.RegularExpressions.Regex.IsMatch(name,"currency|العملة|العمله|تاريخ|date",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }
        internal static bool TextColumn(Type type, IEnumerable<object> values)
        {
            type = Nullable.GetUnderlyingType(type ?? typeof(object)) ?? type;
            if (type != null && type != typeof(string) && type != typeof(object)) return false;
            var populated = values.Where(value => !GridNumbers.Empty(value)).Take(100).ToArray();
            return populated.Length == 0 || !GridNumbers.TryTotal(populated,type,out _);
        }
    }
}
