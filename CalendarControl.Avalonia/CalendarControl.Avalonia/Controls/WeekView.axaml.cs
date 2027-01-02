using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using CalendarControl.Avalonia.Classes;

namespace CalendarControl.Avalonia.Controls
{
    internal partial class WeekView : CalendarViewBase
    {
        public WeekView()
        {
            InitializeComponent();
        }

        protected override void OnEventsChanged()
        {
            ConstructWeek();
            base.OnEventsChanged();
        }

        protected override void OnSelectedDateChanged()
        {
            ConstructWeek();
            base.OnSelectedDateChanged();
        }

        private void ConstructWeek()
        {
            foreach (CalendarEvent calendarEvent in Events)
            {

            }
        }
    }
}