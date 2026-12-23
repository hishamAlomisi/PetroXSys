using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace dataAcess
{
    /// <summary>Compiled once per branch profile. A checked parent alone never grants its children.</summary>
    public sealed class PermissionSet
    {
        private readonly HashSet<string> effective = new HashSet<string>(StringComparer.Ordinal);

        public PermissionSet(IEnumerable<string> keys)
        {
            var saved = new HashSet<string>(keys, StringComparer.Ordinal);
            bool Visit(PermissionNode node)
            {
                if (!saved.Contains(node.Key)) return false;
                bool any = node.Children.Count == 0 && node.Key != "menu.OtherPermissions";
                foreach (var child in node.Children) any |= Visit(child);
                if (any) effective.Add(node.Key);
                return any;
            }
            Visit(PermissionCatalog.Root);
        }

        public bool CanOpen(string screen) => effective.Contains(PermissionCatalog.ScreenKey(screen));
        public bool Allows(string screen, string action) => effective.Contains(PermissionCatalog.ScreenKey(screen) + "." + action);
    }

    public static class BranchPermissions
    {
        // Publish a complete snapshot. No UI traversal or database reads on commands and form openings.
        private sealed class Session
        {
            internal readonly long Branch;
            internal readonly string User;
            internal readonly long Group;
            internal readonly bool Admin;
            internal readonly PermissionSet Permissions;

            internal Session(long group)
            {
                Group = group;
                Branch = clsSettings.BranchID;
                User = clsSettings.userID;
                if (Branch <= 0 || !long.TryParse(User, out long id) || id <= 0) return;
                Admin = group == 1 || clsSettings.userName == "مدير النظام" || clsSettings.per_groupName == "مدراء النظام";
                // Offline tools can open an administrative session with no grant store.
                // The two daily sales overrides then remain unavailable.
                if (Admin && string.IsNullOrWhiteSpace(dataAccessLayer.con?.ConnectionString)) return;
                var grants = BranchGrantStore.Load(id, Group, Branch);
                if (grants != null) Permissions = new PermissionSet(grants);
            }
        }

        private static volatile Session session;
        private static Session Current
        {
            get
            {
                var active = session;
                return active != null && active.Branch == clsSettings.BranchID && active.User == clsSettings.userID ? active : null;
            }
        }

        public static void Start(long group)
        {
            session = null;
            session = new Session(group);
        }

        public static void Reload()
        {
            var active = Current;
            if (active != null) Start(active.Group);
        }

        public static void Clear() => session = null;
        public static bool IsAdministrator => Current?.Admin == true;
        public static bool CanExceedCeiling => Allows("frm_AccountsCeiling", "ExceedCeiling");
        public static bool CanExceedTank => Allows("frm_TanksSetup", "ExceedTank");
        public static bool CanViewOthers => Allows("frm_Users", "ViewOthers");

        public static bool CanOpen(string screen)
        {
            var active = Current;
            return active != null && (active.Admin || active.Permissions?.CanOpen(screen) == true);
        }

        public static bool Allows(string screen, string action)
        {
            var active = Current;
            if (active == null) return false;
            if (active.Admin && !PermissionCatalog.RequiresExplicitGrant(PermissionCatalog.ScreenKey(screen) + "." + action)) return true;
            return active.Permissions?.Allows(screen, action) == true;
        }

        public static string Route(string screen, string caption)
        {
            // The same form is hosted under two different commands and cached by caption.
            return screen == "frm_PersonalInfo" && caption == "معلومات شخصية" ? "PersonalInformation" : screen;
        }

        private static string Screen(object owner)
        {
            if (owner is string screen) return screen;
            return Route(owner.GetType().Name, (owner as Control)?.AccessibleName);
        }

        public static bool CheckOpen(string screen)
        {
            if (CanOpen(screen)) return true;
            return Deny("فتح «" + PermissionCatalog.Caption(screen, null) + "»");
        }

        public static bool Check(object owner, string action)
        {
            string screen = Screen(owner);
            if (Allows(screen, action)) return true;
            return Deny("«" + PermissionCatalog.Caption(screen, action) + "» في «" + PermissionCatalog.Caption(screen, null) + "»");
        }

        public static bool CheckDate(object screen, DateTime date)
            => date.Date == DateTime.Today || Check(screen, "DifferentDate");

        private static bool Deny(string description)
        {
            string reason = Current?.Permissions == null ? Environment.NewLine + "اطلب من مدير النظام تحديث قاعدة البيانات وتسجيل الدخول مجدداً." : "";
            MessageBox.Show("ليس لديك صلاحية " + description + "." + reason, "الصلاحيات",
                MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            return false;
        }
    }
}
