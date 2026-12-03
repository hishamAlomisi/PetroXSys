using System;
using System.Data.SqlClient;

namespace dataAcess
{
	internal sealed class TrialBalanceLoadException : Exception
	{
		internal string ReferenceId { get; private set; }

		internal bool IsTimeout { get; private set; }

		internal string Stage { get; private set; }

		internal TrialBalanceLoadException(SqlException error, TrialBalanceLoadDiagnostics diagnostics, int timeoutSeconds, bool saved)
			: base(BuildMessage(error, diagnostics, timeoutSeconds, saved), error)
		{
			ReferenceId = (saved ? diagnostics.ReferenceId : "");
			IsTimeout = error.Number == -2 || error.Number == 1222;
			Stage = diagnostics.Stage;
		}

		private static string BuildMessage(SqlException error, TrialBalanceLoadDiagnostics diagnostics, int seconds, bool saved)
		{
			string text = ((error.Number != -2 && error.Number != 1222) ? ("تعذر تحميل " + diagnostics.Operation + " من قاعدة البيانات. أعد المحاولة.") : ((diagnostics.Stage == "Connecting") ? "تعذر الاتصال بقاعدة البيانات خلال المهلة المحددة. أعد المحاولة." : ("انتهت مهلة تحميل " + diagnostics.Operation + " (" + seconds + " ثانية). أعد المحاولة.")));
			if (diagnostics.LastBlockingSessionId > 0)
			{
				text += " كان الاستعلام ينتظر انتهاء عملية أخرى في قاعدة البيانات.";
			}
			if (saved)
			{
				text = text + "\nرقم التشخيص: " + diagnostics.ReferenceId;
			}
			return text;
		}
	}
}
