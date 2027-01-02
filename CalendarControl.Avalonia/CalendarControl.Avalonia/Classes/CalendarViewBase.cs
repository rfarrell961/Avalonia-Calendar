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

        private DateTime _selectedDate = DateTime.Now;
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set => SetAndRaise(SelectedDateProperty, ref _selectedDate, value);
        }

        #region Properties

        public static readonly DirectProperty<CalendarViewBase, IEnumerable<CalendarEvent>> EventsProperty
            = AvaloniaProperty.RegisterDirect<CalendarViewBase, IEnumerable<CalendarEvent>>(nameof(Events), c => c.Events, (c, e) => c.Events = e, Enumerable.Empty<CalendarEvent>());

        public static readonly DirectProperty<CalendarViewBase, DateTime> SelectedDateProperty
            = AvaloniaProperty.RegisterDirect<CalendarViewBase, DateTime>(nameof(SelectedDate), c => c.SelectedDate, (c, y) => c.SelectedDate = y, DateTime.Now);

        #endregion

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == EventsProperty)
            {
                OnEventsChanged();
            }
            else if (change.Property == SelectedDateProperty)
            {
                OnSelectedDateChanged();
            }

            base.OnPropertyChanged(change);
        }

        protected virtual void OnEventsChanged()
        {

        }

        protected virtual void OnSelectedDateChanged()
        {

        }
    }
}
