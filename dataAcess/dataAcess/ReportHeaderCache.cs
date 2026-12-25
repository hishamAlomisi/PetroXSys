using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace dataAcess
{
    public sealed class ReportHeaderRecord
    {
        private readonly byte[] logoPng;

        public ReportHeaderRecord(long branchID, string arabicName, string englishName,
            string arabicAddress, string englishAddress, string phones, byte[] logoPng)
        {
            if (branchID <= 0) throw new ArgumentOutOfRangeException(nameof(branchID));
            BranchID = branchID;
            ArabicName = arabicName ?? string.Empty;
            EnglishName = englishName ?? string.Empty;
            ArabicAddress = arabicAddress ?? string.Empty;
            EnglishAddress = englishAddress ?? string.Empty;
            Phones = phones ?? string.Empty;
            this.logoPng = logoPng == null ? null : (byte[])logoPng.Clone();
            Signature = CreateSignature();
        }

        public long BranchID { get; }
        public string ArabicName { get; }
        public string EnglishName { get; }
        public string ArabicAddress { get; }
        public string EnglishAddress { get; }
        public string Phones { get; }
        public string Signature { get; }
        public byte[] CopyLogoPng() => logoPng == null ? null : (byte[])logoPng.Clone();
        public bool HasContent => ArabicName.Length != 0 || EnglishName.Length != 0 ||
            ArabicAddress.Length != 0 || EnglishAddress.Length != 0 || Phones.Length != 0 || logoPng != null && logoPng.Length > 0;

        private string CreateSignature()
        {
            using (var hash = SHA256.Create())
            {
                byte[] text = Encoding.UTF8.GetBytes(string.Join("\0", BranchID.ToString(CultureInfo.InvariantCulture),
                    ArabicName, EnglishName, ArabicAddress, EnglishAddress, Phones));
                byte[] logoHash = hash.ComputeHash(logoPng ?? Array.Empty<byte>());
                byte[] content = new byte[text.Length + logoHash.Length];
                Buffer.BlockCopy(text, 0, content, 0, text.Length);
                Buffer.BlockCopy(logoHash, 0, content, text.Length, logoHash.Length);
                return Convert.ToBase64String(hash.ComputeHash(content));
            }
        }
    }

    public static class ReportHeaderCache
    {
        private static readonly object Gate = new object();
        private static Dictionary<long, ReportHeaderRecord> records = new Dictionary<long, ReportHeaderRecord>();
        private static bool available;

        public static bool IsAvailable { get { lock (Gate) return available; } }

        public static void Replace(IEnumerable<ReportHeaderRecord> values)
        {
            var next = (values ?? Enumerable.Empty<ReportHeaderRecord>())
                .Where(value => value != null).ToDictionary(value => value.BranchID);
            lock (Gate) { records = next; available = true; }
        }

        public static void MarkUnavailable()
        {
            lock (Gate) { records = new Dictionary<long, ReportHeaderRecord>(); available = false; }
        }

        public static void Upsert(ReportHeaderRecord value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            lock (Gate) { records[value.BranchID] = value; available = true; }
        }

        public static void Remove(long branchID)
        {
            lock (Gate) records.Remove(branchID);
        }

        public static ReportHeaderRecord GetBranch(long branchID)
        {
            lock (Gate) return records.TryGetValue(branchID, out var value) ? value : null;
        }

        public static ReportHeaderRecord GetForBranch(long branchID)
        {
            lock (Gate)
            {
                if (branchID <= 0) return null;
                if (records.TryGetValue(branchID, out var branch)) return branch;
                return records.TryGetValue(clsSettings.AdministrationBranchID, out var administration) ? administration : null;
            }
        }
    }
}
