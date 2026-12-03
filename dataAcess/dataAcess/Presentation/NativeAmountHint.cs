using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;

namespace dataAcess.Presentation
{
    public static class NativeAmountHint
    {
        private static readonly ConditionalWeakTable<TextBox, Editor> editors = new ConditionalWeakTable<TextBox, Editor>();
        [ThreadStatic] private static Hint activeHint;

        public static void Attach(TextBox editor, Func<string> currency, Func<bool> isAmount = null)
        {
            var registration = editors.GetValue(editor, box => new Editor(box));
            registration.Currency = currency;
            registration.IsAmount = isAmount;
        }

        public static void Show(TextBox editor, string currency)
        {
            if (editor.IsDisposed || !editor.Focused || !editor.Visible || !editor.Enabled || editor.ReadOnly ||
                !AmountInWords.TryDescribe(editor.Text, currency, out var words, out var number))
            {
                Hide(editor);
                return;
            }

            if (activeHint == null) activeHint = new Hint();
            activeHint.Show(editor, words, number);
        }

        public static void Hide(TextBox editor)
        {
            if (activeHint?.Anchor == editor) activeHint.Close();
        }

        private sealed class Editor
        {
            internal Func<string> Currency;
            internal Func<bool> IsAmount;

            internal Editor(TextBox box)
            {
                box.TextChanged += (sender, args) =>
                {
                    if (!box.Focused || (IsAmount != null && !IsAmount())) Hide(box);
                    else Show(box, Currency?.Invoke());
                };
            }
        }

        private sealed class Hint
        {
            private readonly BalloonTip balloon = new BalloonTip
            {
                DefaultBalloonWidth = 60,
                MinimumBalloonWidth = 40,
                ShowBalloonOnFocus = false
            };
            private string words, number;
            internal TextBox Anchor { get; private set; }

            internal void Show(TextBox editor, string caption, string text)
            {
                if (Anchor == editor && words == caption && number == text) return;
                if (Anchor != editor)
                {
                    Close();
                    Anchor = editor;
                    editor.LostFocus += CloseOnChange;
                    editor.VisibleChanged += CloseIfUnavailable;
                    editor.EnabledChanged += CloseIfUnavailable;
                    editor.ReadOnlyChanged += CloseIfUnavailable;
                    editor.HandleDestroyed += CloseOnChange;
                    editor.KeyDown += Dismiss;
                }
                words = caption;
                number = text;
                balloon.RemoveAll();
                balloon.SetBalloonCaption(editor, caption);
                balloon.SetBalloonText(editor, text);
                balloon.ShowBalloon(editor);
            }

            private void CloseOnChange(object sender, EventArgs args) => Close();

            private void CloseIfUnavailable(object sender, EventArgs args)
            {
                if (Anchor != null && (!Anchor.Visible || !Anchor.Enabled || Anchor.ReadOnly)) Close();
            }

            private void Dismiss(object sender, KeyEventArgs args)
            {
                if (args.KeyCode == Keys.Escape) Close();
            }

            internal void Close()
            {
                var editor = Anchor;
                if (editor == null) return;
                Anchor = null;
                editor.LostFocus -= CloseOnChange;
                editor.VisibleChanged -= CloseIfUnavailable;
                editor.EnabledChanged -= CloseIfUnavailable;
                editor.ReadOnlyChanged -= CloseIfUnavailable;
                editor.HandleDestroyed -= CloseOnChange;
                editor.KeyDown -= Dismiss;
                words = number = null;
                balloon.RemoveAll();
                balloon.CloseBalloon();
            }
        }
    }
}
