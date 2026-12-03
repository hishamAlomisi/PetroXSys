using System;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using Forms = System.Windows.Forms;

internal static partial class DateSelectionRegression
{
    private const int KeyDown = 0x100, KeyUp = 0x101, LeftDown = 0x201, LeftUp = 0x202;
    private const int GetMonthCalendar = 0x1008, GetSelection = 0x1001, HitTest = 0x100E;

    [StructLayout(LayoutKind.Sequential)]
    private struct SystemTime
    {
        internal ushort Year, Month, DayOfWeek, Day, Hour, Minute, Second, Milliseconds;
        internal DateTime Date { get { return Year == 0 || Month == 0 || Day == 0 ? DateTime.MinValue : new DateTime(Year, Month, Day); } }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect { internal int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct DayHit
    {
        internal int Size;
        internal int X, Y;
        internal uint Kind;
        internal SystemTime Date;
        internal NativeRect Cell;
        internal int Offset, Row, Column;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, ref DayHit hit);
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, ref SystemTime date);
    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr window, out NativeRect bounds);
    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr window);

    private static void NativeKey(IntPtr window, Forms.Keys key)
    {
        SendMessage(window, KeyDown, (IntPtr)key, IntPtr.Zero);
        SendMessage(window, KeyUp, (IntPtr)key, IntPtr.Zero);
        Forms.Application.DoEvents();
    }

    private static IntPtr OpenNativeCalendar(Forms.DateTimePicker picker)
    {
        picker.Focus();
        NativeKey(picker.Handle, Forms.Keys.F4);
        IntPtr calendar = SendMessage(picker.Handle, GetMonthCalendar, IntPtr.Zero, IntPtr.Zero);
        if (calendar == IntPtr.Zero || !IsWindowVisible(calendar))
            throw new InvalidOperationException("F4 did not open the native month calendar.");
        return calendar;
    }

    private static DateTime NativeSelectedDay(IntPtr calendar)
    {
        var date = new SystemTime();
        SendMessage(calendar, GetSelection, IntPtr.Zero, ref date);
        return date.Date;
    }

    private static Point FindNativeDay(IntPtr calendar, DateTime expected)
    {
        NativeRect window;
        if (!GetClientRect(calendar, out window)) throw new InvalidOperationException("Cannot inspect the native popup.");
        for (int y = window.Top + 2; y < window.Bottom; y += 4)
        for (int x = window.Left + 2; x < window.Right; x += 4)
        {
            var hit = new DayHit { Size = Marshal.SizeOf(typeof(DayHit)), X = x, Y = y };
            SendMessage(calendar, HitTest, IntPtr.Zero, ref hit);
            if ((hit.Kind & 0x00FFFFFF) != 0x00020001 || hit.Date.Date != expected) continue;
            int middleX = (hit.Cell.Left + hit.Cell.Right) / 2;
            int middleY = (hit.Cell.Top + hit.Cell.Bottom) / 2;
            return middleX > 0 && middleY > 0 ? new Point(middleX, middleY) : new Point(x, y);
        }
        throw new InvalidOperationException("Native month grid did not expose " + expected.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    private static void NativeSelection(Assembly data, Assembly product)
    {
        Forms.Application.EnableVisualStyles();
        Type[] forms = { data.GetType("dataAcess.BaseForm", true), product.GetType("Station_System.BaseForm", true) };
        foreach (Type form in forms)
        {
            NativeSelection(form, "en-US", false);
            NativeSelection(form, "ar-SA", true);
        }
    }

    private static void NativeSelection(Type formType, string culture, bool rtl)
    {
        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
        string context = formType.FullName + " " + culture;
        DateTime previous = new DateTime(2026, 12, 29), target = new DateTime(2027, 1, 1);
        using (var form = (Forms.Form)Activator.CreateInstance(formType))
        using (var picker = new Forms.DateTimePicker { Location = new Point(20, 18), Value = previous,
            RightToLeft = rtl ? Forms.RightToLeft.Yes : Forms.RightToLeft.No, RightToLeftLayout = rtl })
        using (var other = new Forms.TextBox { Location = new Point(20, 60) })
        {
            form.StartPosition = Forms.FormStartPosition.Manual;
            form.Location = new Point(-10000, -10000);
            form.ShowInTaskbar = false;
            form.Opacity = 0;
            form.ClientSize = new Size(300, 130);
            form.Controls.AddRange(new Forms.Control[] { other, picker });
            form.Show();
            other.Focus();
            Forms.Application.DoEvents();
            int changes = 0;
            picker.ValueChanged += delegate { changes++; };
            var messageFilter = (Forms.IMessageFilter)form;
            IntPtr calendar = OpenNativeCalendar(picker);
            Point targetCell = FindNativeDay(calendar, target);
            IntPtr point = (IntPtr)((targetCell.Y << 16) | (targetCell.X & 0xFFFF));
            DateTime selection = NativeSelectedDay(calendar);
            var click = Forms.Message.Create(calendar, LeftDown, new IntPtr(1), point);
            Check(!messageFilter.PreFilterMessage(ref click) && NativeSelectedDay(calendar) == selection &&
                picker.Value.Date == previous && changes == 0, context + ": popup mouse down does not inject a synthetic navigation key");
            SendMessage(calendar, LeftDown, new IntPtr(1), point);
            SendMessage(calendar, LeftUp, IntPtr.Zero, point);
            Forms.Application.DoEvents();
            Check(picker.Value.Date == target && changes == 1, context + ": year-boundary click commits precisely January 1 once");
            if (IsWindowVisible(calendar)) NativeKey(picker.Handle, Forms.Keys.Escape);

            calendar = OpenNativeCalendar(picker);
            selection = NativeSelectedDay(calendar);
            DateTime beforeCancel = picker.Value;
            int baseline = changes;
            var escape = Forms.Message.Create(picker.Handle, KeyDown, (IntPtr)Forms.Keys.Escape, IntPtr.Zero);
            Check(!messageFilter.PreFilterMessage(ref escape) && NativeSelectedDay(calendar) == selection,
                context + ": the Escape key reaches the popup without injected navigation");
            NativeKey(picker.Handle, Forms.Keys.Escape);
            Check(!IsWindowVisible(calendar) && picker.Value == beforeCancel && changes == baseline,
                context + ": Escape closes the untouched popup without changing the date");

            calendar = OpenNativeCalendar(picker);
            NativeKey(picker.Handle, Forms.Keys.Right);
            DateTime keyboardDay = NativeSelectedDay(calendar);
            Check(keyboardDay != DateTime.MinValue && Math.Abs((keyboardDay - beforeCancel.Date).Days) == 1,
                context + ": native keyboard navigation moves exactly one day");
            var enter = Forms.Message.Create(picker.Handle, KeyDown, (IntPtr)Forms.Keys.Enter, IntPtr.Zero);
            Check(!messageFilter.PreFilterMessage(ref enter) && NativeSelectedDay(calendar) == keyboardDay,
                context + ": Enter is forwarded to the popup with its exact selected day");
            NativeKey(picker.Handle, Forms.Keys.Enter);
            Check(!IsWindowVisible(calendar) && picker.Value.Date == keyboardDay,
                context + ": Enter commits the highlighted date without an extra day");
            form.Close();
        }
    }
}
