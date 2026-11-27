using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation;

partial class CalendarForm
{
    private WeekCalendar calendar = null!;
    private ComboBox scope = null!, entity = null!;
    private CheckBox cancelled = null!;
    private Label summary = null!;
    private void InitializeComponent()
    {
        calendar = new WeekCalendar();
        scope = new ComboBox();
        entity = new ComboBox();
        cancelled = new CheckBox();
        summary = new Label();
        FlowLayoutPanel filters = new FlowLayoutPanel();
        Label title = new Label();
        SuspendLayout();
        title.Name = "lblTitreCalendar";
        title.Text = "Weekly calendar";
        title.Dock = DockStyle.Top;
        title.Height = 53;
        scope.DropDownStyle = ComboBoxStyle.DropDownList;
        scope.Items.AddRange(new object[] { "Whole academy", "Mentor", "Venue", "Discipline" });
        scope.Width = 150;
        scope.AccessibleName = "Show schedule for";
        entity.DropDownStyle = ComboBoxStyle.DropDownList;
        entity.Width = 190;
        entity.AccessibleName = "Calendar filter";
        cancelled.Text = "Show cancelled sessions";
        cancelled.AutoSize = true;
        cancelled.Margin = new Padding(10, 6, 3, 3);
        summary.AutoSize = true;
        summary.Margin = new Padding(16, 6, 0, 3);
        filters.Controls.Add(scope);
        filters.Controls.Add(entity);
        filters.Controls.Add(cancelled);
        filters.Controls.Add(summary);
        filters.Dock = DockStyle.Top;
        filters.AutoSize = true;
        filters.Padding = new Padding(0, 2, 0, 8);
        calendar.Dock = DockStyle.Fill;
        Controls.Add(calendar);
        Controls.Add(filters);
        Controls.Add(title);
        scope.SelectedIndexChanged += ChangeScope;
        entity.SelectedIndexChanged += ChangeFilter;
        cancelled.CheckedChanged += ChangeFilter;
        Load += OpenCalendar;
        Text = "Weekly calendar";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1050, 720);
        MinimumSize = new Size(820, 540);
        Padding = new Padding(16);
        ResumeLayout(false);
        PerformLayout();
    }
}
