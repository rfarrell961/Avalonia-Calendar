using Avalonia.Controls;
using Avalonia.Controls.Templates;
using CalendarControl.Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace CalendarControl.Avalonia.Classes
{
    internal class CalendarViewDataTemplate : IDataTemplate
    {
        public Control? Build(object? param)
        {
            switch (param)
            {
                case CalendarViewTypes.Day:
                    return new DayView();
                case CalendarViewTypes.Week:
                    return new WeekView();
                case CalendarViewTypes.Month:
                    return new MonthView();
                default:
                    return new TextBlock { Text = $"Unknown calendar view type: {param}"}; ;
            }
        }

        public bool Match(object? data)
        {
            return data is CalendarViewTypes;
        }
    }
}
