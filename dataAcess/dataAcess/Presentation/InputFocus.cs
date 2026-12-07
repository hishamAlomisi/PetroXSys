using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace dataAcess.Presentation
{
    public static class InputFocus
    {
        public static readonly Color Color = Color.FromRgb(225,246,223);
        public static readonly Brush Brush = new SolidColorBrush(Color);
        private static bool installed;
        private sealed class BackgroundState { internal Brush Original; internal bool Active; }
        private sealed class NativeState { internal System.Drawing.Color Original; internal bool Active, Changing; }
        private static readonly ConditionalWeakTable<Control,BackgroundState> backgrounds = new ConditionalWeakTable<Control,BackgroundState>();
        private static readonly ConditionalWeakTable<Forms.Control,NativeState> native = new ConditionalWeakTable<Forms.Control,NativeState>();

        public static void Install()
        {
            if(installed) return;
            installed=true;
            Brush.Freeze();
            EventManager.RegisterClassHandler(typeof(Control),Keyboard.GotKeyboardFocusEvent,new KeyboardFocusChangedEventHandler((sender,args) => Update(args.OriginalSource as DependencyObject,true)),true);
            EventManager.RegisterClassHandler(typeof(Control),Keyboard.LostKeyboardFocusEvent,new KeyboardFocusChangedEventHandler((sender,args) =>
            {
                var source=args.OriginalSource as DependencyObject;
                if(source is DispatcherObject dispatcher) dispatcher.Dispatcher.BeginInvoke(DispatcherPriority.Input,new Action(()=>Update(source,false)));
            }),true);
        }

        private static void Update(DependencyObject node,bool entering)
        {
            while(node!=null)
            {
                if(node is Control control && (control is TextBox || control is PasswordBox || control is ComboBox || control is InputField || control is DateSelector || control is AccountEntry))
                {
                    var state=backgrounds.GetValue(control,_=>new BackgroundState());
                    if(entering && control.IsKeyboardFocusWithin)
                    {
                        if(!state.Active) {state.Original=control.Background;state.Active=true;}
                        control.SetCurrentValue(Control.BackgroundProperty,Brush);
                    }
                    else if(!control.IsKeyboardFocusWithin && state.Active)
                    {state.Active=false;control.SetCurrentValue(Control.BackgroundProperty,state.Original);}
                }
                node=node is Visual ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node);
            }
        }

        public static void Attach(Forms.Control root)
        {
            foreach(Forms.Control control in root.Controls)
            {
                if(control is Forms.TextBoxBase || control is Forms.ComboBox || control is Forms.DateTimePicker || control is Forms.UpDownBase)
                    native.GetValue(control,AttachNative);
                if(!(control is Forms.DataGridView) && !(control is System.Windows.Forms.Integration.ElementHost)) Attach(control);
            }
        }

        private static NativeState AttachNative(Forms.Control control)
        {
            var state=new NativeState {Original=control.BackColor};
            System.Drawing.Color focused=System.Drawing.Color.FromArgb(225,246,223);
            control.BackColorChanged+=(sender,args)=>
            {
                if(state.Changing) return;
                if(state.Active || control.ContainsFocus)
                {state.Changing=true;try {control.BackColor=focused;} finally {state.Changing=false;}}
                else state.Original=control.BackColor;
            };
            control.Enter+=(sender,args)=>{state.Active=true;control.BackColor=focused;};
            control.Leave+=(sender,args)=>{state.Changing=true;state.Active=false;try {control.BackColor=state.Original;} finally {state.Changing=false;}};
            return state;
        }
    }
}
