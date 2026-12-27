using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using CalendarControl.Avalonia.Classes;

namespace CalendarControl.Avalonia.Controls
{
    public partial class CalendarControl : UserControl
    {
        public const int NUM_MONTHS = 12;

        private CalendarViewTypes _view;
        public CalendarViewTypes View
        {
            get => _view;
            set => SetAndRaise(ViewProperty, ref _view, value);
        }

        private IEnumerable<CalendarEvent> _events = Enumerable.Empty<CalendarEvent>();
        public IEnumerable<CalendarEvent> Events
        {
            get => _events;
            set => SetAndRaise(EventsProperty, ref _events, value);
        }

        #region Properties

        public static readonly DirectProperty<CalendarControl, CalendarViewTypes> ViewProperty
            = AvaloniaProperty.RegisterDirect<CalendarControl, CalendarViewTypes>(nameof(View), c => c.View, (c, v) => c.View = v, CalendarViewTypes.Month);

        public static readonly DirectProperty<CalendarControl, IEnumerable<CalendarEvent>> EventsProperty
            = AvaloniaProperty.RegisterDirect<CalendarControl, IEnumerable<CalendarEvent>>(nameof(Events), c => c.Events, (c, e) => c.Events = e, Enumerable.Empty<CalendarEvent>());

        #endregion

        public CalendarControl()
        {
            InitializeComponent();

            this.DataContext = this;
        }
    }
}