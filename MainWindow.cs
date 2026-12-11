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

    private readonly TextBox txtName;
    private readonly TextBox txtId;
    private readonly TextBox txtAge;
    private readonly TextBox txtSearch;
    private readonly ListBox lstStudents;
    private readonly TextBlock lblEmpty;
    private readonly TextBlock lblTotal;
    private readonly TextBlock lblAvgAge;


    private readonly TextBlock lblStatus;
    private readonly Button btnAdd;
    private readonly Button btnUpdate;
    private readonly Button btnDelete;
    private readonly Button btnClear;

    // ───────────── Data ─────────────
    private readonly List<Student> allStudents = new();
    private readonly ObservableCollection<Student> visibleStudents = new();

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

        txtName = MakeInput("Enter student name....");
        txtId   = MakeInput("Enter student ID....");
        txtAge  = MakeInput("Enter student Age....");

        // ---------- Buttons ----------
        btnAdd    = MakeButton("Add Student", "#16A34A", "#15803D");
        btnUpdate = MakeButton("Update",      "#4F46E5", "#4338CA");
        btnDelete = MakeButton("Delete",      "#DC2626", "#B91C1C");
        btnClear  = MakeButton("Clear",       "#64748B", "#475569");

        btnUpdate.IsEnabled = false;
        btnDelete.IsEnabled = false;

        btnAdd.Click    += (_, _) => AddStudent();
        btnUpdate.Click += (_, _) => UpdateStudent();
        btnDelete.Click += (_, _) => DeleteStudent();
        btnClear.Click  += (_, _) => { ClearForm(); ShowStatus("Form cleared.", false); };

        var buttonGrid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,*"),
            RowDefinitions = new RowDefinitions("Auto,Auto"),
            Margin = new Thickness(-4, 10, -4, 0)
        };
        Place(buttonGrid, btnAdd, 0, 0);
        Place(buttonGrid, btnUpdate, 0, 1);
        Place(buttonGrid, btnDelete, 1, 0);
        Place(buttonGrid, btnClear, 1, 1);

        var form = new StackPanel { Spacing = 8 };
        form.Children.Add(new TextBlock
        {
            Text = "Student Form",
            FontSize = 22,
            FontWeight = FontWeight.Bold,
            Foreground = TextDark
        });
        form.Children.Add(new TextBlock
        {
            Text = "Fill in the details, then add or update.",
            FontSize = 13,
            Foreground = TextMuted,
            Margin = new Thickness(0, 0, 0, 10)
        });
        form.Children.Add(MakeLabel("Name"));
        form.Children.Add(txtName);
        form.Children.Add(MakeLabel("ID"));
        form.Children.Add(txtId);
        form.Children.Add(MakeLabel("Age"));
        form.Children.Add(txtAge);
        form.Children.Add(buttonGrid);

        var formCard = MakeCard(form);
        formCard.Margin = new Thickness(0, 0, 20, 0);

        // ---------- Stats cards ----------
        var totalCard = MakeStatCard("Total Students", "0", PrimaryBrush, out lblTotal);
        var avgCard   = MakeStatCard("Average Age", "—", SuccessBrush, out lblAvgAge);

        var statsGrid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,*"),
            Margin = new Thickness(0, 0, 0, 16)
        };
        totalCard.Margin = new Thickness(0, 0, 8, 0);
        avgCard.Margin = new Thickness(8, 0, 0, 0);
        Grid.SetColumn(totalCard, 0);
        Grid.SetColumn(avgCard, 1);
        statsGrid.Children.Add(totalCard);
        statsGrid.Children.Add(avgCard);

        // ---------- Search + list ----------
        txtSearch = MakeInput("Search by name or ID...");
        txtSearch.TextChanged += (_, _) => RefreshList();

        lstStudents = new ListBox
        {
            ItemsSource = visibleStudents,
            Background = Brushes.Transparent,
            ItemTemplate = new FuncDataTemplate<Student>((s, _) => BuildStudentRow(s))
        };
        lstStudents.SelectionChanged += (_, _) => OnSelectionChanged();

        // Make each row fill the list's full width so the age badge sits on the right
        lstStudents.Styles.Add(new Style(x => x.OfType<ListBoxItem>())
        {
            Setters = { new Setter(ListBoxItem.HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch) }
        });

        lblEmpty = new TextBlock
        {
            Text = "No students found.",
            Foreground = TextMuted,
            FontSize = 15,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            IsVisible = false
        };

        var listArea = new Panel();
        listArea.Children.Add(lstStudents);
        listArea.Children.Add(lblEmpty);

        var listHeader = new TextBlock
        {
            Text = "Student List",
            FontSize = 18,
            FontWeight = FontWeight.Bold,
            Foreground = TextDark,
            Margin = new Thickness(0, 0, 0, 10)
        };

        var listPanel = new DockPanel();
        DockPanel.SetDock(listHeader, Dock.Top);
        DockPanel.SetDock(txtSearch, Dock.Top);
        txtSearch.Margin = new Thickness(0, 0, 0, 12);
        listPanel.Children.Add(listHeader);
        listPanel.Children.Add(txtSearch);
        listPanel.Children.Add(listArea);

        var listCard = MakeCard(listPanel);

        var rightSide = new DockPanel();
        DockPanel.SetDock(statsGrid, Dock.Top);
        rightSide.Children.Add(statsGrid);
        rightSide.Children.Add(listCard);

        var body = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("340,*"),
            Margin = new Thickness(20)
        };
        Grid.SetColumn(formCard, 0);
        Grid.SetColumn(rightSide, 1);
        body.Children.Add(formCard);
        body.Children.Add(rightSide);

        var header = new Border
        {
            Padding = new Thickness(28, 20),
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
              {
                  new GradientStop(Color.Parse("#4F46E5"), 0),
                  new GradientStop(Color.Parse("#7C3AED"), 0.6),
                  new GradientStop(Color.Parse("#DB2777"), 1)
              }
            },
            Child = new StackPanel
            {
                Spacing = 4,
                Children =
              {
                  new TextBlock
                  {
                      Text = "Students Management System",
                      FontSize = 26,
                      FontWeight = FontWeight.Bold,
                      Foreground = Brushes.White
                  },
                  new TextBlock
                  {
                      Text = "Add, edit, search and manage your students",
                      FontSize = 14,
                      Foreground = Hex("#E0E7FF")
                  }
              }
            }
        };

        lblStatus = new TextBlock
        {
            Text = "Ready.",
            Foreground = TextMuted,
            FontSize = 13,
            VerticalAlignment = VerticalAlignment.Center,
        };
        var statusBar = new Border
        {
            Background = CardBrush,
            BorderBrush = BorderBrushC,
            BorderThickness = new Thickness(0, 1, 0, 0),
            Padding = new Thickness(20, 8),
            Child = lblStatus
        };


        var root = new DockPanel();
        DockPanel.SetDock(statusBar, Dock.Bottom);
        DockPanel.SetDock(header, Dock.Top);
        root.Children.Add(header);
        root.Children.Add(statusBar);
        root.Children.Add(body);

        Content = root;

        SeedSampleData();
    }

    // ═════════════ Actions ═════════════

    private void AddStudent()
    {
        if (!TryReadForm(null, out var student)) return;

        allStudents.Add(student);
        RefreshList();
        ClearForm();
        ShowStatus($"Student \"{student.Name}\" added.", false);
    }

    private void UpdateStudent()
    {
        if (lstStudents.SelectedItem is not Student selected)
        {
            ShowStatus("Select a student to update.", true);
            return;
        }
        if (!TryReadForm(selected.Id, out var updated)) return;

        int index = allStudents.FindIndex(s => s.Id == selected.Id);
        if (index >= 0) allStudents[index] = updated;

        RefreshList();
        ClearForm();
        ShowStatus($"Student \"{updated.Name}\" updated.", false);
    }

    private void DeleteStudent()
    {
        if (lstStudents.SelectedItem is not Student selected)
        {
            ShowStatus("Select a student to delete.", true);
            return;
        }

        allStudents.RemoveAll(s => s.Id == selected.Id);
        RefreshList();
        ClearForm();
        ShowStatus($"Student \"{selected.Name}\" deleted.", false);
    }

    private void OnSelectionChanged()
    {
        bool hasSelection = lstStudents.SelectedItem is Student;
        btnUpdate.IsEnabled = hasSelection;
        btnDelete.IsEnabled = hasSelection;

        if (lstStudents.SelectedItem is Student s)
        {
            txtName.Text = s.Name;
            txtId.Text = s.Id;
            txtAge.Text = s.Age.ToString();
            ShowStatus($"Editing \"{s.Name}\".", false);
        }
    }

    // Validates the form. excludeId = the ID being edited (so it doesn't count as a duplicate).
    private bool TryReadForm(string? excludeId, out Student student)
    {
        student = null!;
        string name = (txtName.Text ?? "").Trim();
        string id = (txtId.Text ?? "").Trim();
        string ageText = (txtAge.Text ?? "").Trim();

        if (name.Length == 0) { ShowStatus("Name is required.", true); txtName.Focus(); return false; }
        if (id.Length == 0)   { ShowStatus("ID is required.", true);   txtId.Focus();   return false; }

        if (!int.TryParse(ageText, out int age) || age < 1 || age > 120)
        {
            ShowStatus("Age must be a whole number between 1 and 120.", true);
            txtAge.Focus();
            return false;
        }

        bool duplicate = allStudents.Any(s =>
            string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(s.Id, excludeId, StringComparison.OrdinalIgnoreCase));
        if (duplicate)
        {
            ShowStatus($"A student with ID \"{id}\" already exists.", true);
            txtId.Focus();
            return false;
        }

        student = new Student(name, id, age);
        return true;
    }

    private void RefreshList()
    {
        string filter = (txtSearch?.Text ?? "").Trim();

        visibleStudents.Clear();
        foreach (var s in allStudents.Where(s =>
                     filter.Length == 0 ||
                     s.Name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                     s.Id.Contains(filter, StringComparison.OrdinalIgnoreCase)))
        {
            visibleStudents.Add(s);
        }

        lblEmpty.IsVisible = visibleStudents.Count == 0;
        lblTotal.Text = allStudents.Count.ToString();
        lblAvgAge.Text = allStudents.Count == 0 ? "—" : allStudents.Average(s => s.Age).ToString("0.0");
    }

    private void ClearForm()
    {
        txtName.Text = "";
        txtId.Text = "";
        txtAge.Text = "";
        lstStudents.SelectedItem = null;
        txtName.Focus();
    }

    private void ShowStatus(string message, bool isError)
    {
        lblStatus.Text = message;
        lblStatus.Foreground = isError ? DangerBrush : SuccessBrush;
    }

    private void SeedSampleData()
    {
        allStudents.Add(new Student("Amina Benali", "1001", 20));
        allStudents.Add(new Student("John Smith", "1002", 22));
        allStudents.Add(new Student("Maria Garcia", "1003", 19));
        allStudents.Add(new Student("Youssef Alaoui", "1004", 24));
        RefreshList();
    }

    // ═════════════ UI builders ═════════════

    // One row in the student list: colored avatar, name, ID, and an age badge
    private Control BuildStudentRow(Student? s)
    {
        if (s is null) return new TextBlock();

        string initials = string.Concat(
            s.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                  .Take(2)
                  .Select(w => char.ToUpper(w[0])));

        // Stable hash (string.GetHashCode is randomized each run), so an ID keeps the same color
        int hash = 0;
        foreach (char c in s.Id) hash = unchecked(hash * 31 + c);
        var avatarColor = Hex(AvatarColors[Math.Abs(hash % AvatarColors.Length)]);

        var avatar = new Border
        {
            Width = 42,
            Height = 42,
            CornerRadius = new CornerRadius(21),
            Background = avatarColor,
            Child = new TextBlock
            {
                Text = initials,
                Foreground = Brushes.White,
                FontWeight = FontWeight.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };

        var info = new StackPanel
        {
            Margin = new Thickness(12, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Children =
            {
                new TextBlock { Text = s.Name, FontSize = 15, FontWeight = FontWeight.SemiBold, Foreground = TextDark },
                new TextBlock { Text = $"ID: {s.Id}", FontSize = 12, Foreground = TextMuted }
            }
        };

        var ageBadge = new Border
        {
            Background = Hex("#EEF2FF"),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(10, 4),
            VerticalAlignment = VerticalAlignment.Center,
            Child = new TextBlock
            {
                Text = $"{s.Age} yrs",
                FontSize = 12,
                FontWeight = FontWeight.SemiBold,
                Foreground = PrimaryBrush
            }
        };

        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        Grid.SetColumn(avatar, 0);
        Grid.SetColumn(info, 1);
        Grid.SetColumn(ageBadge, 2);
        row.Children.Add(avatar);
        row.Children.Add(info);
        row.Children.Add(ageBadge);

        return new Border { Padding = new Thickness(4, 6), Child = row };
    }

    private static Border MakeCard(Control child) => new()
    {
        Background = CardBrush,
        CornerRadius = new CornerRadius(14),
        Padding = new Thickness(22),
        BorderBrush = BorderBrushC,
        BorderThickness = new Thickness(1),
        BoxShadow = BoxShadows.Parse("0 4 14 0 #1A0F172A"),
        Child = child
    };

    private static Border MakeStatCard(string title, string value, IBrush accent, out TextBlock valueBlock)
    {
        valueBlock = new TextBlock
        {
            Text = value,
            FontSize = 30,
            FontWeight = FontWeight.Bold,
            Foreground = accent
        };

        var content = new StackPanel
        {
            Children =
            {
                new TextBlock { Text = title, FontSize = 13, Foreground = TextMuted },
                valueBlock
            }
        };

        var card = MakeCard(content);
        card.Padding = new Thickness(18, 14);
        card.BorderThickness = new Thickness(5, 1, 1, 1); // colored accent stripe on the left
        card.BorderBrush = accent;
        return card;
    }

    private static TextBox MakeInput(string placeholder) => new()
    {
        PlaceholderText = placeholder,
        CornerRadius = new CornerRadius(8),
        Padding = new Thickness(12, 9),
        FontSize = 14,
        Background = Hex("#F8FAFC"),
        BorderBrush = BorderBrushC
    };

    private static TextBlock MakeLabel(string text) => new()
    {
        Text = text,
        FontSize = 13,
        FontWeight = FontWeight.SemiBold,
        Foreground = TextDark,
        Margin = new Thickness(0, 6, 0, 0)
    };

    private static Button MakeButton(string text, string color, string hoverColor)
    {
        var b = new Button
        {
            Content = text,
            Background = Hex(color),
            Foreground = Brushes.White,
            FontWeight = FontWeight.SemiBold,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Padding = new Thickness(0, 11),
            CornerRadius = new CornerRadius(8),
            Margin = new Thickness(4)
        };

        // Keep our colors when hovering/pressing/disabled (overrides the Fluent theme defaults)
        b.Resources["ButtonBackgroundPointerOver"] = Hex(hoverColor);
        b.Resources["ButtonForegroundPointerOver"] = Brushes.White;
        b.Resources["ButtonBackgroundPressed"] = Hex(hoverColor);
        b.Resources["ButtonForegroundPressed"] = Brushes.White;
        b.Resources["ButtonBackgroundDisabled"] = Hex("#CBD5E1");
        b.Resources["ButtonForegroundDisabled"] = Brushes.White;
        return b;
    }

    private static void Place(Grid grid, Control control, int row, int col)
    {
        Grid.SetRow(control, row);
        Grid.SetColumn(control, col);
        grid.Children.Add(control);
    }

    private static IBrush Hex(string hex) => new SolidColorBrush(Color.Parse(hex));
}