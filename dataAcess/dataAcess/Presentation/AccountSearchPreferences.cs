using System.Threading;

namespace dataAcess.Presentation
{
    public static class AccountSearchPreferences
    {
        private static bool matchAnywhere = true;

        public static bool MatchAnywhere
        {
            get => Volatile.Read(ref matchAnywhere);
            set => Volatile.Write(ref matchAnywhere, value);
        }
    }
}
