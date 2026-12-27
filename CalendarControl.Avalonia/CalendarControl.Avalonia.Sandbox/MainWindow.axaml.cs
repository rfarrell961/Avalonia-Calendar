using Avalonia.Controls;
using CalendarControl.Avalonia.Classes;
using System;
using System.Collections.ObjectModel;

namespace CalendarControl.Avalonia.Sandbox;

public partial class MainWindow : Window
{
    public ObservableCollection<CalendarEvent> Events { get; }

    public MainWindow()
    {
        Events = new ObservableCollection<CalendarEvent>()
        {
            new CalendarEvent("Test1", DateTime.Now, TimeSpan.FromDays(1)),
            new CalendarEvent("Test2", DateTime.Now, TimeSpan.FromDays(1))
        };

        InitializeComponent();
    }
}