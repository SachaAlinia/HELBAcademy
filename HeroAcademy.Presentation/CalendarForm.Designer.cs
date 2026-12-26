// Le concepteur de Visual Studio gère la mise en page et les événements.
// Les méthodes appelées par ces événements se trouvent dans CalendarForm.cs.

using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation;

partial class CalendarForm
{
    private WeekCalendar calendar = null!;
    private Label lblShow = null!;
    private ComboBox scope = null!;
    private ComboBox entity = null!;
    private CheckBox cancelled = null!;
    private Label summary = null!;
    private FlowLayoutPanel filters = null!;
    private Label lblTitreCalendar = null!;
    private Label lblSousDragHint = null!;

    // Le constructeur appelle cette méthode pour créer et configurer les contrôles.
    private void InitializeComponent()
    {
        calendar = new WeekCalendar();
        lblShow = new Label();
        scope = new ComboBox();
        entity = new ComboBox();
        cancelled = new CheckBox();
        summary = new Label();
        filters = new FlowLayoutPanel();
        lblTitreCalendar = new Label();
        lblSousDragHint = new Label();
        filters.SuspendLayout();
        // Suspend les recalculs de disposition pendant la configuration des contrôles.
        SuspendLayout();
        lblTitreCalendar.Name = "lblTitreCalendar";
        lblTitreCalendar.Text = "Weekly calendar";
        lblTitreCalendar.Dock = DockStyle.Top;
        lblTitreCalendar.Size = new Size(1148, 53);
        lblTitreCalendar.TabIndex = 0;
        lblShow.Name = "lblShow";
        lblShow.Text = "&Show:";
        lblShow.AutoSize = true;
        lblShow.Margin = new Padding(3, 6, 8, 3);
        lblShow.TabIndex = 0;

        // L'ordre des choix suit l'énumération CalendarScope.
        scope.Name = "scope";
        scope.DropDownStyle = ComboBoxStyle.DropDownList;
        scope.Items.AddRange(new object[] { "Whole academy", "Mentor", "Venue", "Discipline" });
        scope.Size = new Size(150, 23);
        scope.AccessibleName = "Show schedule for";
        scope.TabIndex = 1;
        scope.SelectedIndexChanged += ChangeScope;
        entity.Name = "entity";
        entity.DropDownStyle = ComboBoxStyle.DropDownList;
        entity.Enabled = false;
        entity.Size = new Size(225, 23);
        entity.AccessibleName = "Calendar filter";
        entity.TabIndex = 2;
        entity.SelectedIndexChanged += ChangeFilter;
        cancelled.Name = "cancelled";
        cancelled.Text = "Show cancelled sessions";
        cancelled.AutoSize = true;
        cancelled.Margin = new Padding(10, 6, 3, 3);
        cancelled.TabIndex = 3;
        cancelled.CheckedChanged += ChangeFilter;
        summary.Name = "summary";
        summary.AutoSize = true;
        summary.Margin = new Padding(16, 6, 0, 3);
        summary.TabIndex = 4;
        filters.Name = "filters";
        filters.Controls.Add(lblShow);
        filters.Controls.Add(scope);
        filters.Controls.Add(entity);
        filters.Controls.Add(cancelled);
        filters.Controls.Add(summary);
        filters.Dock = DockStyle.Top;
        filters.AutoSize = true;
        filters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        filters.Padding = new Padding(0, 2, 0, 8);
        filters.TabIndex = 1;
        lblSousDragHint.Name = "lblSousDragHint";
        lblSousDragHint.Text = "Drag a planned session to move it to another time or day.";
        lblSousDragHint.Dock = DockStyle.Top;
        lblSousDragHint.Size = new Size(1148, 24);
        lblSousDragHint.TabIndex = 2;

        // Le calendrier remplit l'espace libre sous les filtres.
        calendar.Name = "calendar";
        calendar.Dock = DockStyle.Fill;
        calendar.AccessibleName = "Weekly training schedule";
        calendar.TabIndex = 3;
        calendar.TabStop = false;
        Controls.Add(calendar);
        Controls.Add(lblSousDragHint);
        Controls.Add(filters);
        Controls.Add(lblTitreCalendar);
        Name = "CalendarForm";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        // WinForms appelle OpenCalendar à la première ouverture de la fenêtre.
        Load += OpenCalendar;
        Text = "Weekly calendar";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1180, 720);
        MinimumSize = new Size(820, 540);
        Padding = new Padding(16);
        filters.ResumeLayout(false);
        filters.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
