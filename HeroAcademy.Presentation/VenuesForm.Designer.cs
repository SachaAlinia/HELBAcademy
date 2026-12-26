// Le concepteur de Visual Studio gère la mise en page et les événements.
// Les méthodes appelées par ces événements se trouvent dans VenuesForm.cs.

#nullable disable

namespace HeroAcademy.Presentation;

partial class VenuesForm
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
    private Label lblcmbType;
    private ComboBox cmbType;
    private Label lblnumCapacity;
    private NumericUpDown numCapacity;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colTypeText;
    private DataGridViewTextBoxColumn colCapacity;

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
        lblcmbType = new Label();
        cmbType = new ComboBox();
        lblnumCapacity = new Label();
        numCapacity = new NumericUpDown();
        colName = new DataGridViewTextBoxColumn();
        colTypeText = new DataGridViewTextBoxColumn();
        colCapacity = new DataGridViewTextBoxColumn();
        // Suspend les recalculs de disposition pendant la configuration des contrôles.
        SuspendLayout();
        grpDetails.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
        lblTitre.Name = "lblTitre";
        lblTitre.TabIndex = 0;
        lblTitre.Text = "Training venues";
        lblTitre.Location = new Point(16, 5);
        lblTitre.Size = new Size(570, 42);
        lblSousSearch.Name = "lblSousSearch";
        lblSousSearch.TabIndex = 3;
        lblSousSearch.Text = "Search";
        lblSousSearch.Location = new Point(278, 56);
        lblSousSearch.Size = new Size(56, 25);
        lblSousSearch.TextAlign = ContentAlignment.MiddleLeft;
        txtSearch.Name = "txtSearch";
        txtSearch.TabIndex = 4;
        txtSearch.AccessibleName = "Search";
        txtSearch.Location = new Point(335, 54);
        txtSearch.Size = new Size(210, 27);
        txtSearch.TextChanged += FilterChanged;

        // Les filtres réduisent la liste des lieux affichés.
        grid.Name = "grid";
        grid.TabIndex = 5;
        grid.Location = new Point(16, 91);
        grid.Size = new Size(558, 274);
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

        // La fiche donne le type, la capacité et l'occupation du lieu.
        grpDetails.Name = "grpDetails";
        grpDetails.TabIndex = 6;
        grpDetails.Text = "Venue details";
        grpDetails.Location = new Point(593, 91);
        grpDetails.Size = new Size(331, 238);
        grpDetails.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        gauge.Name = "gauge";
        gauge.TabIndex = 9;
        gauge.TabStop = false;
        gauge.Caption = "Weekly occupancy";
        gauge.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
        gauge.Location = new Point(15, 21);
        gauge.Size = new Size(301, 42);
        btnNew.Name = "btnNew";
        btnNew.TabIndex = 6;
        btnNew.Text = "New";
        btnNew.Location = new Point(15, 190);
        btnNew.Size = new Size(94, 32);
        // À droite de +=, on indique la méthode à appeler lors du clic.
        btnNew.Click += NewClicked;
        btnSave.Name = "btnSave";
        btnSave.TabIndex = 7;
        btnSave.Text = "Save";
        btnSave.Location = new Point(118, 190);
        btnSave.Size = new Size(94, 32);
        btnSave.Click += SaveClicked;
        btnDelete.Name = "btnDelete";
        btnDelete.TabIndex = 8;
        btnDelete.Enabled = false;
        btnDelete.Text = "Delete";
        btnDelete.Location = new Point(221, 190);
        btnDelete.Size = new Size(94, 32);
        btnDelete.Click += DeleteClicked;
        grpDetails.Controls.Add(gauge);
        grpDetails.Controls.Add(btnNew);
        grpDetails.Controls.Add(btnSave);
        grpDetails.Controls.Add(btnDelete);
        lbltxtName.Name = "lbltxtName";
        lbltxtName.TabIndex = 0;
        lbltxtName.Text = "Name";
        lbltxtName.Location = new Point(15, 80);
        lbltxtName.Size = new Size(85, 26);
        lbltxtName.TextAlign = ContentAlignment.MiddleLeft;
        txtName.Name = "txtName";
        txtName.Location = new Point(109, 80);
        txtName.Size = new Size(207, 26);
        txtName.TabIndex = 1;
        grpDetails.Controls.Add(lbltxtName);
        grpDetails.Controls.Add(txtName);
        lblcmbType.Name = "lblcmbType";
        lblcmbType.TabIndex = 2;
        lblcmbType.Text = "Venue type";
        lblcmbType.Location = new Point(15, 112);
        lblcmbType.Size = new Size(85, 26);
        lblcmbType.TextAlign = ContentAlignment.MiddleLeft;
        cmbType.Name = "cmbType";
        cmbType.Location = new Point(109, 112);
        cmbType.Size = new Size(207, 26);
        cmbType.TabIndex = 3;
        cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
        grpDetails.Controls.Add(lblcmbType);
        grpDetails.Controls.Add(cmbType);
        lblnumCapacity.Name = "lblnumCapacity";
        lblnumCapacity.TabIndex = 4;
        lblnumCapacity.Text = "Capacity";
        lblnumCapacity.Location = new Point(15, 144);
        lblnumCapacity.Size = new Size(85, 26);
        lblnumCapacity.TextAlign = ContentAlignment.MiddleLeft;
        numCapacity.Name = "numCapacity";
        numCapacity.Location = new Point(109, 144);
        numCapacity.Size = new Size(112, 26);
        numCapacity.TabIndex = 5;
        numCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numCapacity.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
        numCapacity.DecimalPlaces = 0;
        numCapacity.Value = new decimal(new int[] { 1, 0, 0, 0 });
        grpDetails.Controls.Add(lblnumCapacity);
        grpDetails.Controls.Add(numCapacity);

        // La colonne du type utilise le libellé calculé TypeText.
        colName.Name = "colName";
        colName.HeaderText = "Name";
        // DataPropertyName relie la colonne à une propriété de l'objet affiché.
        colName.DataPropertyName = "Name";
        colName.FillWeight = 156;
        colTypeText.Name = "colTypeText";
        colTypeText.HeaderText = "Type";
        colTypeText.DataPropertyName = "TypeText";
        colTypeText.FillWeight = 78;
        colCapacity.Name = "colCapacity";
        colCapacity.HeaderText = "Capacity";
        colCapacity.DataPropertyName = "Capacity";
        colCapacity.FillWeight = 63;
        grid.Columns.AddRange(new DataGridViewColumn[]
        {
            colName,
            colTypeText,
            colCapacity,
        });
        lblSousFilter.Name = "lblSousFilter";
        lblSousFilter.Text = "Type";
        lblSousFilter.TabIndex = 1;
        lblSousFilter.TextAlign = ContentAlignment.MiddleLeft;
        lblSousFilter.Location = new Point(16, 56);
        lblSousFilter.Size = new Size(53, 25);
        cmbFilter.Name = "cmbFilter";
        cmbFilter.TabIndex = 2;
        cmbFilter.AccessibleName = "Filter by venue type";
        cmbFilter.Location = new Point(72, 54);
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
        ClientSize = new Size(940, 485);
        MinimumSize = new Size(860, 445);
        Name = "VenuesForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Venues — Hero Academy";
        // WinForms appelle FormLoaded à la première ouverture de la fenêtre.
        Load += FormLoaded;
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
        grpDetails.ResumeLayout(false);
        grpDetails.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
