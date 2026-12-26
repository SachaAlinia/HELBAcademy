// Le concepteur de Visual Studio gère la mise en page et les événements.
// Les méthodes appelées par ces événements se trouvent dans DisciplinesForm.cs.

#nullable disable

namespace HeroAcademy.Presentation;

partial class DisciplinesForm
{
    private System.ComponentModel.IContainer components;
    private Label lblTitre;
    private Label lblSousSearch;
    private TextBox txtSearch;
    private DataGridView grid;
    private GroupBox grpDetails;
    private Button btnNew;
    private Button btnSave;
    private Button btnDelete;
    private Controls.Gauge gauge;
    private ComboBox cmbFilter;
    private Label lblSousFilter;
    private Label lbltxtName;
    private TextBox txtName;
    private Label lblcmbClass;
    private ComboBox cmbClass;
    private Label lblnumApprentices;
    private NumericUpDown numApprentices;
    private Label lblcmbVenue;
    private ComboBox cmbVenue;
    private Label lblnumHours;
    private NumericUpDown numHours;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colClassText;
    private DataGridViewTextBoxColumn colApprentices;
    private DataGridViewTextBoxColumn colRequiredVenueText;
    private DataGridViewTextBoxColumn colHoursPerWeek;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    // Le constructeur appelle cette méthode pour créer et configurer les contrôles.
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblTitre = new Label();
        lblSousSearch = new Label();
        txtSearch = new TextBox();
        grid = new DataGridView();
        grpDetails = new GroupBox();
        btnNew = new Button();
        btnSave = new Button();
        btnDelete = new Button();
        gauge = new Controls.Gauge();
        cmbFilter = new ComboBox();
        lblSousFilter = new Label();
        lbltxtName = new Label();
        txtName = new TextBox();
        lblcmbClass = new Label();
        cmbClass = new ComboBox();
        lblnumApprentices = new Label();
        numApprentices = new NumericUpDown();
        lblcmbVenue = new Label();
        cmbVenue = new ComboBox();
        lblnumHours = new Label();
        numHours = new NumericUpDown();
        colName = new DataGridViewTextBoxColumn();
        colClassText = new DataGridViewTextBoxColumn();
        colApprentices = new DataGridViewTextBoxColumn();
        colRequiredVenueText = new DataGridViewTextBoxColumn();
        colHoursPerWeek = new DataGridViewTextBoxColumn();
        // Suspend les recalculs de disposition pendant la configuration des contrôles.
        SuspendLayout();
        grpDetails.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numApprentices).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numHours).BeginInit();
        lblTitre.Name = "lblTitre";
        lblTitre.TabIndex = 0;
        lblTitre.Text = "Disciplines taught";
        lblTitre.Location = new Point(16, 5);
        lblTitre.Size = new Size(570, 42);
        lblSousSearch.Name = "lblSousSearch";
        lblSousSearch.TabIndex = 3;
        lblSousSearch.Text = "Search";
        lblSousSearch.Location = new Point(345, 56);
        lblSousSearch.Size = new Size(56, 25);
        lblSousSearch.TextAlign = ContentAlignment.MiddleLeft;
        txtSearch.Name = "txtSearch";
        txtSearch.TabIndex = 4;
        txtSearch.AccessibleName = "Search";
        txtSearch.Location = new Point(402, 54);
        txtSearch.Size = new Size(237, 27);
        txtSearch.TextChanged += FilterChanged;

        // La sélection d'une discipline remplit la fiche.
        grid.Name = "grid";
        grid.TabIndex = 5;
        grid.Location = new Point(16, 91);
        grid.Size = new Size(638, 334);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.ReadOnly = true;
        grid.StandardTab = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersHeight = 32;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 30;
        grid.SelectionChanged += GridSelectionChanged;
        grid.CellFormatting += GridCellFormatting;

        // La fiche contient les valeurs à enregistrer et la jauge des heures planifiées.
        grpDetails.Name = "grpDetails";
        grpDetails.TabIndex = 6;
        grpDetails.Text = "Discipline details";
        grpDetails.Location = new Point(673, 91);
        grpDetails.Size = new Size(351, 299);
        grpDetails.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        gauge.Name = "gauge";
        gauge.TabIndex = 13;
        gauge.TabStop = false;
        gauge.Caption = "Planned hours";
        gauge.Location = new Point(15, 21);
        gauge.Size = new Size(321, 42);
        btnNew.Name = "btnNew";
        btnNew.TabIndex = 10;
        btnNew.Text = "New";
        btnNew.Location = new Point(15, 252);
        btnNew.Size = new Size(101, 32);
        // À droite de +=, on indique la méthode à appeler lors du clic.
        btnNew.Click += NewClicked;
        btnSave.Name = "btnSave";
        btnSave.TabIndex = 11;
        btnSave.Text = "Save";
        btnSave.Location = new Point(125, 252);
        btnSave.Size = new Size(101, 32);
        btnSave.Click += SaveClicked;
        btnDelete.Name = "btnDelete";
        btnDelete.TabIndex = 12;
        btnDelete.Enabled = false;
        btnDelete.Text = "Delete";
        btnDelete.Location = new Point(235, 252);
        btnDelete.Size = new Size(101, 32);
        btnDelete.Click += DeleteClicked;
        grpDetails.Controls.Add(gauge);
        grpDetails.Controls.Add(btnNew);
        grpDetails.Controls.Add(btnSave);
        grpDetails.Controls.Add(btnDelete);
        lbltxtName.Name = "lbltxtName";
        lbltxtName.TabIndex = 0;
        lbltxtName.Text = "Name";
        lbltxtName.Location = new Point(15, 80);
        lbltxtName.Size = new Size(104, 26);
        lbltxtName.TextAlign = ContentAlignment.MiddleLeft;
        txtName.Name = "txtName";
        txtName.Location = new Point(128, 80);
        txtName.Size = new Size(208, 26);
        txtName.TabIndex = 1;
        grpDetails.Controls.Add(lbltxtName);
        grpDetails.Controls.Add(txtName);
        lblcmbClass.Name = "lblcmbClass";
        lblcmbClass.TabIndex = 2;
        lblcmbClass.Text = "Hero class";
        lblcmbClass.Location = new Point(15, 112);
        lblcmbClass.Size = new Size(104, 26);
        lblcmbClass.TextAlign = ContentAlignment.MiddleLeft;
        cmbClass.Name = "cmbClass";
        cmbClass.Location = new Point(128, 112);
        cmbClass.Size = new Size(208, 26);
        cmbClass.TabIndex = 3;
        cmbClass.DropDownStyle = ComboBoxStyle.DropDownList;
        grpDetails.Controls.Add(lblcmbClass);
        grpDetails.Controls.Add(cmbClass);
        lblnumApprentices.Name = "lblnumApprentices";
        lblnumApprentices.TabIndex = 4;
        lblnumApprentices.Text = "Apprentices";
        lblnumApprentices.Location = new Point(15, 144);
        lblnumApprentices.Size = new Size(104, 26);
        lblnumApprentices.TextAlign = ContentAlignment.MiddleLeft;
        numApprentices.Name = "numApprentices";
        numApprentices.Location = new Point(128, 144);
        numApprentices.Size = new Size(112, 26);
        numApprentices.TabIndex = 5;
        numApprentices.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numApprentices.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
        numApprentices.DecimalPlaces = 0;
        numApprentices.Value = new decimal(new int[] { 1, 0, 0, 0 });
        grpDetails.Controls.Add(lblnumApprentices);
        grpDetails.Controls.Add(numApprentices);
        lblcmbVenue.Name = "lblcmbVenue";
        lblcmbVenue.TabIndex = 6;
        lblcmbVenue.Text = "Required venue";
        lblcmbVenue.Location = new Point(15, 176);
        lblcmbVenue.Size = new Size(104, 26);
        lblcmbVenue.TextAlign = ContentAlignment.MiddleLeft;
        cmbVenue.Name = "cmbVenue";
        cmbVenue.Location = new Point(128, 176);
        cmbVenue.Size = new Size(208, 26);
        cmbVenue.TabIndex = 7;
        cmbVenue.DropDownStyle = ComboBoxStyle.DropDownList;
        grpDetails.Controls.Add(lblcmbVenue);
        grpDetails.Controls.Add(cmbVenue);
        lblnumHours.Name = "lblnumHours";
        lblnumHours.TabIndex = 8;
        lblnumHours.Text = "Hours / week";
        lblnumHours.Location = new Point(15, 208);
        lblnumHours.Size = new Size(104, 26);
        lblnumHours.TextAlign = ContentAlignment.MiddleLeft;
        numHours.Name = "numHours";
        numHours.Location = new Point(128, 208);
        numHours.Size = new Size(112, 26);
        numHours.TabIndex = 9;
        numHours.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
        numHours.Maximum = new decimal(new int[] { -1, -1, -1, 0 });
        numHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        numHours.DecimalPlaces = 1;
        numHours.Value = new decimal(new int[] { 1, 0, 0, 0 });
        numHours.ValueChanged += WeeklyHoursChanged;
        grpDetails.Controls.Add(lblnumHours);
        grpDetails.Controls.Add(numHours);

        // Les colonnes reprennent les propriétés de Discipline, y compris les libellés calculés.
        colName.Name = "colName";
        colName.HeaderText = "Name";
        // DataPropertyName relie la colonne à une propriété de l'objet affiché.
        colName.DataPropertyName = "Name";
        colName.FillWeight = 175;
        colClassText.Name = "colClassText";
        colClassText.HeaderText = "Class";
        colClassText.DataPropertyName = "ClassText";
        colClassText.FillWeight = 81;
        colApprentices.Name = "colApprentices";
        colApprentices.HeaderText = "Apprentices";
        colApprentices.DataPropertyName = "Apprentices";
        colApprentices.FillWeight = 81;
        colRequiredVenueText.Name = "colRequiredVenueText";
        colRequiredVenueText.HeaderText = "Required venue";
        colRequiredVenueText.DataPropertyName = "RequiredVenueText";
        colRequiredVenueText.FillWeight = 110;
        colHoursPerWeek.Name = "colHoursPerWeek";
        colHoursPerWeek.HeaderText = "Hours / wk";
        colHoursPerWeek.DataPropertyName = "HoursPerWeek";
        colHoursPerWeek.FillWeight = 84;
        grid.Columns.AddRange(new DataGridViewColumn[]
        {
            colName,
            colClassText,
            colApprentices,
            colRequiredVenueText,
            colHoursPerWeek,
        });
        lblSousFilter.Name = "lblSousFilter";
        lblSousFilter.Text = "Required venue";
        lblSousFilter.TabIndex = 1;
        lblSousFilter.TextAlign = ContentAlignment.MiddleLeft;
        lblSousFilter.Location = new Point(16, 56);
        lblSousFilter.Size = new Size(112, 25);
        cmbFilter.Name = "cmbFilter";
        cmbFilter.TabIndex = 2;
        cmbFilter.AccessibleName = "Filter by required venue type";
        cmbFilter.Location = new Point(131, 54);
        cmbFilter.Size = new Size(185, 26);
        cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilter.SelectedIndexChanged += FilterChanged;
        Controls.Add(lblSousFilter);
        Controls.Add(cmbFilter);
        Controls.Add(lblTitre);
        Controls.Add(lblSousSearch);
        Controls.Add(txtSearch);
        Controls.Add(grid);
        Controls.Add(grpDetails);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1040, 520);
        MinimumSize = new Size(970, 470);
        Name = "DisciplinesForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Disciplines — Hero Academy";
        // WinForms appelle FormLoaded à la première ouverture de la fenêtre.
        Load += FormLoaded;
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)numApprentices).EndInit();
        ((System.ComponentModel.ISupportInitialize)numHours).EndInit();
        grpDetails.ResumeLayout(false);
        grpDetails.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
