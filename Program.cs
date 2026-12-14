<<<<<<< HEAD
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace DentalClinicDashboard;

internal static class Program
=======
namespace DentalClinicSystem;

static class Program
>>>>>>> 67f746b6ae705690530f326b95aad076e0c417dd
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
<<<<<<< HEAD
        Application.Run(new DashboardForm());
    }
}

internal sealed class DashboardForm : Form
{
    // COLORS
    private static readonly Color Page = Color.FromArgb(8, 20, 37);
    private static readonly Color Sidebar = Color.FromArgb(15, 34, 58);
    private static readonly Color Surface = Color.FromArgb(17, 35, 59);
    private static readonly Color SurfaceLight = Color.FromArgb(26, 47, 73);
    private static readonly Color TextMain = Color.FromArgb(240, 246, 255);
    private static readonly Color TextMuted = Color.FromArgb(158, 177, 201);
    private static readonly Color Teal = Color.FromArgb(0, 224, 190);
    private static readonly Color Blue = Color.FromArgb(48, 145, 255);
    private static readonly Color Green = Color.FromArgb(25, 205, 132);
    private static readonly Color Orange = Color.FromArgb(255, 177, 62);
    private static readonly Color Purple = Color.FromArgb(174, 105, 255);

    // DATA
    private readonly List<Appointment> _appointments = new();
    private readonly List<AuditEntry> _auditEntries = new();

    // CONTROLS
    private readonly DataGridView _appointmentGrid = new();
    private readonly DataGridView _auditGrid = new();

    private TextBox _auditSearch = new();

    private Label _appointmentMetric = new();
    private Label _arrivedMetric = new();
    private Label _revenueMetric = new();
    private Label _patientMetric = new();

    private const decimal DailyRevenue = 3240m;
    private const int TotalPatients = 1248;

    public DashboardForm()
    {
        Text = "Dental Clinic Management System";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1450, 900);
        MinimumSize = new Size(1180, 760);

        BackColor = Page;
        ForeColor = TextMain;
        Font = new Font("Segoe UI", 9.5F);

        InitializeDemoData();
        BuildInterface();
        RefreshDashboard();
    }

    // INITIAL SAMPLE DATA

    private void InitializeDemoData()
    {
        DateTime today = DateTime.Today;

        _appointments.AddRange(new[]
        {
            new Appointment("Omar Farooq", "Cleaning", "Dr. Kareem",
                today.AddHours(9), "Arrived"),

            new Appointment("Sara Ahmed", "Filling", "Dr. Nora",
                today.AddHours(10).AddMinutes(30), "Waiting"),

            new Appointment("Ali Hassan", "Checkup", "Dr. Kareem",
                today.AddHours(11).AddMinutes(15), "Waiting"),

            new Appointment("Lana Mustafa", "Braces", "Dr. Nora",
                today.AddHours(13), "Scheduled"),

            new Appointment("Ahmed Khalid", "Extraction", "Dr. Kareem",
                today.AddHours(14).AddMinutes(30), "Scheduled")
        });

        _auditEntries.AddRange(new[]
        {
            new AuditEntry(DateTime.Now.AddMinutes(-5),
                "Dr. Kareem", "Admin", "192.168.1.10",
                "Updated staff permissions", "SUCCESS"),

            new AuditEntry(DateTime.Now.AddMinutes(-18),
                "Dr. Nora", "Dentist", "192.168.1.15",
                "Opened a patient clinical record", "INFO"),

            new AuditEntry(DateTime.Now.AddMinutes(-30),
                "Sarah M.", "Receptionist", "192.168.1.24",
                "Created a new appointment", "SUCCESS"),

            new AuditEntry(DateTime.Now.AddMinutes(-55),
                "System", "System", "—",
                "Database backup completed", "INFO"),

            new AuditEntry(DateTime.Now.AddMinutes(-90),
                "Dr. Kareem", "Admin", "192.168.1.10",
                "Approved billing adjustment", "REVIEW")
        });
    }

    // MAIN INTERFACE

    private void BuildInterface()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Page,
            Margin = Padding.Empty
        };

        root.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 235));

        root.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        root.Controls.Add(BuildSidebar(), 0, 0);
        root.Controls.Add(BuildMainContent(), 1, 0);

        Controls.Add(root);
    }

    // SIDEBAR

    private Control BuildSidebar()
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Sidebar,
            Padding = new Padding(16, 20, 10, 15)
        };

        var logo = new Label
        {
            Text = "🦷",
            Font = new Font("Segoe UI Emoji", 42),
            ForeColor = Teal,
            AutoSize = false,
            Size = new Size(190, 65),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(5, 15)
        };

        var clinicName = MakeLabel(
            "DENTAL CLINIC", 15, TextMain, true);

        clinicName.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        clinicName.Location = new Point(10, 87);
        clinicName.Size = new Size(195, 30);
        clinicName.TextAlign = ContentAlignment.MiddleCenter;

        var slogan = MakeLabel(
            "Healthy Smile • Better Life", 8.5F, TextMuted);

        slogan.Location = new Point(10, 119);
        slogan.Size = new Size(195, 24);
        slogan.TextAlign = ContentAlignment.MiddleCenter;

        sidebar.Controls.Add(logo);
        sidebar.Controls.Add(clinicName);
        sidebar.Controls.Add(slogan);

        var navigation = new FlowLayoutPanel
        {
            Location = new Point(8, 175),
            Size = new Size(205, 450),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Sidebar
        };

        AddNavigationButton(navigation, "⌂", "Dashboard", true);
        AddNavigationButton(navigation, "▦", "Appointments");
        AddNavigationButton(navigation, "♙", "Patients");
        AddNavigationButton(navigation, "♟", "Doctors");
        AddNavigationButton(navigation, "▣", "Billing");
        AddNavigationButton(navigation, "▥", "Reports");
        AddNavigationButton(navigation, "⚙", "Settings");
        AddNavigationButton(navigation, "⇥", "Logout");

        sidebar.Controls.Add(navigation);

        var status = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 105,
            BackColor = Surface,
            Padding = new Padding(10)
        };

        status.Controls.Add(new Label
        {
            Text = "♡",
            Font = new Font("Segoe UI", 25, FontStyle.Bold),
            ForeColor = Teal,
            Location = new Point(5, 5),
            Size = new Size(180, 35),
            TextAlign = ContentAlignment.MiddleCenter
        });

        status.Controls.Add(new Label
        {
            Text = "Clinic Status",
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = TextMain,
            Location = new Point(5, 43),
            Size = new Size(180, 22),
            TextAlign = ContentAlignment.MiddleCenter
        });

        status.Controls.Add(new Label
        {
            Text = "●  Online",
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Green,
            Location = new Point(5, 68),
            Size = new Size(180, 22),
            TextAlign = ContentAlignment.MiddleCenter
        });

        sidebar.Controls.Add(status);

        return sidebar;
    }

    private void AddNavigationButton(
        FlowLayoutPanel parent,
        string icon,
        string title,
        bool active = false)
    {
        var button = new Button
        {
            Text = $"{icon}     {title}",
            Size = new Size(195, 48),
            FlatStyle = FlatStyle.Flat,
            BackColor = active ? Color.FromArgb(0, 113, 111) : Sidebar,
            ForeColor = TextMain,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(13, 0, 0, 0),
            Margin = new Padding(0, 0, 0, 5),
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderSize = 0;

        button.Click += (_, _) =>
        {
            if (title == "Appointments")
            {
                _appointmentGrid.Focus();
            }
            else if (title == "Dashboard")
            {
                RefreshDashboard();
            }
            else
            {
                MessageBox.Show(
                    $"{title} module is not implemented in this demo.",
                    "Clinic Management System",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        };

        parent.Controls.Add(button);
    }

    // MAIN CONTENT LAYOUT

    private Control BuildMainContent()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(18),
            BackColor = Page
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 126));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 56));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 44));

        layout.Controls.Add(BuildHeader(), 0, 0);
        layout.Controls.Add(BuildMetricCards(), 0, 1);
        layout.Controls.Add(BuildMiddleSection(), 0, 2);
        layout.Controls.Add(BuildBottomSection(), 0, 3);

        return layout;
    }

    // HEADER

    private Control BuildHeader()
    {
        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Page,
            Margin = new Padding(0, 0, 0, 8)
        };

        var title = MakeLabel(
            "DENTAL CLINIC", 26, TextMain, true);

        title.Font = new Font("Segoe UI", 25, FontStyle.Bold);
        title.Location = new Point(8, 0);
        title.Size = new Size(500, 43);

        var subtitle = MakeLabel(
            "Clinic overview   •   Dr. Kareem's Practice   •   " +
            DateTime.Now.ToString("dddd, dd MMM yyyy"),
            10, TextMuted);

        subtitle.Location = new Point(10, 49);
        subtitle.Size = new Size(650, 27);

        var doctor = MakeLabel(
            "👨‍⚕  Dr. Kareem  |  Administrator",
            11, TextMain, true);

        doctor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        doctor.TextAlign = ContentAlignment.MiddleRight;
        doctor.Location = new Point(700, 18);
        doctor.Size = new Size(400, 42);

        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        header.Controls.Add(doctor);

        return header;
    }

    // METRIC CARDS

    private Control BuildMetricCards()
    {
        var row = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Page,
            Margin = new Padding(0, 0, 0, 12)
        };

        for (int i = 0; i < 4; i++)
        {
            row.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25));
        }

        row.Controls.Add(
            CreateMetricCard(
                "TODAY'S APPOINTMENTS",
                "5", "Scheduled for today",
                Blue, "▦", out _appointmentMetric), 0, 0);

        row.Controls.Add(
            CreateMetricCard(
                "ARRIVED PATIENTS",
                "1", "Checked in at reception",
                Teal, "●", out _arrivedMetric), 1, 0);

        row.Controls.Add(
            CreateMetricCard(
                "TODAY'S REVENUE",
                "$3,240", "Collected revenue (demo)",
                Orange, "$", out _revenueMetric), 2, 0);

        row.Controls.Add(
            CreateMetricCard(
                "TOTAL PATIENTS",
                "1,248", "Registered patients (demo)",
                Purple, "♥", out _patientMetric), 3, 0);

        return row;
    }

    private static Control CreateMetricCard(
        string title,
        string value,
        string description,
        Color accent,
        string icon,
        out Label valueLabel)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Surface,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(15)
        };

        card.Paint += (_, e) =>
        {
            using var pen = new Pen(accent, 2);
            e.Graphics.DrawLine(
                pen, 12, 2, card.Width - 12, 2);
        };

        var iconLabel = new Label
        {
            Text = icon,
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            ForeColor = accent,
            Location = new Point(15, 23),
            Size = new Size(53, 53),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var heading = MakeLabel(
            title, 8.5F, TextMuted, true);

        heading.Location = new Point(76, 15);
        heading.Size = new Size(230, 20);

        valueLabel = MakeLabel(
            value, 23, TextMain, true);

        valueLabel.Location = new Point(75, 35);
        valueLabel.Size = new Size(220, 35);

        var detail = MakeLabel(
            description, 8.5F, accent);

        detail.Location = new Point(16, 88);
        detail.Size = new Size(260, 20);

        card.Controls.Add(iconLabel);
        card.Controls.Add(heading);
        card.Controls.Add(valueLabel);
        card.Controls.Add(detail);

        return card;
    }

    // MIDDLE SECTION

    private Control BuildMiddleSection()
    {
        var row = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Page,
            Margin = new Padding(0, 0, 0, 12)
        };

        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56));

        row.Controls.Add(BuildRevenueCard(), 0, 0);
        row.Controls.Add(BuildAppointmentCard(), 1, 0);

        return row;
    }

    // REVENUE CHART

    private Control BuildRevenueCard()
    {
        var card = CardPanel();

        var title = MakeLabel(
            "▥  Weekly Revenue", 13, TextMain, true);

        title.Location = new Point(17, 12);
        title.Size = new Size(300, 30);

        var filter = MakeLabel(
            "THIS WEEK", 8.5F, Teal, true);

        filter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        filter.Location = new Point(330, 15);
        filter.Size = new Size(110, 25);
        filter.TextAlign = ContentAlignment.MiddleRight;

        var chart = new RevenueChartPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(5, 47, 5, 5)
        };

        card.Controls.Add(chart);
        card.Controls.Add(title);
        card.Controls.Add(filter);

        return card;
    }

    // APPOINTMENTS

    private Control BuildAppointmentCard()
    {
        var card = CardPanel();

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 55,
            BackColor = Surface
        };

        var title = MakeLabel(
            "▦  Today's Appointments", 12, TextMain, true);

        title.Location = new Point(15, 14);
        title.Size = new Size(250, 30);

        var addButton = new Button
        {
            Text = "+  New Appointment",
            Size = new Size(160, 36),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(330, 9),
            BackColor = Teal,
            ForeColor = Color.FromArgb(7, 29, 43),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        addButton.FlatAppearance.BorderSize = 0;
        addButton.Click += AddAppointment;

        header.Controls.Add(title);
        header.Controls.Add(addButton);

        ConfigureAppointmentGrid();

        card.Controls.Add(_appointmentGrid);
        card.Controls.Add(header);

        return card;
    }

    private void ConfigureAppointmentGrid()
    {
        _appointmentGrid.Dock = DockStyle.Fill;
        _appointmentGrid.BackgroundColor = Surface;
        _appointmentGrid.BorderStyle = BorderStyle.None;
        _appointmentGrid.CellBorderStyle =
            DataGridViewCellBorderStyle.SingleHorizontal;

        StyleGrid(_appointmentGrid);

        _appointmentGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Patient",
            HeaderText = "PATIENT",
            FillWeight = 25
        });

        _appointmentGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Treatment",
            HeaderText = "TREATMENT",
            FillWeight = 20
        });

        _appointmentGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Dentist",
            HeaderText = "DENTIST",
            FillWeight = 21
        });

        _appointmentGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Time",
            HeaderText = "TIME",
            FillWeight = 16
        });

        _appointmentGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Status",
            HeaderText = "STATUS",
            FillWeight = 18
        });
    }

    private void AddAppointment(object? sender, EventArgs e)
    {
        using var dialog = new AppointmentDialog(_appointments);

        if (dialog.ShowDialog(this) != DialogResult.OK ||
            dialog.Result == null)
        {
            return;
        }

        _appointments.Add(dialog.Result);

        AddAudit(
            $"Created appointment for {dialog.Result.Patient}",
            "SUCCESS");

        RefreshDashboard();
    }

    // BOTTOM SECTION

    private Control BuildBottomSection()
    {
        var row = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Page
        };

        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

        row.Controls.Add(BuildAuditCard(), 0, 0);
        row.Controls.Add(BuildInformationCard(), 1, 0);

        return row;
    }

    // AUDIT LOG

    private Control BuildAuditCard()
    {
        var card = CardPanel();

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 47,
            BackColor = Surface
        };

        var title = MakeLabel(
            "🛡  Clinic Activity Log", 12, TextMain, true);

        title.Location = new Point(13, 11);
        title.Size = new Size(240, 27);

        _auditSearch = new TextBox
        {
            PlaceholderText = "Search activity...",
            BackColor = SurfaceLight,
            ForeColor = TextMain,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 9),
            Width = 210,
            Height = 27,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        _auditSearch.Location = new Point(450, 9);
        _auditSearch.TextChanged += (_, _) =>
            PopulateAuditGrid(_auditSearch.Text);

        header.Controls.Add(title);
        header.Controls.Add(_auditSearch);

        ConfigureAuditGrid();

        card.Controls.Add(_auditGrid);
        card.Controls.Add(header);

        return card;
    }

    private void ConfigureAuditGrid()
    {
        _auditGrid.Dock = DockStyle.Fill;
        _auditGrid.BackgroundColor = Surface;
        _auditGrid.BorderStyle = BorderStyle.None;
        _auditGrid.CellBorderStyle =
            DataGridViewCellBorderStyle.SingleHorizontal;

        StyleGrid(_auditGrid);

        _auditGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Time",
            HeaderText = "TIME",
            FillWeight = 17
        });

        _auditGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "User",
            HeaderText = "USER",
            FillWeight = 18
        });

        _auditGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Role",
            HeaderText = "ROLE",
            FillWeight = 14
        });

        _auditGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Source",
            HeaderText = "IP ADDRESS",
            FillWeight = 19
        });

        _auditGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Action",
            HeaderText = "ACTIVITY",
            FillWeight = 32
        });
    }

    private static void StyleGrid(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle =
            DataGridViewHeaderBorderStyle.None;

        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = SurfaceLight,
            ForeColor = TextMain,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Padding = new Padding(5)
        };

        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Surface,
            ForeColor = TextMain,
            SelectionBackColor = Color.FromArgb(34, 83, 100),
            SelectionForeColor = TextMain,
            Font = new Font("Segoe UI", 8.5F),
            Padding = new Padding(5)
        };

        grid.AlternatingRowsDefaultCellStyle =
            new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(20, 41, 66),
                ForeColor = TextMain
            };

        grid.RowTemplate.Height = 32;
        grid.ColumnHeadersHeight = 36;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    // INFORMATION CARD

    private Control BuildInformationCard()
    {
        var card = CardPanel();

        var heading = MakeLabel(
            "Healthy Smiles...", 20, TextMain, true);

        heading.Location = new Point(20, 38);
        heading.Size = new Size(320, 36);

        var priority = MakeLabel(
            "Our Priority", 22, Teal, true);

        priority.Location = new Point(20, 78);
        priority.Size = new Size(300, 40);

        var description = MakeLabel(
            "Professional dental care\nfor a healthier tomorrow.",
            11, TextMuted);

        description.Location = new Point(20, 135);
        description.Size = new Size(300, 55);

        var tooth = new Label
        {
            Text = "🦷",
            Font = new Font("Segoe UI Emoji", 62),
            ForeColor = Teal,
            Location = new Point(230, 110),
            Size = new Size(130, 110),
            TextAlign = ContentAlignment.MiddleCenter
        };

        card.Controls.Add(heading);
        card.Controls.Add(priority);
        card.Controls.Add(description);
        card.Controls.Add(tooth);

        return card;
    }

    // REFRESH DATA

    private void RefreshDashboard()
    {
        var todayAppointments = _appointments
            .Where(a => a.When.Date == DateTime.Today)
            .OrderBy(a => a.When)
            .ToList();

        int arrived = todayAppointments.Count(
            a => a.Status == "Arrived");

        _appointmentMetric.Text = todayAppointments.Count.ToString();
        _arrivedMetric.Text = arrived.ToString();
        _revenueMetric.Text = "$" + DailyRevenue.ToString("N0");
        _patientMetric.Text = TotalPatients.ToString("N0");

        _appointmentGrid.Rows.Clear();

        foreach (var appointment in todayAppointments)
        {
            _appointmentGrid.Rows.Add(
                appointment.Patient,
                appointment.Treatment,
                appointment.Dentist,
                appointment.When.ToString("hh:mm tt"),
                appointment.Status);
        }

        PopulateAuditGrid(_auditSearch.Text);
    }

    private void AddAudit(string action, string status)
    {
        _auditEntries.Insert(
            0,
            new AuditEntry(
                DateTime.Now,
                "Dr. Kareem",
                "Admin",
                "Local workstation",
                action,
                status));
    }

    private void PopulateAuditGrid(string filter)
    {
        _auditGrid.Rows.Clear();

        foreach (var entry in _auditEntries.Where(e =>
            string.IsNullOrWhiteSpace(filter) ||
            $"{e.User} {e.Role} {e.Source} {e.Action} {e.Status}"
                .Contains(filter, StringComparison.OrdinalIgnoreCase)))
        {
            _auditGrid.Rows.Add(
                entry.Time.ToString("hh:mm tt"),
                entry.User,
                entry.Role,
                entry.Source,
                entry.Action);
        }
    }

    // HELPERS

    private static Label MakeLabel(
        string text,
        float size,
        Color color,
        bool bold = false)
    {
        return new Label
        {
            Text = text,
            ForeColor = color,
            Font = new Font(
                "Segoe UI",
                size,
                bold ? FontStyle.Bold : FontStyle.Regular),
            AutoSize = false
        };
    }

    private static Panel CardPanel()
    {
        return new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Surface,
            Margin = new Padding(0, 0, 10, 0),
            Padding = new Padding(0)
        };
    }
}

// APPOINTMENT MODEL

internal sealed record Appointment(
    string Patient,
    string Treatment,
    string Dentist,
    DateTime When,
    string Status);

// AUDIT MODEL

internal sealed record AuditEntry(
    DateTime Time,
    string User,
    string Role,
    string Source,
    string Action,
    string Status);

// NEW APPOINTMENT FORM

internal sealed class AppointmentDialog : Form
{
    private static readonly Color Background =
        Color.FromArgb(17, 35, 59);

    private static readonly Color Foreground =
        Color.FromArgb(240, 246, 255);

    private readonly IReadOnlyCollection<Appointment> _existing;

    private readonly TextBox _patientName = new();
    private readonly ComboBox _treatment = new();
    private readonly ComboBox _dentist = new();
    private readonly DateTimePicker _date = new();
    private readonly DateTimePicker _time = new();

    public Appointment? Result { get; private set; }

    public AppointmentDialog(
        IReadOnlyCollection<Appointment> existing)
    {
        _existing = existing;

        Text = "New Patient Appointment";
        Size = new Size(490, 510);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Background;
        ForeColor = Foreground;
        Font = new Font("Segoe UI", 10);

        BuildForm();
    }

    private void BuildForm()
    {
        var title = new Label
        {
            Text = "Create New Appointment",
            Font = new Font("Segoe UI", 17, FontStyle.Bold),
            ForeColor = Foreground,
            Location = new Point(25, 20),
            Size = new Size(400, 35)
        };

        Controls.Add(title);

        AddLabel("Patient Name", 25, 78);
        _patientName.Location = new Point(25, 105);
        _patientName.Size = new Size(420, 30);

        AddLabel("Treatment", 25, 150);

        _treatment.Items.AddRange(new object[]
        {
            "Cleaning",
            "Filling",
            "Checkup",
            "Braces",
            "Extraction",
            "Root Canal",
            "Whitening",
            "Implant"
        });

        _treatment.DropDownStyle = ComboBoxStyle.DropDownList;
        _treatment.Location = new Point(25, 177);
        _treatment.Size = new Size(420, 30);

        AddLabel("Dentist", 25, 220);

        _dentist.Items.AddRange(new object[]
        {
            "Dr. Kareem",
            "Dr. Nora",
            "Dr. Ahmed",
            "Dr. Sarah"
        });

        _dentist.DropDownStyle = ComboBoxStyle.DropDownList;
        _dentist.Location = new Point(25, 247);
        _dentist.Size = new Size(420, 30);

        AddLabel("Appointment Date", 25, 290);

        _date.Format = DateTimePickerFormat.Custom;
        _date.CustomFormat = "dd MMMM yyyy";
        _date.MinDate = DateTime.Today;
        _date.Location = new Point(25, 317);
        _date.Size = new Size(200, 30);

        AddLabel("Appointment Time", 245, 290);

        _time.Format = DateTimePickerFormat.Custom;
        _time.CustomFormat = "hh:mm tt";
        _time.ShowUpDown = true;
        _time.Value = DateTime.Today.AddHours(9);
        _time.Location = new Point(245, 317);
        _time.Size = new Size(200, 30);

        var saveButton = new Button
        {
            Text = "Save Appointment",
            Location = new Point(25, 385),
            Size = new Size(200, 43),
            BackColor = Color.FromArgb(0, 224, 190),
            ForeColor = Color.FromArgb(7, 29, 43),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.Click += SaveAppointment;

        var cancelButton = new Button
        {
            Text = "Cancel",
            Location = new Point(245, 385),
            Size = new Size(200, 43),
            BackColor = Color.FromArgb(36, 56, 79),
            ForeColor = Foreground,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };

        cancelButton.FlatAppearance.BorderSize = 0;
        cancelButton.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        Controls.Add(_patientName);
        Controls.Add(_treatment);
        Controls.Add(_dentist);
        Controls.Add(_date);
        Controls.Add(_time);
        Controls.Add(saveButton);
        Controls.Add(cancelButton);
    }

    private void AddLabel(string text, int x, int y)
    {
        Controls.Add(new Label
        {
            Text = text,
            ForeColor = Foreground,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Location = new Point(x, y),
            Size = new Size(200, 23)
        });
    }

    private void SaveAppointment(object? sender, EventArgs e)
    {
        string patient = _patientName.Text.Trim();

        if (string.IsNullOrWhiteSpace(patient))
        {
            MessageBox.Show(
                "Please enter the patient name.",
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            _patientName.Focus();
            return;
        }

        if (_treatment.SelectedItem == null ||
            _dentist.SelectedItem == null)
        {
            MessageBox.Show(
                "Please select a treatment and dentist.",
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        DateTime appointmentTime =
            _date.Value.Date + _time.Value.TimeOfDay;

        if (appointmentTime < DateTime.Now)
        {
            MessageBox.Show(
                "Please choose a future appointment time.",
                "Invalid Date",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        if (appointmentTime.Hour < 8 ||
            appointmentTime.Hour >= 18)
        {
            MessageBox.Show(
                "Clinic appointments are available from 08:00 AM to 06:00 PM.",
                "Outside Clinic Hours",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        string dentist = _dentist.SelectedItem.ToString()!;

        bool conflict = _existing.Any(a =>
            a.Dentist == dentist &&
            a.When.Date == appointmentTime.Date &&
            Math.Abs(
                (a.When - appointmentTime).TotalMinutes) < 30);

        if (conflict)
        {
            MessageBox.Show(
                "This dentist already has an appointment too close to this time.",
                "Scheduling Conflict",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        Result = new Appointment(
            patient,
            _treatment.SelectedItem.ToString()!,
            dentist,
            appointmentTime,
            "Scheduled");

        DialogResult = DialogResult.OK;
        Close();
    }
}

// CUSTOM REVENUE CHART

internal sealed class RevenueChartPanel : Panel
{
    private static readonly Color Muted =
        Color.FromArgb(158, 177, 201);

    private static readonly Color Grid =
        Color.FromArgb(43, 64, 89);

    private static readonly Color Teal =
        Color.FromArgb(0, 224, 190);

    private readonly decimal[] _revenue =
    {
        1800, 2200, 2500, 2100, 2800, 3240, 2900
    };

    private readonly string[] _days =
    {
        "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"
    };

    public RevenueChartPanel()
    {
        BackColor = Color.FromArgb(17, 35, 59);
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (Width < 160 || Height < 120)
            return;

        Graphics g = e.Graphics;

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint =
            System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        float left = 48;
        float right = Width - 18;
        float top = 15;
        float bottom = Height - 40;

        float chartWidth = right - left;
        float chartHeight = bottom - top;

        using var gridPen = new Pen(Grid, 1);
        using var textBrush = new SolidBrush(Muted);
        using var linePen = new Pen(Teal, 3);
        using var areaBrush = new SolidBrush(
            Color.FromArgb(35, Teal.R, Teal.G, Teal.B));
        using var dotBrush = new SolidBrush(Teal);
        using var font = new Font("Segoe UI", 8.5F);

        // GRID

        for (int i = 0; i <= 4; i++)
        {
            float y = top + chartHeight * i / 4;

            g.DrawLine(gridPen, left, y, right, y);

            int amount = 4000 - i * 1000;

            g.DrawString(
                amount == 0 ? "$0" : "$" + (amount / 1000) + "k",
                font,
                textBrush,
                2,
                y - 8);
        }

        // REVENUE POINTS

        PointF[] points = new PointF[_revenue.Length];

        float slot = chartWidth / _revenue.Length;

        for (int i = 0; i < _revenue.Length; i++)
        {
            float x = left + slot * (i + 0.5f);

            float y = bottom -
                chartHeight * (float)(_revenue[i] / 4000m);

            points[i] = new PointF(x, y);

            SizeF amountSize = g.MeasureString(
                "$" + _revenue[i].ToString("N0"),
                font);

            g.DrawString(
                "$" + _revenue[i].ToString("N0"),
                font,
                Brushes.White,
                x - amountSize.Width / 2,
                y - 23);

            SizeF daySize = g.MeasureString(_days[i], font);

            g.DrawString(
                _days[i],
                font,
                textBrush,
                x - daySize.Width / 2,
                bottom + 11);
        }

        // FILLED AREA

        using var area = new GraphicsPath();

        area.AddLine(
            points[0].X, bottom,
            points[0].X, points[0].Y);

        area.AddLines(points);

        area.AddLine(
            points[^1].X, points[^1].Y,
            points[^1].X, bottom);

        area.CloseFigure();

        g.FillPath(areaBrush, area);

        // LINE

        g.DrawLines(linePen, points);

        // DATA POINTS

        foreach (PointF point in points)
        {
            g.FillEllipse(
                dotBrush,
                point.X - 5,
                point.Y - 5,
                10,
                10);
        }
=======
        Application.Run(new Scheduling());
>>>>>>> 67f746b6ae705690530f326b95aad076e0c417dd
    }
}