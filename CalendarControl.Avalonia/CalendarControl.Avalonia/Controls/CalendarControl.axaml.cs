using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using CalendarControl.Avalonia.Classes;

namespace CalendarControl.Avalonia.Controls
{
    public partial class CalendarControl : CalendarViewBase
    {
        public const int NUM_MONTHS = 12;

        private CalendarViewTypes _view = CalendarViewTypes.Week;
        public CalendarViewTypes View
        {
            get => _view;
            set => SetAndRaise(ViewProperty, ref _view, value);
        }

        #region Properties

        public static readonly DirectProperty<CalendarControl, CalendarViewTypes> ViewProperty
            = AvaloniaProperty.RegisterDirect<CalendarControl, CalendarViewTypes>(nameof(View), c => c.View, (c, v) => c.View = v, CalendarViewTypes.Month);

        #endregion

        public CalendarControl()
        {
            InitializeComponent();
        }
    }
}