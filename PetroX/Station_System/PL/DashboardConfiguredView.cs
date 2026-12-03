using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Station_System.PL
{
    public sealed partial class DashboardView
    {
        private readonly Dictionary<int, DashboardItemViewport> configuredPanels = new Dictionary<int, DashboardItemViewport>();
        private static readonly string[] NativeSectionKeys = { "section:sales", "section:tanks", "section:pumps", "section:payments", "section:shifts", "section:debts" };
        private static readonly string[] NativeSectionKinds = { "Line", "Tanks", "Table", "Donut", "Table", "Bars" };
        private bool IsConfigured { get { return snapshot != null && snapshot.ConfiguredItems != null; } }
        public int VisibleConfiguredItemCount { get { return IsConfigured ? snapshot.ConfiguredItems.Count : 14; } }
        public string[] VisibleConfiguredItemTitles { get { return IsConfigured ? snapshot.ConfiguredItems.Select(i => i.Definition.Title).ToArray() : new string[0]; } }
        private List<DashboardConfiguredValue> ConfiguredCards { get { return snapshot.ConfiguredItems.Where(i => i.Definition.DisplayKind == "Card").ToList(); } }
        private List<DashboardConfiguredValue> ConfiguredPanels { get { return snapshot.ConfiguredItems.Where(i => i.Definition.DisplayKind != "Card").ToList(); } }
        private float ConfiguredMinimumHeight
        {
            get
            {
                if (!IsConfigured || snapshot.ConfiguredItems.Count == 0) return 120f;
                int cards = ConfiguredCards.Count, panels = ConfiguredPanels.Count;
                float top = 12f + (float)Math.Ceiling(cards / 4d) * 140f;
                if (panels == 0) return top + 10f;
                int panelRows = (int)Math.Ceiling(panels / 3d);
                return top + (cards > 0 ? 6f : 0f) + panelRows * 208f + (panelRows - 1) * 16f + 20f;
            }
        }

        private int NativePanelIndex(DashboardConfiguredValue item)
        {
            int index = Array.IndexOf(NativeSectionKeys, item.Definition.BuiltinKey);
            if (index < 0 || item.Definition.IsDebit || item.Definition.DisplayKind != NativeSectionKinds[index]
                || !string.IsNullOrWhiteSpace(item.Definition.Description)) return -1;
            if (item.Definition.SourceKind == "Builtin" || index == 1 && item.Definition.SourceKind == "Tanks") return index;
            return -1;
        }

        private RectangleF ConfiguredPanelRectangle(int position, float width)
        {
            int cardRows = (int)Math.Ceiling(ConfiguredCards.Count / 4d);
            int panelRows = Math.Max(1, (int)Math.Ceiling(ConfiguredPanels.Count / 3d));
            float top = 12f + cardRows * 140f + (cardRows > 0 ? 6f : 0f);
            float panelWidth = (width - 68f) / 3f;
            float panelHeight = Math.Max(208f, (viewportSize.Height / scale - top - 20f - (panelRows - 1) * 16f) / panelRows);
            return new RectangleF(width - 20f - panelWidth - (position % 3) * (panelWidth + 14f),
                top + position / 3 * (panelHeight + 16f), panelWidth, panelHeight);
        }

        private RectangleF[] ConfiguredNativePanelRectangles()
        {
            var result = new RectangleF[6];
            float width = Math.Max(1280f, viewportSize.Width / scale);
            var panels = ConfiguredPanels;
            for (int i = 0; i < panels.Count; i++)
            {
                int native = NativePanelIndex(panels[i]);
                // Duplicate definitions cannot share the single native chart instance.
                if (native >= 0 && result[native].IsEmpty) result[native] = ConfiguredPanelRectangle(i, width);
            }
            return result;
        }

        private bool UseNativePanel(DashboardConfiguredValue item, int position, List<DashboardConfiguredValue> panels)
        {
            int index = NativePanelIndex(item);
            return index >= 0 && !panels.Take(position).Any(p => NativePanelIndex(p) == index);
        }

        private void UpdateConfiguredControls()
        {
            var retained = new HashSet<int>();
            if (IsConfigured)
            {
                var panels = ConfiguredPanels;
                for (int i = 0; i < panels.Count; i++)
                {
                    var item = panels[i];
                    if (UseNativePanel(item, i, panels)) continue;
                    retained.Add(item.Definition.Id);
                    DashboardItemViewport viewport;
                    if (!configuredPanels.TryGetValue(item.Definition.Id, out viewport))
                    {
                        viewport = new DashboardItemViewport { Name = "configuredItem" + item.Definition.Id };
                        configuredPanels.Add(item.Definition.Id, viewport); Controls.Add(viewport);
                    }
                    viewport.DarkMode = darkMode;
                    viewport.SetData(item, snapshot.Loaded);
                }
            }
            foreach (int key in configuredPanels.Keys.Where(k => !retained.Contains(k)).ToList())
            {
                var viewport = configuredPanels[key];
                configuredPanels.Remove(key); childClips.Remove(viewport);
                Region region;
                if (childClipRegions.TryGetValue(viewport, out region)) { childClipRegions.Remove(viewport); region.Dispose(); }
                Controls.Remove(viewport); viewport.Dispose();
            }
        }

        private void ApplyConfiguredTheme()
        { foreach (var panel in configuredPanels.Values) panel.DarkMode = darkMode; }

        private void LayoutConfiguredControls()
        {
            if (!IsConfigured) return;
            var panels = ConfiguredPanels;
            float width = Math.Max(1280f, viewportSize.Width / scale);
            for (int i = 0; i < panels.Count; i++)
            {
                DashboardItemViewport viewport;
                if (!configuredPanels.TryGetValue(panels[i].Definition.Id, out viewport)) continue;
                var rect = ConfiguredPanelRectangle(i, width);
                var body = new RectangleF(rect.X + 14, rect.Y + 48, rect.Width - 28, rect.Height - 78);
                SetChildBounds(viewport, body);
                viewport.Visible = true;
            }
        }

        private void HideNativePanels()
        {
            foreach (var control in new Control[] { weeklyChart, fuelChart, debtChart, paymentChart, pumpRecords, operationRecords,
                paymentRecords, fuelScroll, salesScroll, salesPrevious, salesNext, salesPageCaption, debtScroll })
                if (control != null) control.Visible = false;
        }

        private void ApplyNativePanelVisibility(RectangleF[] panels)
        {
            if (panels[0].IsEmpty) weeklyChart.Visible = salesScroll.Visible = salesPrevious.Visible = salesNext.Visible = salesPageCaption.Visible = false;
            if (panels[1].IsEmpty) fuelChart.Visible = fuelScroll.Visible = false;
            if (panels[2].IsEmpty) pumpRecords.Visible = false;
            if (panels[3].IsEmpty) paymentChart.Visible = paymentRecords.Visible = false;
            if (panels[4].IsEmpty) operationRecords.Visible = false;
            if (panels[5].IsEmpty) debtChart.Visible = debtScroll.Visible = false;
        }

        private void PaintConfiguredItems(Graphics g, float width)
        {
            var cards = ConfiguredCards;
            float cardWidth = (width - 40f - 42f) / 4f;
            for (int i = 0; i < cards.Count; i++)
            {
                var rect = new RectangleF(width - 20f - cardWidth - (i % 4) * (cardWidth + 14f), 12f + i / 4 * 140f, cardWidth, 128f);
                if (g.IsVisible(rect)) DrawConfiguredCard(g, rect, cards[i]);
            }
            var panels = ConfiguredPanels;
            for (int i = 0; i < panels.Count; i++)
            {
                var item = panels[i];
                var rect = ConfiguredPanelRectangle(i, width);
                if (!g.IsVisible(rect)) continue;
                Card(g, rect, Border);
                DashboardItemIcons.Draw(g, item.Definition.IconKey, Rectangle.Round(new RectangleF(rect.Right - 40, rect.Y + 10, 26, 26)), Blue);
                DrawFittedText(g, item.Definition.Title, new RectangleF(rect.X + 12, rect.Y + 9, rect.Width - 58, 28), titleFont, Ink, 13f, true, StringAlignment.Near);
                var body = PanelBody(rect);
                if (UseNativePanel(item, i, panels) && (!snapshot.Loaded || item.Points.Count == 0)) Empty(g, body, !item.Value.HasValue);
                if (!UseNativePanel(item, i, panels))
                    DrawText(g, item.Note, new RectangleF(rect.X + 14, rect.Bottom - 26, rect.Width - 28, 20), smallFont, Muted);
            }
            if (cards.Count == 0 && panels.Count == 0)
                DrawText(g, snapshot.Status, new RectangleF(20, 30, width - 40, 60), titleFont, Muted, true, StringAlignment.Center);
        }

        private void DrawConfiguredCard(Graphics g, RectangleF rect, DashboardConfiguredValue item)
        {
            int index;
            Color[] accents = { Teal, Blue, Amber, Purple, Red };
            Color accent = accents[Math.Abs(item.Definition.Id % accents.Length)];
            if (DashboardRepository.TryMetricIndex(item.Definition.BuiltinKey, out index) && item.Definition.SourceKind == "Builtin")
                accent = snapshot.Metrics[index].Accent;
            Card(g, rect, accent);
            var iconRect = new RectangleF(rect.Right - 56, rect.Y + 10, 42, 42);
            FillRound(g, iconRect, 11, Blend(Surface, accent, darkMode ? .16f : .08f), Color.Empty);
            DashboardItemIcons.Draw(g, item.Definition.IconKey, Rectangle.Round(RectangleF.Inflate(iconRect, -5, -5)), accent);
            DrawFittedText(g, item.Definition.Title, new RectangleF(rect.X + 12, rect.Y + 10, rect.Width - 76, 26), titleFont, Ink, 13f, true, StringAlignment.Near);
            decimal? displayed = item.Value;
            if (item.Definition.SourceKind == "Builtin" && DashboardRepository.TryMetricIndex(item.Definition.BuiltinKey, out index)) displayed = numbers.GetValue(index);
            DrawFittedText(g, displayed.HasValue ? Number(displayed.Value) : "—", new RectangleF(rect.X + 16, rect.Y + 38, rect.Width - 80, 38), valueFont, Ink, 14f, false, StringAlignment.Far);
            DrawText(g, item.Unit, new RectangleF(rect.X + 14, rect.Y + 77, rect.Width - 28, 20), smallFont, Muted);
            DrawText(g, item.Note, new RectangleF(rect.X + 14, rect.Bottom - 27, rect.Width - 28, 22), smallFont, accent);
        }

        internal static string ConfiguredIcon(string key)
        {
            switch (key)
            {
                case "sales": return "cart";
                case "customers": return "users";
                case "suppliers": return "truck";
                case "wallet": return "card";
                case "bank": return "database";
                case "stock": return "tank";
                case "cost": return "chart";
                case "expense": return "tools";
                case "income": return "chart";
                case "returns": return "cart";
                default: return key == "fuel" ? "fuel" : "chart";
            }
        }
    }
}
