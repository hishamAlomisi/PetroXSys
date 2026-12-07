using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Forms=System.Windows.Forms;

namespace dataAcess.Presentation
{
    public static class NativeEditorEvents
    {
        private static readonly DependencyProperty SourceProperty=DependencyProperty.RegisterAttached("Source",typeof(Forms.Control),typeof(NativeEditorEvents));
        private static readonly ConditionalWeakTable<FrameworkElement,Forms.Control> attached=new ConditionalWeakTable<FrameworkElement,Forms.Control>();
        private static readonly PropertyInfo eventsProperty=typeof(Component).GetProperty("Events",BindingFlags.Instance|BindingFlags.NonPublic);
        private static readonly object textEvent=typeof(Forms.Control).GetField("EventText",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
        private static WeakReference<Forms.Control> focused=new WeakReference<Forms.Control>(null);

        public static void Raise(Forms.Control source,string name,EventArgs args)
        {
            if(source.IsDisposed)return;
            MethodInfo callback=null;
            for(Type type=source.GetType();type!=null && callback==null;type=type.BaseType)
                foreach(var method in type.GetMethods(BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.DeclaredOnly))
                    if(method.Name==name && method.GetParameters().Length==1 && method.GetParameters()[0].ParameterType.IsInstanceOfType(args)) {callback=method;break;}
            try {callback?.Invoke(source,new object[]{args});}
            catch(TargetInvocationException error) when(error.InnerException!=null)
            {System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw();}
        }

        public static void SetText(Forms.TextBoxBase source,string text)
        {
            if(source.Text==text)return;
            var events=(EventHandlerList)eventsProperty.GetValue(source);
            var handlers=events[textEvent];
            events.RemoveHandler(textEvent,handlers);
            try {source.Text=text;source.Modified=true;}
            finally {events.AddHandler(textEvent,handlers);}
            try {(handlers as EventHandler)?.Invoke(source,EventArgs.Empty);}
            catch(TargetInvocationException error) when(error.InnerException!=null)
            {System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw();}
        }

        public static bool ValidateFocused(Forms.Form owner)
        {
            if(!focused.TryGetTarget(out var source) || source.IsDisposed || source.FindForm()!=owner || !NativeInputState.Focused(source))return true;
            var validation=new CancelEventArgs();Raise(source,"OnValidating",validation);
            if(!validation.Cancel)Raise(source,"OnValidated",EventArgs.Empty);
            return !validation.Cancel;
        }

        public static void RaiseBusiness(Forms.Control source,string name,EventArgs args)
        {
            var key=typeof(Forms.Control).GetField("Event"+name,BindingFlags.Static|BindingFlags.NonPublic)?.GetValue(null);
            if(key==null || source.IsDisposed)return;
            var events=(EventHandlerList)eventsProperty.GetValue(source);
            try {events[key]?.DynamicInvoke(source,args);}
            catch(TargetInvocationException error) when(error.InnerException!=null)
            {System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw();}
        }
        public static bool HasBusiness(Forms.Control source,string name)
        {
            var key=typeof(Forms.Control).GetField("Event"+name,BindingFlags.Static|BindingFlags.NonPublic)?.GetValue(null);
            return key!=null && ((EventHandlerList)eventsProperty.GetValue(source))[key]!=null;
        }

        public static void Attach(Forms.Control source,FrameworkElement view)
        {
            if(attached.TryGetValue(view,out _))return;
            attached.Add(view,source);view.SetValue(SourceProperty,source);
            bool entered=false,skipValidation=false,redirecting=false;
            TextBox textEditor()
            {
                if(view is TextBox box)return box;
                if(view is AccountEntry account)return account.Editor;
                if(view is ComboBox choice && choice.IsEditable){choice.ApplyTemplate();return choice.Template.FindName("PART_EditableTextBox",choice) as TextBox;}
                return null;
            }
            void selection()
            {
                var editor=textEditor();
                if(editor!=null && source is Forms.TextBoxBase original)editor.Select(Math.Min(original.SelectionStart,editor.Text.Length),Math.Min(original.SelectionLength,Math.Max(0,editor.Text.Length-original.SelectionStart)));
            }
            bool focus()
            {
                if(!view.IsVisible || !view.IsEnabled)return false;
                bool result=textEditor()?.Focus() ?? (view.Focus() || view.MoveFocus(new TraversalRequest(FocusNavigationDirection.First)));
                if(result)view.Dispatcher.BeginInvoke(DispatcherPriority.Input,new Action(selection));
                return result;
            }
            NativeInputState.Register(source,()=>view.IsKeyboardFocusWithin,focus);
            view.GotKeyboardFocus+=(sender,args)=>
            {
                if(entered || !view.IsKeyboardFocusWithin)return;
                entered=true;focused.SetTarget(source);
                if(!redirecting){Raise(source,"OnEnter",EventArgs.Empty);Raise(source,"OnGotFocus",EventArgs.Empty);}
                selection();
            };
            view.PreviewLostKeyboardFocus+=(sender,args)=>
            {
                if(args.NewFocus is DependencyObject next && (next==view || view.IsAncestorOf(next)))return;
                DependencyObject target=args.NewFocus as DependencyObject;
                while(target!=null && !(target.GetValue(SourceProperty) is Forms.Control))target=target is Visual ? VisualTreeHelper.GetParent(target) : LogicalTreeHelper.GetParent(target);
                skipValidation=target?.GetValue(SourceProperty) is Forms.Control nextSource && !nextSource.CausesValidation;
                if(skipValidation)return;
                var validation=new CancelEventArgs();Raise(source,"OnValidating",validation);
                if(validation.Cancel)args.Handled=true;
            };
            view.LostKeyboardFocus+=(sender,args)=>
            {
                if(view.IsKeyboardFocusWithin || !entered)return;
                entered=false;
                Raise(source,"OnLeave",EventArgs.Empty);Raise(source,"OnLostFocus",EventArgs.Empty);
                if(!skipValidation)Raise(source,"OnValidated",EventArgs.Empty);
                skipValidation=false;
            };
            EventHandler nativeEnter=(sender,args)=>
            {
                if(view.IsKeyboardFocusWithin || source.IsDisposed)return;
                view.Dispatcher.BeginInvoke(DispatcherPriority.Input,new Action(()=>
                {if(source.IsDisposed || !source.ContainsFocus)return;redirecting=true;try {focus();}finally {redirecting=false;}}));
            };
            source.Enter+=nativeEnter;
            bool observing=true;
            view.Unloaded+=(sender,args)=>{if(observing){source.Enter-=nativeEnter;observing=false;}};
            view.Loaded+=(sender,args)=>{if(!observing && !source.IsDisposed){source.Enter+=nativeEnter;observing=true;}};
            Forms.Keys modifiers()=>((Keyboard.Modifiers&ModifierKeys.Control)!=0 ? Forms.Keys.Control : Forms.Keys.None)|((Keyboard.Modifiers&ModifierKeys.Shift)!=0 ? Forms.Keys.Shift : Forms.Keys.None)|((Keyboard.Modifiers&ModifierKeys.Alt)!=0 ? Forms.Keys.Alt : Forms.Keys.None);
            view.AddHandler(UIElement.PreviewKeyDownEvent,new KeyEventHandler((sender,args)=>
            {
                var actual=args.Key==Key.System ? args.SystemKey : args.Key;
                if(view is AccountEntry account && account.IsDropDownOpen && (actual==Key.Down || actual==Key.Up || actual==Key.Enter || actual==Key.Tab || actual==Key.Escape))return;
                var input=new Forms.KeyEventArgs((Forms.Keys)KeyInterop.VirtualKeyFromKey(actual)|modifiers());
                Raise(source,"OnPreviewKeyDown",new Forms.PreviewKeyDownEventArgs(input.KeyData));
                Raise(source,"OnKeyDown",input);
                if(input.Handled || input.SuppressKeyPress){args.Handled=true;return;}
                char special=actual==Key.Back ? '\b' : actual==Key.Enter ? '\r' : actual==Key.Tab ? '\t' : '\0';
                if(special!='\0'){var press=new Forms.KeyPressEventArgs(special);Raise(source,"OnKeyPress",press);if(press.Handled)args.Handled=true;}
            }),true);
            view.AddHandler(UIElement.PreviewKeyUpEvent,new KeyEventHandler((sender,args)=>
            {var input=new Forms.KeyEventArgs((Forms.Keys)KeyInterop.VirtualKeyFromKey(args.Key==Key.System ? args.SystemKey : args.Key)|modifiers());Raise(source,"OnKeyUp",input);if(input.Handled)args.Handled=true;}),true);
            view.PreviewTextInput+=(sender,args)=>
            {
                foreach(char character in args.Text)
                {var press=new Forms.KeyPressEventArgs(character);Raise(source,"OnKeyPress",press);if(press.Handled){args.Handled=true;break;}}
            };
            Forms.MouseEventArgs mouse(MouseButtonEventArgs args)
            {
                var point=args.GetPosition(view);var dpi=VisualTreeHelper.GetDpi(view);
                var button=args.ChangedButton==MouseButton.Right ? Forms.MouseButtons.Right : args.ChangedButton==MouseButton.Middle ? Forms.MouseButtons.Middle : Forms.MouseButtons.Left;
                return new Forms.MouseEventArgs(button,args.ClickCount,(int)Math.Round(point.X*dpi.DpiScaleX),(int)Math.Round(point.Y*dpi.DpiScaleY),0);
            }
            view.AddHandler(UIElement.MouseDownEvent,new MouseButtonEventHandler((sender,args)=>RaiseBusiness(source,"MouseDown",mouse(args))),true);
            view.AddHandler(UIElement.MouseUpEvent,new MouseButtonEventHandler((sender,args)=>
            {
                var point=args.GetPosition(view);RaiseBusiness(source,"MouseUp",mouse(args));
                if(point.X<0 || point.X>view.ActualWidth || point.Y<0 || point.Y>view.ActualHeight)return;
                RaiseBusiness(source,"MouseClick",mouse(args));
                if(args.ChangedButton==MouseButton.Left && !(view is System.Windows.Controls.Primitives.ButtonBase) && !(source is Forms.DataGridView) && !(source is Forms.TreeView))Raise(source,"OnClick",EventArgs.Empty);
            }),true);
            if(view is Control control)control.MouseDoubleClick+=(sender,args)=>
            {RaiseBusiness(source,"MouseDoubleClick",mouse(args));if(!(source is Forms.DataGridView) && !(source is Forms.TreeView) && !(source is Forms.ListBox))Raise(source,"OnDoubleClick",EventArgs.Empty);};
            view.MouseEnter+=(sender,args)=>Raise(source,"OnMouseEnter",EventArgs.Empty);
            view.MouseLeave+=(sender,args)=>Raise(source,"OnMouseLeave",EventArgs.Empty);
            view.MouseMove+=(sender,args)=>
            {var point=args.GetPosition(view);RaiseBusiness(source,"MouseMove",new Forms.MouseEventArgs(Forms.Control.MouseButtons,0,(int)point.X,(int)point.Y,0));};
            view.AddHandler(UIElement.MouseWheelEvent,new MouseWheelEventHandler((sender,args)=>
            {var point=args.GetPosition(view);RaiseBusiness(source,"MouseWheel",new Forms.MouseEventArgs(Forms.Control.MouseButtons,0,(int)point.X,(int)point.Y,args.Delta));}),true);
        }
    }
}
