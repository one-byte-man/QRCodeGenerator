namespace QRCodeGenerator;

using QRCoder;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    private void GenerateQRCode()
    {
        string text = inputTextBox.Text;
        QRCodeGenerator qrGenerator = new QRCodeGenerator();

        QRCodeData qrCodeData = qrGenerator.CreateQrCode(
            text,
            QRCodeGenerator.ECCLevel.Q
        );

        QRCode qrCode = new QRCode(qrCodeData);
        Bitmap qrImage = qrCode.GetGraphic(20);

        qrPictureBox.Image = qrImage;
        qrPictureBox.Visible = true;
        previewLabel.Visible = false;
    }

    private void UpdateQrSizeFromTextBox()
    {
        if (!int.TryParse(sizeValueTextBox.Text, out int value))
        {
            value = sizeTrackBar.Value;
        }

        value = Math.Clamp(
            value,
            sizeTrackBar.Minimum,
            sizeTrackBar.Maximum
        );

        sizeValueTextBox.Text = value.ToString();
        sizeTrackBar.Value = value;
    }
}
