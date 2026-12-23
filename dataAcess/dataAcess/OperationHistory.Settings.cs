using System;
using System.Configuration;
using System.Globalization;
using System.Linq;

namespace dataAcess
{
    public sealed partial class OperationHistory
    {
        // Only the named preferences belong in this record. Never enumerate the settings
        // provider, which also holds connection information and application secrets.
        public static void SavePreferences(ApplicationSettingsBase settings, string screen, Action apply,
            params (string Key, string Caption, bool Masked)[] fields)
        {
            var previous = fields.Select(f => settings[f.Key]).ToArray();
            bool saving = false;
            try
            {
                apply();
                var changed = Enumerable.Range(0, fields.Length)
                    .Where(i => !Equals(previous[i], settings[fields[i].Key])).ToArray();
                if (changed.Length == 0 || !BranchDatabase.IsInstalled || clsSettings.BranchID <= 0 ||
                    !long.TryParse(clsSettings.userID, out long actor) || actor <= 0)
                {
                    settings.Save();
                    return;
                }
                using var db = dataAccessLayer.CreateConnection();
                BranchDatabase.Open(db);
                using var tx = db.BeginTransaction();
                string Value(int i, bool before) => fields[i].Masked ? (before ? "محجوب" : "تغيّرت القيمة المحجوبة") :
                    Convert.ToString(before ? previous[i] : settings[fields[i].Key], CultureInfo.InvariantCulture);
                Write(tx, actor, "تعديل", screen, changed.Select(i => fields[i].Caption).ToArray(),
                    changed.Select(i => Value(i, true)).ToArray(), changed.Select(i => Value(i, false)).ToArray(), actor);
                saving = true;
                settings.Save();
                tx.Commit();
            }
            catch
            {
                // A local configuration file cannot participate in a SQL transaction.
                // Restore its previous values if persisting the change or committing fails.
                for (int i = 0; i < fields.Length; i++) settings[fields[i].Key] = previous[i];
                if (saving) settings.Save();
                throw;
            }
        }
    }
}
