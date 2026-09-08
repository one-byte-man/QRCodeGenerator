namespace QRCodeGenerator;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private readonly Panel mainPanel = new();

    private readonly Panel leftPanel = new();
    private readonly Label titleLabel = new();
    private readonly Label inputLabel = new();
    private readonly Panel inputBorderPanel = new();
    private readonly TextBox inputTextBox = new();
    private readonly Button clearButton = new();
    private readonly Button generateButton = new();

    private readonly Panel rightPanel = new();
    private readonly Button themeToggleButton = new();
    private readonly Panel qrContainerPanel = new();
    private readonly PictureBox qrPictureBox = new();
    private readonly Label previewLabel = new();
    private readonly ComboBox formatComboBox = new();
    private readonly Button downloadButton = new();

    private bool isDarkMode = true;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1100, 680);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "QR Code Generator";


        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        SetupUI();
        ApplyTheme(isDarkMode);
    }

    private void SetupUI()
    {
        mainPanel.Dock = DockStyle.Fill;
        mainPanel.Padding = new Padding(48, 36, 48, 36);

        TableLayoutPanel contentGrid = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        contentGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
        contentGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));

        leftPanel.Dock = DockStyle.Fill;
        leftPanel.Padding = new Padding(0, 0, 40, 0);

        titleLabel.Location = new Point(0, 0);
        titleLabel.Size = new Size(400, 42);
        titleLabel.Text = "QR CODE GENERATOR";
        titleLabel.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;

        inputLabel.Text = "URL / TEXT:";
        inputLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        inputLabel.Location = new Point(0, 70);
        inputLabel.AutoSize = true;

        inputBorderPanel.Location = new Point(0, 102);
        inputBorderPanel.Size = new Size(520, 44);
        inputBorderPanel.BorderStyle = BorderStyle.FixedSingle;

        inputTextBox.Location = new Point(10, 8);
        inputTextBox.Size = new Size(465, 28);
        inputTextBox.BorderStyle = BorderStyle.None;
        inputTextBox.Font = new Font("Segoe UI", 12);
        inputTextBox.PlaceholderText = "https://example.com ya da metin girin...";

        clearButton.Location = new Point(480, 4);
        clearButton.Size = new Size(34, 34);
        clearButton.Text = "✕";
        clearButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        clearButton.FlatStyle = FlatStyle.Flat;
        clearButton.FlatAppearance.BorderSize = 0;
        clearButton.BackColor = Color.Transparent;
        clearButton.Cursor = Cursors.Hand;
        clearButton.Click += (s, e) =>
        {
            inputTextBox.Clear();

            previewLabel.Visible = true;
            qrPictureBox.Visible = false;
        };

        inputBorderPanel.Controls.Add(clearButton);
        inputBorderPanel.Controls.Add(inputTextBox);

        generateButton.Location = new Point(150, 178);
        generateButton.Size = new Size(220, 48);
        generateButton.Text = "GENERATE";
        generateButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        generateButton.FlatStyle = FlatStyle.Flat;
        generateButton.FlatAppearance.BorderSize = 0;
        generateButton.Cursor = Cursors.Hand;
        generateButton.Click += (s, e) => GenerateQRCode();

        leftPanel.Controls.Add(titleLabel);
        leftPanel.Controls.Add(inputLabel);
        leftPanel.Controls.Add(inputBorderPanel);
        leftPanel.Controls.Add(generateButton);

        rightPanel.Dock = DockStyle.Fill;
        rightPanel.Padding = new Padding(20, 0, 0, 0);

        themeToggleButton.Location = new Point(270, 0);
        themeToggleButton.Size = new Size(110, 40);
        themeToggleButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        themeToggleButton.FlatStyle = FlatStyle.Flat;
        themeToggleButton.FlatAppearance.BorderSize = 1;
        themeToggleButton.Cursor = Cursors.Hand;
        themeToggleButton.Click += (s, e) =>
        {
            isDarkMode = !isDarkMode;
            ApplyTheme(isDarkMode);
        };

        qrContainerPanel.Location = new Point(20, 60);
        qrContainerPanel.Size = new Size(360, 360);
        qrContainerPanel.BorderStyle = BorderStyle.FixedSingle;

        previewLabel.Dock = DockStyle.Fill;
        previewLabel.Text = "QR CODE IMAGE";
        previewLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        previewLabel.TextAlign = ContentAlignment.MiddleCenter;

        qrPictureBox.Dock = DockStyle.Fill;
        qrPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        qrPictureBox.Visible = false;

        qrContainerPanel.Controls.Add(previewLabel);
        qrContainerPanel.Controls.Add(qrPictureBox);

        formatComboBox.Location = new Point(20, 436);
        formatComboBox.Size = new Size(360, 36);
        formatComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        formatComboBox.Font = new Font("Segoe UI", 11);
        formatComboBox.Items.AddRange(new object[] { ".PNG", ".JPEG", ".PDF" });
        formatComboBox.SelectedIndex = 0;

        downloadButton.Location = new Point(80, 490);
        downloadButton.Size = new Size(240, 46);
        downloadButton.Text = "DOWNLOAD";
        downloadButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        downloadButton.FlatStyle = FlatStyle.Flat;
        downloadButton.FlatAppearance.BorderSize = 0;
        downloadButton.Cursor = Cursors.Hand;

        rightPanel.Controls.Add(themeToggleButton);
        rightPanel.Controls.Add(qrContainerPanel);
        rightPanel.Controls.Add(formatComboBox);
        rightPanel.Controls.Add(downloadButton);

        contentGrid.Controls.Add(leftPanel, 0, 0);
        contentGrid.Controls.Add(rightPanel, 1, 0);

        mainPanel.Controls.Add(contentGrid);
        Controls.Add(mainPanel);
    }

    private void ApplyTheme(bool dark)
    {
        Color bgForm = dark ? Color.FromArgb(15, 23, 42) : Color.FromArgb(248, 249, 250);
        Color surfaceCard = dark ? Color.FromArgb(30, 41, 59) : Color.White;
        Color textMain = dark ? Color.FromArgb(241, 245, 249) : Color.FromArgb(30, 41, 59);
        Color textMuted = dark ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139);
        Color borderTone = dark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(203, 213, 225);

        Color primaryBlue = Color.FromArgb(37, 99, 235);
        Color emeraldGreen = Color.FromArgb(16, 185, 129);
        Color sunYellow = Color.FromArgb(250, 204, 21);

        this.BackColor = bgForm;
        mainPanel.BackColor = bgForm;
        leftPanel.BackColor = bgForm;
        rightPanel.BackColor = bgForm;

        titleLabel.ForeColor = textMain;

        if (dark)
        {
            themeToggleButton.Text = "☀ Light";
            themeToggleButton.ForeColor = sunYellow;
            themeToggleButton.BackColor = surfaceCard;
            themeToggleButton.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
        }
        else
        {
            themeToggleButton.Text = "☾ Dark";
            themeToggleButton.ForeColor = textMain;
            themeToggleButton.BackColor = surfaceCard;
            themeToggleButton.FlatAppearance.BorderColor = borderTone;
        }

        inputLabel.ForeColor = textMain;
        inputBorderPanel.BackColor = surfaceCard;
        inputTextBox.BackColor = surfaceCard;
        inputTextBox.ForeColor = textMain;
        clearButton.ForeColor = textMuted;

        generateButton.BackColor = primaryBlue;
        generateButton.ForeColor = Color.White;

        qrContainerPanel.BackColor = surfaceCard;
        previewLabel.ForeColor = textMuted;
        previewLabel.BackColor = surfaceCard;
        qrPictureBox.BackColor = surfaceCard;

        formatComboBox.BackColor = surfaceCard;
        formatComboBox.ForeColor = textMain;

        downloadButton.BackColor = emeraldGreen;
        downloadButton.ForeColor = Color.White;
        downloadButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105);
    }

    #endregion
}