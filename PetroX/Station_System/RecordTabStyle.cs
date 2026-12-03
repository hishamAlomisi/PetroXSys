using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Rendering;
using NativeTabs = System.Windows.Forms.TabControl;

namespace Station_System
{
    internal static class RecordTabStyle
    {
        private static readonly ConditionalWeakTable<Control,object> installed = new ConditionalWeakTable<Control,object>();
        private static readonly Color normal = Color.FromArgb(234,241,250);
        private static readonly Color active = Color.FromArgb(207,227,250);
        private static readonly Color hover = Color.FromArgb(222,236,252);
        private static readonly Color ink = Color.FromArgb(24,59,95);
        private static readonly Color accent = Color.FromArgb(36,111,177);

        internal static void Apply(Control control)
        {
            if (control is NativeTabs native)
            {
                installed.GetValue(native,t =>
                {
                    native.DrawItem += DrawNativeTab;
                    native.DrawMode = TabDrawMode.OwnerDrawFixed;
                    return new object();
                });
            }
            else if (control is SuperTabControl tabs)
            {
                installed.GetValue(tabs,t =>
                {
                    tabs.TabStyle = eSuperTabStyle.OfficeMobile2014;
                    foreach (var tab in tabs.Tabs.OfType<SuperTabItem>()) StyleItem(tab);
                    tabs.TabItemOpen += (s,e) => { if (e.Tab is SuperTabItem tab) StyleItem(tab); };
                    return new object();
                });
                if (tabs is special_layout.CustomTabControl)
                {
                    Color background=Color.FromArgb(PetroXDisplay.Current.MainMenu.BackArgb);
                    tabs.TabStripColor = new SuperTabColorTable {
                        Background=new SuperTabLinearGradientColorTable(background),
                        InnerBorder=background,OuterBorder=background,
                        ControlBoxDefault=new SuperTabControlBoxStateColorTable { Image=Color.FromArgb(PetroXDisplay.Current.MainMenu.ForeArgb) }
                    };
                }
            }
        }

        private static SuperTabItemStateColorTable Face(Color fill,Color edge)
        {
            return new SuperTabItemStateColorTable { Background=new SuperTabLinearGradientColorTable(fill),
                Text=ink, OuterBorder=edge, InnerBorder=fill, CloseMarker=ink, SelectionMarker=accent };
        }

        private static void StyleItem(SuperTabItem tab)
        {
            tab.TabColor = new SuperTabItemColorTable { Default=new SuperTabColorStates {
                Normal=Face(normal,normal), MouseOver=Face(hover,hover),
                Selected=Face(active,accent), SelectedMouseOver=Face(active,accent)
            }};
        }

        private static void DrawNativeTab(object sender,DrawItemEventArgs e)
        {
            var tabs=(NativeTabs)sender;
            if(e.Index<0 || e.Index>=tabs.TabCount)return;
            bool selected=tabs.SelectedIndex==e.Index;
            using(var face=new SolidBrush(selected?active:normal))e.Graphics.FillRectangle(face,e.Bounds);
            if(selected)
                using(var line=new SolidBrush(accent))e.Graphics.FillRectangle(line,e.Bounds.Left,e.Bounds.Bottom-2,e.Bounds.Width,2);
            var flags=TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis;
            if(tabs.RightToLeft==RightToLeft.Yes)flags|=TextFormatFlags.RightToLeft;
            TextRenderer.DrawText(e.Graphics,tabs.TabPages[e.Index].Text,e.Font,e.Bounds,ink,flags);
            if(tabs.Focused && selected)e.DrawFocusRectangle();
        }
    }
}
