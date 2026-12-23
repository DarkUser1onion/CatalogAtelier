# QR Catalog Generator

Cross-platform desktop application for automatic QR code generation
from Excel product catalogs.

## Project Status

Early development.

## Description

QR Catalog Generator is a desktop application built with C# and Avalonia UI.

The application is intended to automate the generation of QR codes
for product catalogs stored in Excel spreadsheets.

## Input Data

The source Excel workbook contains the following columns:

| Column | Description |
|---|---|
| № | Product number |
| Бренд | Product brand |
| Наименование | Product name |
| Пол | Product gender/category |

## Planned Functionality

- Import product catalogs from Excel (.xlsx).
- Display imported products in a table.
- Generate an individual QR code for each product.
- Preview generated QR codes.
- Export the original data with QR code images in an additional column.
- Validate input data and report errors.

## QR Code Data Format

Planned QR code payload:

    Бренд: Acqua di Parma
    Наименование: Colonia
    Пол: U

## Technology Stack

- C#
- .NET 10
- Avalonia UI
- MVVM architecture
- QRCoder
- ClosedXML

## Requirements

- .NET 10 SDK
- Linux, Windows or macOS

## Build and Run

Restore dependencies:

    dotnet restore

Build:

    dotnet build

Run:

    dotnet run

## Project Structure

- Models/ - application data models.
- Services/Excel/ - Excel import and export.
- Services/Qr/ - QR code generation.
- ViewModels/ - presentation logic.
- Views/ - application interface.
- tests/ - automated tests.
- examples/ - sample input data.
- docs/ - project documentation.

## Development

The project is under active development.

## License

Not specified.
