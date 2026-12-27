using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using CalendarControl.Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace CalendarControl.Avalonia.Classes
{
    internal class CalendarViewDataTemplate : IDataTemplate
    {
        [AssignBinding]
        public BindingBase? Events { get; set; }

        public Control? Build(object? param)
        {
            CalendarViewBase view;
            switch (param)
            {
                case CalendarViewTypes.Day:
                    view = new DayView();
                    break;
                case CalendarViewTypes.Week:
                    view = new WeekView();
                    break;
                case CalendarViewTypes.Month:
                    view = new MonthView();
                    break;
                default:
                    return new TextBlock { Text = $"Unknown calendar view type: {param}"};
            }

            if (Events != null)
                view.Bind(CalendarViewBase.EventsProperty, Events);

            return view;
        }

        public bool Match(object? data)
        {
            return data is CalendarViewTypes;
        }
    }
}
