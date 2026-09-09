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
        int selectedSize = sizeTrackBar.Value;
        QRCodeGenerator qrGenerator = new QRCodeGenerator();

        QRCodeData qrCodeData = qrGenerator.CreateQrCode(
            text,
            QRCodeGenerator.ECCLevel.Q
        );

        QRCode qrCode = new QRCode(qrCodeData);

        Bitmap originalQrImage = qrCode.GetGraphic(20);

        Bitmap qrImage = new Bitmap(
            selectedSize,
            selectedSize
        );

        using (Graphics graphics = Graphics.FromImage(qrImage))
        {
            graphics.DrawImage(
                originalQrImage,
                0,
                0,
                selectedSize,
                selectedSize
            );
        }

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

    private void DownloadQRCode()
    {
        if (qrPictureBox.Image == null)
        {
            MessageBox.Show(
                "No QR code has been generated yet.",
                "Download"
            );

            return;
        }

        using SaveFileDialog saveFileDialog = new();

        saveFileDialog.Filter = "PNG Image (*.png)|*.png";

        saveFileDialog.FileName = "qrcode.png";

        if (saveFileDialog.ShowDialog() == DialogResult.OK)
        {
            qrPictureBox.Image.Save(
                saveFileDialog.FileName,
                System.Drawing.Imaging.ImageFormat.Png
            );

            MessageBox.Show(
                "QR code saved successfully!",
                "Download"
            );
        }
    }
}
