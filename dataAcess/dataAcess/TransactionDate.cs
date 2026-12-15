using System;

namespace dataAcess
{
    public static class TransactionDate
    {
        // Use the business date of the document, never the report or history filter.
        // An unchanged historical document also needs permission when edited.
        public static bool Confirm(object screen, DateTime date, DateTime? original = null,
            string question = "أنت على وشك الإضافة بتاريخ مختلف. هل ترغب بالمتابعة؟")
        {
            var today = DateTime.Today;
            if (date.Date == today && (!original.HasValue || original.Value.Date == today)) return true;
            var differentDate = date.Date != today ? date : original.Value;
            return BranchPermissions.CheckDate(screen, differentDate) && msg.questionWarningMsg(question);
        }
    }
}
