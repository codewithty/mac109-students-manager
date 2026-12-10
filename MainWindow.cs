using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
//^^Libraies In Use

namespace StudentsManager;


public record Student(string Name, string Id, int Age);
// Student Data Model

public class MainWindow : Window
{
    private static readonly IBrush BgBrush = Hex("#F1F5F9");
    private static readonly IBrush CardBrush = Hex("#FFFFFF");
    private static readonly IBrush BorderBrushC = Hex("#E2E8F0");
    private static readonly IBrush TextDark = Hex("#0F172A");
    private static readonly IBrush TextMuted = Hex("#64748B");
    private static readonly IBrush PrimaryBrush = Hex("#4F46E5");
    private static readonly IBrush SuccessBrush = Hex("#16A34A");
    private static readonly IBrush DangerBrush = Hex("#DC2626");

    private static readonly string[] AvatarColors = { "#4F46E5", "#0EA5E9", "#16A34A", "#F59E0B", "#DB2777", "#7C3AED", "#0D9488" };
    
    public MainWindow() // constructor
    {
        Title = "Students Management System";
        Width = 1000;
        Height = 640;
        MinWidth = 800;
        MinHeight = 520;
        Background = BgBrush;
        RequestedThemeVariant = ThemeVariant.Light;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
    }
    private static IBrush Hex(string hex) => new SolidColorBrush(Color.Parse(hex));
}