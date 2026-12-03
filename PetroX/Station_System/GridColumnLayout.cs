using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using dataAcess.Presentation;

namespace Station_System
{
    internal sealed class GridColumnChoice
    {
        internal double Width;
        internal bool Hidden;
    }

    internal static class GridLayoutStore
    {
        internal static string DirectoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PetroX", "GridLayouts");
        private static string FileName(string grid)
        {
            using (var sha = SHA256.Create())
            {
                var key = (dataAcess.clsSettings.userID ?? "") + "\n" + grid;
                var hash = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(key))).Replace("-", "");
                return Path.Combine(DirectoryPath, hash + ".xml");
            }
        }

        internal static Dictionary<string,GridColumnChoice> Load(string grid)
        {
            var result = new Dictionary<string,GridColumnChoice>(StringComparer.Ordinal);
            var path = FileName(grid);
            try
            {
                if (!File.Exists(path)) return result;
                foreach (var c in XElement.Load(path).Elements("column"))
                {
                    string key = (string)c.Attribute("key");
                    if (!string.IsNullOrEmpty(key) && double.TryParse((string)c.Attribute("width"), NumberStyles.Float,
                        CultureInfo.InvariantCulture, out var width) && width > 0 && width <= 65536)
                        result[key] = new GridColumnChoice { Width = width, Hidden = (string)c.Attribute("hidden") == "1" };
                }
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is XmlException) { }
            return result;
        }

        internal static void Save(string grid, IDictionary<string,GridColumnChoice> choices)
        {
            Directory.CreateDirectory(DirectoryPath);
            string path = FileName(grid), temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                new XElement("columns", choices.Select(pair => new XElement("column", new XAttribute("key",pair.Key),
                    new XAttribute("width",pair.Value.Width),new XAttribute("hidden",pair.Value.Hidden ? "1":"0")))).Save(temp);
                if (File.Exists(path)) File.Replace(temp,path,null);
                else
                {
                    try { File.Move(temp,path); }
                    catch (IOException) when (File.Exists(path)) { File.Replace(temp,path,null); }
                }
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
    }

    // Both grid implementations keep live edits separate from the layout explicitly saved by the user.
    internal abstract class GridColumnLayout<T> where T : class
    {
        private readonly string identity;
        private readonly Dictionary<T,Action> defaults = new Dictionary<T,Action>();
        private readonly HashSet<T> resizedColumns = new HashSet<T>();
        private readonly HashSet<T> userHidden = new HashSet<T>();
        private Dictionary<string,GridColumnChoice> choices;
        protected bool Changing { get; private set; }
        protected bool Dragging;
        private Dictionary<T,double> dragWidths;

        protected GridColumnLayout(string identity) { this.identity = identity; }
        protected abstract IEnumerable<T> Columns { get; }
        protected abstract string Key(T col);
        protected abstract bool Visible(T col);
        protected abstract void Show(T col, bool visible);
        protected virtual bool MayShow(T col) => true;
        protected abstract double Width(T col);
        protected abstract void SetWidth(T col, double width);
        protected abstract Action CaptureDefault(T col);
        protected virtual void AfterRestore() { }

        protected void Forget(T column) { defaults.Remove(column); userHidden.Remove(column); resizedColumns.Remove(column); }
        protected void CaptureDefaults(bool refreshUnchanged = false)
        {
            foreach (var col in Columns.Where(Visible))
                if (!defaults.ContainsKey(col) || refreshUnchanged && !resizedColumns.Contains(col) && !choices.ContainsKey(Key(col))) defaults[col] = CaptureDefault(col);
        }
        internal void Synchronize()
        {
            if (Changing || Dragging) return;
            if (choices == null) choices = GridLayoutStore.Load(identity);
            Changing = true;
            try
            {
                CaptureDefaults(true);
                // Only columns exposed by the form may receive preferences. Never unhide a column here.
                foreach (var col in Columns.Where(Visible).ToArray())
                    if (choices.TryGetValue(Key(col), out var choice))
                    {
                        SetWidth(col,choice.Width);
                        if (choice.Hidden) { userHidden.Add(col); Show(col,false); }
                    }
            }
            finally { Changing = false; }
        }
        internal void Hide(T column)
        {
            if (column == null || !Visible(column)) return;
            CaptureDefaults();
            if (choices == null) choices = GridLayoutStore.Load(identity);
            choices[Key(column)] = new GridColumnChoice { Width = Width(column), Hidden = true };
            userHidden.Add(column);
            Show(column,false);
        }
        protected void BeginResize()
        {
            CaptureDefaults();
            dragWidths = Columns.Where(Visible).ToDictionary(c=>c,Width);
            resizedColumns.UnionWith(dragWidths.Keys);
            Dragging = true;
        }
        protected void EndResize()
        {
            if (!Dragging) return;
            Dragging = false;
            if (choices == null) choices = GridLayoutStore.Load(identity);
            foreach (var col in Columns.Where(Visible))
            {
                if (!dragWidths.TryGetValue(col,out var before) || Math.Abs(before-Width(col))<0.01) continue;
                choices[Key(col)] = new GridColumnChoice { Width=Width(col) };
            }
            dragWidths = null;
        }
        private void RememberWidths()
        {
            if (choices == null) choices = GridLayoutStore.Load(identity);
            foreach (var col in Columns.Where(Visible))
                choices[Key(col)] = new GridColumnChoice { Width = Width(col) };
        }
        internal void Save()
        {
            RememberWidths();
            GridLayoutStore.Save(identity,choices);
        }
        internal void Restore()
        {
            Changing = true;
            try
            {
                choices = new Dictionary<string,GridColumnChoice>();
                foreach (var col in Columns.Where(c => userHidden.Contains(c) && MayShow(c)).ToArray()) Show(col,true);
                userHidden.Clear();
                foreach (var col in Columns.Where(Visible).ToArray())
                    if (defaults.TryGetValue(col,out var reset)) reset();
                defaults.Clear();
                resizedColumns.Clear();
                AfterRestore();
            }
            finally { Changing = false; }
        }
    }

    internal static class GridNumbers
    {
        internal static bool Empty(object value) => value == null || value == DBNull.Value || value is string s && string.IsNullOrWhiteSpace(s);
        internal static bool NumericType(Type type) => type != null && Type.GetTypeCode(type) >= TypeCode.SByte && Type.GetTypeCode(type) <= TypeCode.Decimal;
        internal static bool TryTotal(IEnumerable<object> values, Type type, out decimal total)
        {
            total = 0;
            bool numeric = NumericType(type);
            if (!numeric && type != null && type != typeof(string) && type != typeof(object)) return false;
            try
            {
                foreach (object value in values)
                {
                    if (Empty(value)) continue;
                    decimal n;
                    if (value is string s)
                    {
                        s = NumberBox.Normalize(s.Trim());
                        // SQL projects decimal columns with a dot, irrespective of the Windows display culture.
                        const NumberStyles plain = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;
                        if (!decimal.TryParse(s,plain,CultureInfo.InvariantCulture,out n)
                            && !decimal.TryParse(s,plain,CultureInfo.CurrentCulture,out n)
                            && !decimal.TryParse(s,NumberStyles.Number | NumberStyles.AllowExponent,CultureInfo.CurrentCulture,out n)
                            && !decimal.TryParse(s,NumberStyles.Number | NumberStyles.AllowExponent,CultureInfo.InvariantCulture,out n)) return false;
                    }
                    else if (NumericType(value.GetType())) n=Convert.ToDecimal(value,CultureInfo.InvariantCulture);
                    else return false;
                    total += n;
                    numeric = true;
                }
            }
            catch (OverflowException) { return false; }
            return numeric;
        }
    }
}
