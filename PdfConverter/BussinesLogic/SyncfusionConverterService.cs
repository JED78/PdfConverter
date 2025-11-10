using Syncfusion.Licensing;
using Syncfusion.DocIO;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;
using Syncfusion.XlsIO;
using Syncfusion.DocIO.DLS;

namespace PdfConverter.BussinesLogic
{
    public static class SyncfusionConverterService
    {
        static SyncfusionConverterService()
        {
            // Reemplaza por tu licencia Syncfusion
            // SyncfusionLicenseProvider.RegisterLicense("TU_CLAVE_SYNCFUSION");
            //SyncfusionLicenseProvider.RegisterLicense("FREE-LIMITED-KEY");
        }

        public static async Task<string> ConvertToPdfAsync(string inputPath)
        {
            if (string.IsNullOrEmpty(inputPath) || !File.Exists(inputPath))
                throw new FileNotFoundException("Fichero no encontrado", inputPath);

        var ext = Path.GetExtension(inputPath).ToLowerInvariant();
        var outPath = Path.Combine(FileSystem.CacheDirectory, Path.GetFileNameWithoutExtension(inputPath) + ".pdf");

            switch (ext)
            {
                case ".doc":
                case ".docx":
                case ".rtf":
                case ".html":
                case ".htm":
                    await Task.Run(() =>
                    {
            // Cargar Word o HTML con DocIO y convertir a PDF con DocIORenderer
            FormatType format = ext switch
            {
                ".doc" => FormatType.Doc,
                ".docx" => FormatType.Docx,
                ".rtf" => FormatType.Rtf,
                _ => FormatType.Html
            };

            using var document = new WordDocument(inputPath, format);
            using var renderer = new DocIORenderer();
            using var pdfDoc = renderer.ConvertToPDF(document);
            pdfDoc.Save(outPath);
        });
                    break;

                case ".xls":
                case ".xlsx":
                case ".csv":
                    await Task.Run(() =>
                    {
            using var excelEngine = new ExcelEngine();
            var application = excelEngine.Excel;
            application.DefaultVersion = ExcelVersion.Xlsx;
            using var fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
            var workbook = application.Workbooks.Open(fs);
            using var outFs = new FileStream(outPath, FileMode.Create, FileAccess.Write);
            workbook.SaveAs(outFs);
        });
                    break;

                case ".pdf":
                    File.Copy(inputPath, outPath, true);
                    break;

                default:
                    throw new NotSupportedException($"Tipo de fichero no soportado para conversión a PDF: {ext}");
    }

            return outPath;
        }
    }
}