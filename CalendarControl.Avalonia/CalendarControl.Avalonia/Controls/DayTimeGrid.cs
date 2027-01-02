using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CalendarControl.Avalonia.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalendarControl.Avalonia.Controls
{
    public class DayTimeGrid : Control
    {
        private int _hourHeight = 32;
        public int HourHeight
        {
            get => _hourHeight;
            set => SetAndRaise(HourHeightProperty, ref _hourHeight, value);
        }

        #region Properties

        public static readonly DirectProperty<DayTimeGrid, int> HourHeightProperty
            = AvaloniaProperty.RegisterDirect<DayTimeGrid, int>(nameof(HourHeight), c => c.HourHeight, (c, y) => c.HourHeight = y, 32);

        #endregion


        public override void Render(DrawingContext context)
        {
            Pen linePen = new Pen(Brushes.White, thickness: 1);

            for (int i = 0; i < _hourHeight; i++)
            {
                //context.DrawText();
                double y = (i + 1) * HourHeight;
                context.DrawLine(linePen, new Point(0, y), new Point(this.Width, y));
            }

            base.Render(context);
        }
    }
}
