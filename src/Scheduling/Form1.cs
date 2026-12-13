using System.ComponentModel;

namespace DentalClinicSystem;

public enum AppointmentPriority { Emergency, HighPriority, Normal, FollowUp }
public enum AppointmentStatus { Scheduled, Completed, Cancelled }

public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Notes { get; set; } = "";
}

public class Dentist
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Specialty { get; set; } = "";
    public string WorkingDays { get; set; } = "Monday-Friday";
    public TimeSpan StartTime { get; set; } = new(8, 0, 0);
    public TimeSpan EndTime { get; set; } = new(17, 0, 0);
    public bool Available { get; set; } = true;
}

public class Appointment
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int DentistId { get; set; }
    public string TreatmentType { get; set; } = "";
    public DateTime Date { get; set; } = DateTime.Today;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public AppointmentPriority Priority { get; set; }
    public AppointmentStatus Status { get; set; }
    public string Notes { get; set; } = "";
}

public class ConflictRecord
{
    public DateTime DetectedAt { get; set; }
    public string Description { get; set; } = "";
}

public class InMemoryStore
{
    public BindingList<Patient> Patients { get; } = new();
    public BindingList<Dentist> Dentists { get; } = new();
    public BindingList<Appointment> Appointments { get; } = new();
    public BindingList<ConflictRecord> Conflicts { get; } = new();
}

public static class SchedulingService
{
    public static bool Validate(InMemoryStore store, Appointment candidate, Appointment? ignore, out string error)
    {
        if (candidate.PatientId <= 0) { error = "Select a patient."; return false; }
        if (candidate.DentistId <= 0) { error = "Select a dentist."; return false; }
        if (candidate.EndTime <= candidate.StartTime) { error = "End time must be later than start time."; return false; }

        Dentist? dentist = store.Dentists.FirstOrDefault(d => d.Id == candidate.DentistId);
        if (dentist is null) { error = "The selected dentist does not exist."; return false; }
        if (!dentist.Available) { error = $"{dentist.FullName} is currently unavailable."; return false; }
        if (candidate.StartTime < dentist.StartTime || candidate.EndTime > dentist.EndTime)
        {
            error = $"The appointment must be between {dentist.StartTime:hh\\:mm} and {dentist.EndTime:hh\\:mm}.";
            return false;
        }

        Appointment? conflict = store.Appointments.FirstOrDefault(existing =>
            existing.Id != ignore?.Id &&
            existing.Status != AppointmentStatus.Cancelled &&
            existing.DentistId == candidate.DentistId &&
            existing.Date.Date == candidate.Date.Date &&
            candidate.StartTime < existing.EndTime &&
            candidate.EndTime > existing.StartTime);

        if (conflict is not null)
        {
            error = $"Scheduling conflict: dentist already has appointment #{conflict.Id} from {conflict.StartTime:hh\\:mm} to {conflict.EndTime:hh\\:mm}.";
            store.Conflicts.Add(new ConflictRecord { DetectedAt = DateTime.Now, Description = error });
            return false;
        }

        error = "";
        return true;
    }
}

public partial class Form1 : Form
{
    private readonly InMemoryStore store = new();
    private readonly TabControl tabs = new() { Dock = DockStyle.Fill };
    private readonly DataGridView appointmentsGrid = Grid();
    private readonly DataGridView searchGrid = Grid();
    private readonly DataGridView scheduleGrid = Grid();
    private readonly DateTimePicker scheduleDate = new() { Format = DateTimePickerFormat.Short };
    private readonly ComboBox scheduleDentist = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    public Form1()
    {
        Text = "Dental Clinic - Scheduling (Test Mode)";
        MinimumSize = new Size(1100, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9F);
        BackColor = Color.FromArgb(245, 249, 252);

        SeedData();
        CreateUi();
        RefreshAll();
    }

    private void CreateUi()
    {
        tabs.TabPages.Add(CreateAppointmentsPage());
        tabs.TabPages.Add(CreateSchedulePage());
        tabs.TabPages.Add(CreateSearchPage());
        tabs.TabPages.Add(CreateConflictPage());
        Controls.Add(tabs);
    }

    private static DataGridView Grid() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None
    };

    private static TabPage Page(string title) => new(title) { BackColor = Color.White, Padding = new Padding(8) };

    private static Button Button(string text, EventHandler action)
    {
        Button button = new()
        {
            Text = text,
            Width = 150,
            Height = 34,
            BackColor = Color.FromArgb(44, 98, 168),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += action;
        return button;
    }

    private static Panel ButtonPanel(params Button[] buttons)
    {
        Panel panel = new() { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(230, 240, 248) };
        int x = 8;
        foreach (Button button in buttons)
        {
            button.Location = new Point(x, 8);
            panel.Controls.Add(button);
            x += 158;
        }
        return panel;
    }

    private TabPage CreateAppointmentsPage()
    {
        TabPage page = Page("Appointments");
        page.Controls.Add(appointmentsGrid);
        page.Controls.Add(ButtonPanel(
            Button("New Appointment", (_, _) => ShowAppointmentEditor(null)),
            Button("Edit Appointment", (_, _) => EditAppointment()),
            Button("Cancel", (_, _) => CancelAppointment()),
            Button("Delete", (_, _) => DeleteAppointment()),
            Button("Refresh", (_, _) => RefreshAll())));
        return page;
    }

    private TabPage CreateSchedulePage()
    {
        TabPage page = Page("Daily Schedule");
        Panel top = new() { Dock = DockStyle.Top, Height = 55, Padding = new Padding(10) };

        Label dateLabel = new() { Text = "Date:", Location = new Point(10, 16), AutoSize = true };
        scheduleDate.Location = new Point(55, 12);
        scheduleDate.Width = 150;
        scheduleDate.ValueChanged += (_, _) => RefreshSchedule();
        Label dentistLabel = new() { Text = "Dentist:", Location = new Point(220, 16), AutoSize = true };
        scheduleDentist.Location = new Point(280, 12);
        scheduleDentist.Width = 220;
        scheduleDentist.SelectedIndexChanged += (_, _) => RefreshSchedule();

        top.Controls.AddRange(new Control[] { dateLabel, scheduleDate, dentistLabel, scheduleDentist });
        page.Controls.Add(scheduleGrid);
        page.Controls.Add(top);
        return page;
    }

    private TabPage CreateSearchPage()
    {
        TabPage page = Page("Patient Search");
        TextBox search = new() { Dock = DockStyle.Top };
        search.TextChanged += (_, _) => RefreshSearch(search.Text);
        page.Controls.Add(searchGrid);
        page.Controls.Add(search);
        return page;
    }

    private TabPage CreateConflictPage()
    {
        TabPage page = Page("Conflict Log");
        DataGridView grid = Grid();
        grid.DataSource = store.Conflicts;
        page.Controls.Add(grid);
        return page;
    }

    private void SeedData()
    {
        for (int i = 1; i <= 12; i++)
            store.Patients.Add(new Patient { Id = i, FullName = $"Test Patient {i}", PhoneNumber = $"0750-{100000 + i}", Notes = "Fictional test patient" });

        store.Dentists.Add(new Dentist { Id = 1, FullName = "Dr. Test Hale", Specialty = "General Dentistry" });
        store.Dentists.Add(new Dentist { Id = 2, FullName = "Dr. Test Roj", Specialty = "Orthodontics", StartTime = new(9, 0, 0), EndTime = new(18, 0, 0) });
        store.Dentists.Add(new Dentist { Id = 3, FullName = "Dr. Test Dana", Specialty = "Oral Surgery" });

        DateTime today = DateTime.Today;
        store.Appointments.Add(new Appointment { Id = 1, PatientId = 1, DentistId = 1, TreatmentType = "Dental Cleaning", Date = today, StartTime = new(9, 0, 0), EndTime = new(9, 45, 0), Priority = AppointmentPriority.Normal, Status = AppointmentStatus.Scheduled });
        store.Appointments.Add(new Appointment { Id = 2, PatientId = 2, DentistId = 2, TreatmentType = "Root Canal", Date = today, StartTime = new(10, 0, 0), EndTime = new(11, 30, 0), Priority = AppointmentPriority.HighPriority, Status = AppointmentStatus.Scheduled });
        store.Appointments.Add(new Appointment { Id = 3, PatientId = 3, DentistId = 3, TreatmentType = "Emergency Extraction", Date = today, StartTime = new(11, 0, 0), EndTime = new(11, 30, 0), Priority = AppointmentPriority.Emergency, Status = AppointmentStatus.Scheduled });
    }

    private void RefreshAll()
    {
        appointmentsGrid.DataSource = store.Appointments.Select(AppointmentRow).ToList();
        scheduleDentist.DataSource = store.Dentists.ToList();
        scheduleDentist.DisplayMember = "FullName";
        scheduleDentist.ValueMember = "Id";
        RefreshSchedule();
        RefreshSearch("");
    }

    private object AppointmentRow(Appointment a) => new
    {
        a.Id,
        Patient = PatientName(a.PatientId),
        Dentist = DentistName(a.DentistId),
        a.TreatmentType,
        Date = a.Date.ToString("yyyy-MM-dd"),
        Start = a.StartTime.ToString(@"hh\:mm"),
        End = a.EndTime.ToString(@"hh\:mm"),
        Priority = a.Priority.ToString(),
        Status = a.Status.ToString()
    };

    private void RefreshSchedule()
    {
        int? dentistId = scheduleDentist.SelectedValue as int?;
        scheduleGrid.DataSource = store.Appointments
            .Where(a => a.Date.Date == scheduleDate.Value.Date)
            .Where(a => dentistId is null || a.DentistId == dentistId)
            .Select(AppointmentRow)
            .ToList();
    }

    private void RefreshSearch(string term)
    {
        searchGrid.DataSource = store.Appointments
            .Where(a => term.Length == 0 || PatientName(a.PatientId).Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(AppointmentRow)
            .ToList();
    }

    private string PatientName(int id) => store.Patients.FirstOrDefault(p => p.Id == id)?.FullName ?? "Unknown";
    private string DentistName(int id) => store.Dentists.FirstOrDefault(d => d.Id == id)?.FullName ?? "Unknown";

    private void ShowAppointmentEditor(Appointment? existing)
    {
        using Form editor = Dialog(existing is null ? "New Appointment" : "Edit Appointment", 520, 520);
        ComboBox patients = EditableCombo(editor, "Patient:", 150, 20, store.Patients.ToList(), "FullName", "Id", existing?.PatientId);
        ComboBox dentists = EditableCombo(editor, "Dentist:", 150, 65, store.Dentists.ToList(), "FullName", "Id", existing?.DentistId);
        ComboBox treatments = new() { Location = new Point(150, 110), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
        treatments.Items.AddRange(new object[] { "Dental Cleaning", "Root Canal", "Tooth Extraction", "Filling", "Dental Check-up", "Orthodontic Consultation", "Emergency Treatment" });
        editor.Controls.Add(new Label { Text = "Treatment:", Location = new Point(20, 115), AutoSize = true });
        if (existing is null) treatments.SelectedIndex = 0; else treatments.SelectedItem = existing.TreatmentType;

        DateTimePicker date = new() { Location = new Point(150, 155), Width = 300, Format = DateTimePickerFormat.Short, Value = existing?.Date ?? DateTime.Today };
        editor.Controls.AddRange(new Control[] { new Label { Text = "Date:", Location = new Point(20, 160), AutoSize = true }, date });
        NumericUpDown startHour = Number(editor, "Start Hour:", 150, 200, 0, 23, existing?.StartTime.Hours ?? 9);
        NumericUpDown startMinute = Number(editor, "Minute:", 270, 200, 0, 59, existing?.StartTime.Minutes ?? 0);
        startMinute.Increment = 15;
        NumericUpDown duration = Number(editor, "Duration (min):", 150, 245, 15, 240, existing is null ? 30 : (decimal)(existing.EndTime - existing.StartTime).TotalMinutes);
        ComboBox priority = new() { Location = new Point(150, 290), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
        priority.Items.AddRange(Enum.GetNames<AppointmentPriority>());
        priority.SelectedItem = (existing?.Priority ?? AppointmentPriority.Normal).ToString();
        editor.Controls.AddRange(new Control[] { new Label { Text = "Priority:", Location = new Point(20, 295), AutoSize = true }, priority });
        TextBox notes = Input(editor, "Notes:", 150, 335, existing?.Notes ?? "");
        notes.Multiline = true;
        notes.Height = 70;
        SaveButton(editor, "Save Appointment", 280, 430);

        if (editor.ShowDialog(this) != DialogResult.OK) return;

        string patientName = patients.Text.Trim();
        string dentistName = dentists.Text.Trim();
        if (patientName.Length == 0)
        {
            MessageBox.Show("Enter a patient name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (dentistName.Length == 0)
        {
            MessageBox.Show("Enter a dentist name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Patient? patient = store.Patients.FirstOrDefault(p =>
            p.FullName.Equals(patientName, StringComparison.OrdinalIgnoreCase));
        if (patient is null)
        {
            patient = new Patient
            {
                Id = NextId(store.Patients.Select(p => p.Id)),
                FullName = patientName,
                PhoneNumber = "",
                Notes = ""
            };
        }

        Dentist? dentist = store.Dentists.FirstOrDefault(d =>
            d.FullName.Equals(dentistName, StringComparison.OrdinalIgnoreCase));
        bool addedDentist = dentist is null;
        if (dentist is null)
        {
            dentist = new Dentist
            {
                Id = NextId(store.Dentists.Select(d => d.Id)),
                FullName = dentistName,
                Specialty = "General Dentistry"
            };
            store.Dentists.Add(dentist);
        }

        Appointment candidate = new()
        {
            Id = existing?.Id ?? NextId(store.Appointments.Select(a => a.Id)),
            PatientId = patient.Id,
            DentistId = dentist.Id,
            TreatmentType = treatments.SelectedItem?.ToString() ?? "",
            Date = date.Value.Date,
            StartTime = new TimeSpan((int)startHour.Value, (int)startMinute.Value, 0),
            EndTime = new TimeSpan((int)startHour.Value, (int)startMinute.Value, 0).Add(TimeSpan.FromMinutes((double)duration.Value)),
            Priority = Enum.Parse<AppointmentPriority>(priority.SelectedItem?.ToString() ?? "Normal"),
            Status = existing?.Status ?? AppointmentStatus.Scheduled,
            Notes = notes.Text.Trim()
        };

        if (!SchedulingService.Validate(store, candidate, existing, out string error))
        {
            if (addedDentist) store.Dentists.Remove(dentist);
            MessageBox.Show(error, "Scheduling Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!store.Patients.Contains(patient)) store.Patients.Add(patient);
        if (existing is null) store.Appointments.Add(candidate);
        else store.Appointments[store.Appointments.IndexOf(existing)] = candidate;
        RefreshAll();
        MessageBox.Show("Appointment saved successfully.", "Success");
    }

    private void EditAppointment()
    {
        Appointment? appointment = SelectedAppointment();
        if (appointment is not null) ShowAppointmentEditor(appointment);
    }

    private void CancelAppointment()
    {
        Appointment? appointment = SelectedAppointment();
        if (appointment is null) return;
        if (appointment.Status == AppointmentStatus.Cancelled) { MessageBox.Show("This appointment is already cancelled."); return; }
        if (MessageBox.Show("Cancel this appointment?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            appointment.Status = AppointmentStatus.Cancelled;
            RefreshAll();
        }
    }

    private void DeleteAppointment()
    {
        Appointment? appointment = SelectedAppointment();
        if (appointment is not null && ConfirmDelete($"appointment #{appointment.Id}"))
        {
            store.Appointments.Remove(appointment);
            RefreshAll();
        }
    }

    private Appointment? SelectedAppointment()
    {
        if (appointmentsGrid.CurrentRow is null) { MessageBox.Show("Select an appointment first."); return null; }
        object? id = appointmentsGrid.CurrentRow.Cells["Id"].Value;
        return id is int appointmentId ? store.Appointments.FirstOrDefault(a => a.Id == appointmentId) : null;
    }

    private static Form Dialog(string title, int width, int height) => new()
    {
        Text = title,
        Size = new Size(width, height),
        StartPosition = FormStartPosition.CenterParent,
        FormBorderStyle = FormBorderStyle.FixedDialog,
        MaximizeBox = false,
        MinimizeBox = false
    };

    private static TextBox Input(Form form, string label, int x, int y, string value)
    {
        form.Controls.Add(new Label { Text = label, Location = new Point(20, y + 5), AutoSize = true });
        TextBox input = new() { Location = new Point(x, y), Width = 260, Text = value };
        form.Controls.Add(input);
        return input;
    }

    private static NumericUpDown Number(Form form, string label, int x, int y, decimal minimum, decimal maximum, decimal value)
    {
        form.Controls.Add(new Label { Text = label, Location = new Point(20, y + 5), AutoSize = true });
        NumericUpDown input = new() { Location = new Point(x, y), Width = 100, Minimum = minimum, Maximum = maximum, Value = value };
        form.Controls.Add(input);
        return input;
    }

    private static ComboBox Combo(Form form, string label, int x, int y, object dataSource, string display, string value, int? selected)
    {
        form.Controls.Add(new Label { Text = label, Location = new Point(20, y + 5), AutoSize = true });
        ComboBox combo = new() { Location = new Point(x, y), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = dataSource, DisplayMember = display, ValueMember = value };
        if (selected is not null) combo.SelectedValue = selected;
        form.Controls.Add(combo);
        return combo;
    }

    private static ComboBox EditableCombo(Form form, string label, int x, int y, object dataSource, string display, string value, int? selected)
    {
        form.Controls.Add(new Label { Text = label, Location = new Point(20, y + 5), AutoSize = true });
        ComboBox combo = new() { Location = new Point(x, y), Width = 300, DropDownStyle = ComboBoxStyle.DropDown, DataSource = dataSource, DisplayMember = display, ValueMember = value, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
        if (selected is not null) combo.SelectedValue = selected;
        form.Controls.Add(combo);
        return combo;
    }

    private static Button SaveButton(Form form, string text, int x, int y)
    {
        Button button = new() { Text = text, Location = new Point(x, y), Width = 170, DialogResult = DialogResult.OK };
        form.Controls.Add(button);
        form.AcceptButton = button;
        return button;
    }

    private static int NextId(IEnumerable<int> ids)
    {
        List<int> values = ids.ToList();
        return values.Count == 0 ? 1 : values.Max() + 1;
    }

    private static bool ConfirmDelete(string description)
    {
        return MessageBox.Show($"Delete {description}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
    }
}
