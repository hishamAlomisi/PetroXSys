using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

namespace Station_System
{
    internal static class DialogSizeStore
    {
        internal static string DirectoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PetroX", "DialogSizes");

        private static string FileName(Form form)
        {
            using (var hash = SHA256.Create())
            {
                string identity = (dataAcess.clsSettings.userID ?? "") + "\n" + form.GetType().FullName;
                return Path.Combine(DirectoryPath, BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(identity))).Replace("-", "") + ".xml");
            }
        }

        internal static void Save(Form form)
        {
            string temporary = null;
            try
            {
                Directory.CreateDirectory(DirectoryPath);
                string path = FileName(form);
                temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                Size size = form.WindowState == FormWindowState.Normal ? form.Size : form.RestoreBounds.Size;
                double scale = Math.Max(1, form.DeviceDpi) / 96d;
                new XElement("size", new XAttribute("width", size.Width / scale), new XAttribute("height", size.Height / scale)).Save(temporary);
                if (File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                System.Diagnostics.Trace.WriteLine(error);
            }
            finally
            {
                if (temporary != null && File.Exists(temporary))
                {
                    try { File.Delete(temporary); }
                    catch (Exception error) when (error is IOException || error is UnauthorizedAccessException) { System.Diagnostics.Trace.WriteLine(error); }
                }
            }
        }

        internal static bool Restore(Form form)
        {
            try
            {
                string path = FileName(form);
                if (!File.Exists(path)) return false;
                var value = XElement.Load(path);
                if (!double.TryParse((string)value.Attribute("width"), NumberStyles.Float, CultureInfo.InvariantCulture, out var width) ||
                    !double.TryParse((string)value.Attribute("height"), NumberStyles.Float, CultureInfo.InvariantCulture, out var height) ||
                    width < 100 || height < 100 || width > 32768 || height > 32768 || double.IsNaN(width) || double.IsNaN(height)) return false;
                double scale = Math.Max(1, form.DeviceDpi) / 96d;
                var area = Screen.FromControl(form.Owner ?? form).WorkingArea;
                form.Size = new Size(Math.Min((int)Math.Round(width * scale), area.Width), Math.Min((int)Math.Round(height * scale), area.Height));
                form.Location = new Point(area.Left + (area.Width - form.Width) / 2, area.Top + (area.Height - form.Height) / 2);
                return true;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is XmlException)
            {
                return false;
            }
        }
    }
}
