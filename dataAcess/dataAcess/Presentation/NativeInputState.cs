using System;
using System.Runtime.CompilerServices;
using Forms=System.Windows.Forms;

namespace dataAcess.Presentation
{
    public static class NativeInputState
    {
        private sealed class State { internal Func<bool> Focused; internal Func<bool> RequestFocus; }
        private static readonly ConditionalWeakTable<Forms.Control,State> states=new ConditionalWeakTable<Forms.Control,State>();
        public static void Register(Forms.Control control,Func<bool> focused,Func<bool> requestFocus=null)
        {var state=states.GetOrCreateValue(control);state.Focused=focused;state.RequestFocus=requestFocus;}
        public static bool Focus(Forms.Control control)=>control!=null && !control.IsDisposed && (states.TryGetValue(control,out var state) && state.RequestFocus!=null ? state.RequestFocus() : control.Focus());
        public static bool Focus(System.Windows.UIElement control)=>control?.Focus()==true;
        public static bool HasEditor(Forms.Control control)=>states.TryGetValue(control,out var state) && state.RequestFocus!=null;
        public static bool Focused(Forms.Control control) => control!=null && !control.IsDisposed &&
            (control.Focused || states.TryGetValue(control,out var state) && state.Focused());
        public static bool ContainsFocus(Forms.Control control)
        {
            if(control==null || control.IsDisposed)return false;
            if(control.ContainsFocus || Focused(control))return true;
            foreach(Forms.Control child in control.Controls)if(ContainsFocus(child))return true;
            return false;
        }
    }
}
