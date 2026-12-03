using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace Station_System
{
    // Suspend containers from outside in and settle them from inside out.
    // Native editors retain their events, handles and enabled/visible states.
    internal sealed class PetroXLayoutBatch : IDisposable
    {
        private static readonly PropertyInfo doubleBuffered = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance);
        private readonly List<Control> containers;
        internal PetroXLayoutBatch(Control root)
        {
            containers = Descendants(root).Where(control => control is Form || control is Panel || control is UserControl).ToList();
            foreach (Control container in containers)
            {
                if (container is TableLayoutPanel) doubleBuffered?.SetValue(container, true, null);
                container.SuspendLayout();
            }
        }
        private static IEnumerable<Control> Descendants(Control root)
        {
            if (root == null || root.IsDisposed) yield break;
            yield return root;
            foreach (Control child in root.Controls.Cast<Control>().ToArray())
                foreach (Control nested in Descendants(child)) yield return nested;
        }
        public void Dispose()
        {
            for (int index = containers.Count - 1; index >= 0; index--)
                if (!containers[index].IsDisposed) containers[index].ResumeLayout(true);
        }
    }
}
