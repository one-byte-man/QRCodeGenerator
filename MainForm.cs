namespace QRCodeGenerator;

using QRCoder;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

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

        string selectedFormat = formatComboBox.SelectedItem?.ToString() ?? ".PNG";

        using SaveFileDialog saveFileDialog = new();

        switch (selectedFormat)
        {
            case ".PNG":
                saveFileDialog.Filter = "PNG Image (*.png)|*.png";
                saveFileDialog.FileName = "qrcode.png";
                break;

            case ".JPEG":
                saveFileDialog.Filter = "JPEG Image (*.jpeg)|*.jpeg";
                saveFileDialog.FileName = "qrcode.jpeg";
                break;

            case ".PDF":
                saveFileDialog.Filter = "PDF Document (*.pdf)|*.pdf";
                saveFileDialog.FileName = "qrcode.pdf";
                break;
        }

        if (saveFileDialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            switch (selectedFormat)
            {
                case ".PNG":

                    qrPictureBox.Image.Save(
                        saveFileDialog.FileName,
                        System.Drawing.Imaging.ImageFormat.Png
                    );

                    break;

                case ".JPEG":

                    qrPictureBox.Image.Save(
                        saveFileDialog.FileName,
                        System.Drawing.Imaging.ImageFormat.Jpeg
                    );

                    break;

                case ".PDF":

                    using (MemoryStream imageStream = new MemoryStream())
                    {
                        qrPictureBox.Image.Save(
                            imageStream,
                            System.Drawing.Imaging.ImageFormat.Png
                        );

                        imageStream.Position = 0;

                        using (XImage pdfImage = XImage.FromStream(imageStream))
                        {
                            using (PdfDocument document = new PdfDocument())
                            {
                                PdfPage page = document.AddPage();
                                page.Size = PdfSharp.PageSize.A4;

                                using (XGraphics graphics = XGraphics.FromPdfPage(page))
                                {
                                    double imageSize = 300;

                                    double x = (page.Width.Point - imageSize) / 2;
                                    double y = (page.Height.Point - imageSize) / 2;

                                    graphics.DrawImage(
                                        pdfImage,
                                        x,
                                        y,
                                        imageSize,
                                        imageSize
                                    );
                                }

                                document.Save(saveFileDialog.FileName);
                            }
                        }
                    }

                    break;
            }

            MessageBox.Show(
                "File saved successfully!",
                "Download"
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "An error occurred while saving the file:\n" + ex.Message,
                "Download Error"
            );
        }
    }

}
