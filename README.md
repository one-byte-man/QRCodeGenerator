# QR Code Generator

A Windows desktop application built with C# and Windows Forms for generating QR codes from text and URLs.

## Download

**Download the latest version:** [QRCodeGenerator.exe](https://github.com/YOUR_USERNAME/QRCodeGenerator/releases/latest)

1. Open the latest release.
2. Download `QRCodeGenerator.exe` from the Assets section.
3. Run the downloaded file on Windows.

The application is published as a self-contained executable, so you do not need to install the .NET runtime separately.

> **Platform:** Windows 10/11 (64-bit)

## Features

- Generate QR codes from text and URLs.
- Adjustable QR code resolution (200–2000 px).
- QR code preview.
- Export QR codes as:
  - PNG
  - JPEG
  - PDF (A4 page)
- Dark and light themes.
- Save files using the Windows Save File Dialog.

## Screenshots

Application screenshots will be added here.

## Technologies

- C#
- .NET 10
- Windows Forms
- [QRCoder](https://github.com/codebude/QRCoder)
- [PDFsharp-GDI](https://www.nuget.org/packages/PDFsharp-GDI)

## Run from Source

### Requirements

- Windows
- .NET 10 SDK
- Visual Studio or Visual Studio Code

### Installation

Clone the repository:

```bash
git clone https://github.com/YOUR_USERNAME/QRCodeGenerator.git
```

Navigate to the project directory:

```bash
cd QRCodeGenerator
```

Restore dependencies:

```bash
dotnet restore
```

Run the application:

```bash
dotnet run
```

## Build Executable

To publish a self-contained, single-file Windows executable:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The executable will be generated in:

```text
bin/Release/net10.0-windows/win-x64/publish/
```

## Project Structure

```text
QRCodeGenerator/
├── MainForm.cs
├── MainForm.Designer.cs
├── Program.cs
├── QRCodeGenerator.csproj
└── README.md
```

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.

Third-party libraries are subject to their respective licenses.
