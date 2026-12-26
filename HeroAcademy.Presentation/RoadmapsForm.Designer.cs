// Le concepteur de Visual Studio gère la mise en page et les événements.
// Les méthodes appelées par ces événements se trouvent dans RoadmapsForm.cs.

namespace HeroAcademy.Presentation;

partial class RoadmapsForm
{
    private Label lblTitreRoadmaps = null!;
    private Label lblSousMentor = null!;
    private ComboBox cmbMentor = null!;
    private DataGridView gridRoadmap = null!;
    private DataGridViewTextBoxColumn colDay = null!;
    private DataGridViewTextBoxColumn colStart = null!;
    private DataGridViewTextBoxColumn colEnd = null!;
    private DataGridViewTextBoxColumn colDiscipline = null!;
    private DataGridViewTextBoxColumn colVenue = null!;
    private Label lblSousStatus = null!;
    private Button btnExport = null!;
    private Button btnClose = null!;

    // Le constructeur appelle cette méthode pour créer et configurer les contrôles.
    private void InitializeComponent()
    {
        lblTitreRoadmaps = new Label();
        lblSousMentor = new Label();
        cmbMentor = new ComboBox();
        gridRoadmap = new DataGridView();
        colDay = new DataGridViewTextBoxColumn();
        colStart = new DataGridViewTextBoxColumn();
        colEnd = new DataGridViewTextBoxColumn();
        colDiscipline = new DataGridViewTextBoxColumn();
        colVenue = new DataGridViewTextBoxColumn();
        lblSousStatus = new Label();
        btnExport = new Button();
        btnClose = new Button();
        ((System.ComponentModel.ISupportInitialize)gridRoadmap).BeginInit();
        // Suspend les recalculs de disposition pendant la configuration des contrôles.
        SuspendLayout();
        lblTitreRoadmaps.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitreRoadmaps.Location = new Point(20, 16);
        lblTitreRoadmaps.Name = "lblTitreRoadmaps";
        lblTitreRoadmaps.Size = new Size(740, 48);
        lblTitreRoadmaps.TabIndex = 0;
        lblTitreRoadmaps.Text = "Mentor roadmaps";
        lblSousMentor.Location = new Point(20, 75);
        lblSousMentor.Name = "lblSousMentor";
        lblSousMentor.Size = new Size(75, 24);
        lblSousMentor.TabIndex = 1;
        lblSousMentor.Text = "&Mentor";
        lblSousMentor.TextAlign = ContentAlignment.MiddleLeft;
        cmbMentor.AccessibleName = "Mentor";
        cmbMentor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMentor.Enabled = false;
        cmbMentor.FormattingEnabled = true;
        cmbMentor.Location = new Point(100, 75);

        // La sélection d'un mentor change l'aperçu.
        cmbMentor.Name = "cmbMentor";
        cmbMentor.Size = new Size(306, 23);
        cmbMentor.TabIndex = 2;
        cmbMentor.SelectedIndexChanged += MentorChanged;
        gridRoadmap.AccessibleName = "Planned sessions for the selected mentor";
        gridRoadmap.AllowUserToAddRows = false;
        gridRoadmap.AllowUserToDeleteRows = false;
        gridRoadmap.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridRoadmap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridRoadmap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridRoadmap.Columns.AddRange(new DataGridViewColumn[] { colDay, colStart, colEnd, colDiscipline, colVenue });
        gridRoadmap.Location = new Point(20, 112);
        gridRoadmap.MultiSelect = false;
        gridRoadmap.Name = "gridRoadmap";
        gridRoadmap.ReadOnly = true;
        gridRoadmap.RowHeadersVisible = false;
        gridRoadmap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridRoadmap.Size = new Size(740, 315);
        gridRoadmap.TabIndex = 3;
        // DataPropertyName relie la colonne à une propriété de l'objet affiché.
        colDay.DataPropertyName = "DayText";
        colDay.FillWeight = 75F;
        colDay.HeaderText = "Day";
        colDay.Name = "colDay";
        colDay.ReadOnly = true;
        colDay.SortMode = DataGridViewColumnSortMode.NotSortable;
        colStart.DataPropertyName = "StartText";
        colStart.FillWeight = 50F;
        colStart.HeaderText = "Start";
        colStart.Name = "colStart";
        colStart.ReadOnly = true;
        colStart.SortMode = DataGridViewColumnSortMode.NotSortable;
        colEnd.DataPropertyName = "EndText";
        colEnd.FillWeight = 50F;
        colEnd.HeaderText = "End";
        colEnd.Name = "colEnd";
        colEnd.ReadOnly = true;
        colEnd.SortMode = DataGridViewColumnSortMode.NotSortable;
        colDiscipline.DataPropertyName = "DisciplineName";
        colDiscipline.FillWeight = 150F;
        colDiscipline.HeaderText = "Discipline";
        colDiscipline.Name = "colDiscipline";
        colDiscipline.ReadOnly = true;
        colDiscipline.SortMode = DataGridViewColumnSortMode.NotSortable;
        colVenue.DataPropertyName = "VenueName";
        colVenue.FillWeight = 150F;
        colVenue.HeaderText = "Venue";
        colVenue.Name = "colVenue";
        colVenue.ReadOnly = true;
        colVenue.SortMode = DataGridViewColumnSortMode.NotSortable;
        lblSousStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblSousStatus.Location = new Point(20, 432);
        lblSousStatus.Name = "lblSousStatus";
        lblSousStatus.Size = new Size(740, 26);
        lblSousStatus.TabIndex = 4;
        lblSousStatus.TextAlign = ContentAlignment.MiddleLeft;
        btnExport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnExport.Enabled = false;
        btnExport.Location = new Point(450, 470);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(198, 34);
        btnExport.TabIndex = 5;
        btnExport.Text = "&Export all CSVs…";
        btnExport.UseVisualStyleBackColor = true;
        // À droite de +=, on indique la méthode à appeler lors du clic.
        btnExport.Click += ExportClicked;
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.Location = new Point(660, 470);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(100, 34);
        btnClose.TabIndex = 6;
        btnClose.Text = "Close";
        btnClose.UseVisualStyleBackColor = true;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnClose;
        ClientSize = new Size(780, 524);
        Controls.Add(lblTitreRoadmaps);
        Controls.Add(lblSousMentor);
        Controls.Add(cmbMentor);
        Controls.Add(gridRoadmap);
        Controls.Add(lblSousStatus);
        Controls.Add(btnExport);
        Controls.Add(btnClose);
        MinimumSize = new Size(620, 420);
        Name = "RoadmapsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Mentor roadmaps";
        // WinForms appelle FormLoaded à la première ouverture de la fenêtre.
        Load += FormLoaded;
        ((System.ComponentModel.ISupportInitialize)gridRoadmap).EndInit();
        ResumeLayout(false);
    }
}
