using System;
using System.Collections.Generic;
using System.Text;

namespace CalendarControl.Avalonia.Classes
{
    public class CalendarEvent
    {
        public string Name { get; }

        public DateTime Start { get; }

        public TimeSpan Duration { get; }

        public DateTime End => Start + Duration;

        public CalendarEvent(string name, DateTime start, TimeSpan duration)
        {
            Start = start;
            Duration = duration;
            Name = name;
        }
    }
}
