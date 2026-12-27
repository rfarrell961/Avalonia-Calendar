using Avalonia;
using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalendarControl.Avalonia.Classes
{
    public abstract class CalendarViewBase : UserControl
    {
        private IEnumerable<CalendarEvent> _events = Enumerable.Empty<CalendarEvent>();
        public IEnumerable<CalendarEvent> Events
        {
            get => _events;
            set => SetAndRaise(EventsProperty, ref _events, value);
        }

        #region Properties

        public static readonly DirectProperty<CalendarViewBase, IEnumerable<CalendarEvent>> EventsProperty
            = AvaloniaProperty.RegisterDirect<CalendarViewBase, IEnumerable<CalendarEvent>>(nameof(Events), c => c.Events, (c, e) => c.Events = e, Enumerable.Empty<CalendarEvent>());

        #endregion
    }
}
