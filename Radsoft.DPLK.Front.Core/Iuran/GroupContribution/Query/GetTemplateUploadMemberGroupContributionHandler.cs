
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Radsoft.DPLK.Front.Core.Query;

#region Request
public class GetTemplateUploadMemberGroupContributionRequest : IRequest<ObjectResponse<FileModel>>
{

}
#endregion

internal class GetTemplateUploadMemberGroupContributionHandler : IRequestHandler<GetTemplateUploadMemberGroupContributionRequest, ObjectResponse<FileModel>>
{
    public Task<ObjectResponse<FileModel>> Handle(GetTemplateUploadMemberGroupContributionRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<FileModel> result = new();
        try
        {
            using (var ms = new MemoryStream())
            {
                using (var document = SpreadsheetDocument.Create(ms, SpreadsheetDocumentType.Workbook))
                {
                    #region Init
                    WorkbookPart workbookPart = document.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
                    #endregion

                    //#region Style
                    //WorkbookStylesPart workbookStylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
                    //#endregion

                    #region Init Sheet
                    WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet();

                    sheets.Append(new Sheet { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Iuran Individu Manual" });
                    SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());
                    #endregion

                    Row row = new();
                    row.Append(
                        ConstructCell("NIP", CellValues.String),
                        ConstructCell("Nama Member", CellValues.String),
                        ConstructCell("Iuran Individu", CellValues.String),
                        ConstructCell("Iuran Perusahaan", CellValues.String)
                    );
                    sheetData.AppendChild(row);

                    worksheetPart.Worksheet.Save();

                }

                result.Data = new FileModel
                {
                    MimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    Filename = $"TemplateUploadIuranMember_{DateTime.Now:yyyyMmdd}.xlsx",
                    Base64 = Convert.ToBase64String(ms.ToArray())
                };
            }

            result.OK();
        }
        catch (Exception ex)
        {
            result.Error("Something went wrong at Get Template Upload Member", ex.Message);
        }
        return Task.FromResult(result);
    }

    private Cell ConstructCell(string value, CellValues dataType, uint styleIndex = 0, string cellReference = "")
    {
        return new Cell
        {
            CellValue = new CellValue(value),
            DataType = new EnumValue<CellValues>(dataType),
            StyleIndex = styleIndex,
            CellReference = cellReference
        };
    }
}
