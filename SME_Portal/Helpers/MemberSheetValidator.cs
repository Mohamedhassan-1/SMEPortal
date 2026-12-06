namespace SME_Portal.Helpers
{
    using OfficeOpenXml;
    using OfficeOpenXml.Style;
    using SME_Portal.Data;
    using SME_Portal.Dtos.Census;
    using SME_Portal.Models;
    using System.Globalization;
    using System.Linq;
    using System.Text.RegularExpressions;

    public record ValidationError(int Row, string Column, string Message);

    public static class MemberSheetValidator
    {
        static List<ValidationError> errors;
        public static List<Census> listOfMembers;
        static readonly string[] Genders = { "Male", "Female" };
        static readonly string[] Relations = { "Principal", "Spouse", "Child", "Parent" };
        static readonly string[] MaritalStatuses = { "Single", "Married", "Divorced", "Widowed" };
        static readonly string[] Emirates =
            { "Abu Dhabi", "Dubai", "Sharjah", "Ajman", "Umm Al Quwain", "Ras Al Khaimah", "Fujairah" };

        static readonly Regex EidRegex = new(@"^784-\d{4}-\d{7}-\d$", RegexOptions.Compiled);
        static readonly Regex NameRegex = new(@"^[\p{L}][\p{L} .'\-]{1,99}$", RegexOptions.Compiled);
        static readonly Regex PassportRegex = new(@"^[A-Za-z0-9]{6,9}$", RegexOptions.Compiled);
        static readonly string[] DateFormats = { "d/M/yyyy", "dd/MM/yyyy" };

        const int ColCount = 13;
        const int cName = 1, cDob = 2, cGender = 3, cRelation = 4, cMarital = 5,
                  cNationality = 6, cEmirate = 7, cEid = 8, cPassport = 9,
                  cVisaFile = 10, cCategory = 11, cEffective = 12, cPrincipalEid = 13,IdNumber=14,Action=15;
        static string Text(int column,ExcelWorksheet sheet,int row) => (sheet.Cells[row, column].Text ?? "").Trim();
        static void Err(string col, string msg,int row) => errors.Add(new(row, col, msg));
        public static List<ValidationError> Validate(IFormFile file,HashSet<string> Categories, HashSet<string>? storedEmirateId, DateTime InceptionDate, string? sheetName = null)
        {
            errors =new List<ValidationError>(); 
            listOfMembers = new();

            ExcelPackage.License.SetNonCommercialPersonal("Your Name");

            using var stream = new MemoryStream();
            file.CopyTo(stream);          // copied once
            stream.Position = 0;

            using var package = new ExcelPackage(stream);   // parsed once

            var sheet = sheetName == null ? package.Workbook.Worksheets[0]
                                      : package.Workbook.Worksheets[sheetName];

            int lastRow = sheet.Dimension?.End.Row ?? 1;
            for (int row = 2; row <= lastRow; row++)   // row 1 = header
            {
                Census Member = new Census();
                if (Enumerable.Range(1, ColCount).All(c => Text(c,sheet, row) == "")) continue;

                

                // Full Name
                if (!NameRegex.IsMatch(Text(cName,sheet,row)))
                    Err("Full Name", "Required, letters only (min 2 chars).",row);

                // Date of Birth
                DateTime? dob = ParseExcelDate(sheet.Cells[row, cDob]);
                if (dob == null) Err("Date of Birth", "Invalid date. Use DD/MM/YYYY.", row);
                else if (dob > DateTime.Today || dob < DateTime.Today.AddYears(-120))
                    Err("Date of Birth", "Date is in the future or unrealistic.", row);

                // Lists
                if (!Genders.Contains(Text(cGender, sheet, row), StringComparer.OrdinalIgnoreCase))
                    Err("Gender", "Must be Male or Female.", row);

                var relation = Text(cRelation, sheet, row);
                bool relationOk = Relations.Contains(relation, StringComparer.OrdinalIgnoreCase);
                if (!relationOk)
                    Err("Relation", "Must be Principal, Spouse, Child or Parent.", row);

                if (!MaritalStatuses.Contains(Text(cMarital, sheet, row), StringComparer.OrdinalIgnoreCase))
                    Err("Marital Status", "Must be Single, Married, Divorced or Widowed.", row);

                if (!NameRegex.IsMatch(Text(cNationality, sheet, row)))
                    Err("Nationality", "Required, letters only.", row);

                if (!Emirates.Contains(Text(cEmirate, sheet, row), StringComparer.OrdinalIgnoreCase))
                    Err("Emirate of Visa", "Must be one of: " + string.Join(", ", Emirates),row);

                // Emirates ID
                var eid = Text(cEid, sheet, row);
                if (!EidRegex.IsMatch(eid))
                    Err("Emirates ID", "Format must be 784-YYYY-NNNNNNN-N.", row);
                else
                {
                    if (dob != null)
                    {
                        if (!LuhnValid(eid, dob.Value))
                            Err("Emirates ID", "Check digit is invalid.", row);
                        /*if (dob != null && int.Parse(eid.Substring(4, 4)) != dob.Value.Year)
                            Err("Emirates ID", "Year in ID does not match Date of Birth.", row);*/
                    }
                }
                if(storedEmirateId.Contains(eid))
                {
                    Err("Emirates ID", "Already Exist", row);
                }

                if (!PassportRegex.IsMatch(Text(cPassport, sheet, row)))
                    Err("Passport No.", "Must be 6-9 letters/digits, no spaces.", row);

                if (Text(cVisaFile, sheet, row) == "") Err("Visa File No.", "Required.", row);
                if (Text(cCategory, sheet, row) == "") Err("Category", "Required.", row);
                if(!Categories.Contains( Text(cCategory, sheet, row) )  )
                    Err("Category", "InValid Category.", row);

                // Effective Date
                DateTime? eff = ParseExcelDate(sheet.Cells[row, cEffective]);
                if (eff == null) Err("Effective Date", "Invalid date. Use DD/MM/YYYY.", row);
                else if (dob != null && eff < dob)
                    Err("Effective Date", "Cannot be before Date of Birth.", row);
                else if ( eff < InceptionDate)
                    Err("Effective Date", "Cannot be before Inception Date.", row);

                // Principal Emirates ID (dependants only)
                var pEid = Text(cPrincipalEid, sheet, row);
                bool isPrincipal = relation.Equals("Principal", StringComparison.OrdinalIgnoreCase);
                if (isPrincipal && pEid != "")
                    Err("Principal Emirates ID", "Must be empty for a Principal.", row);
                else if (!isPrincipal && relationOk &&
                         (!EidRegex.IsMatch(pEid) || !LuhnValid(pEid,null,true)))
                    Err("Principal Emirates ID", "Required for dependants, valid Emirates ID format.", row);

                

                Member.FullName = Text(cName, sheet, row);
                Member.DOB = ParseExcelDate(sheet.Cells[row, cDob]).Value;
                Member.Geneder = Text(cGender, sheet, row);
                Member.Relation = Text(cRelation, sheet, row);
                Member.MaritalStatus = Text(cMarital, sheet, row);
                Member.Nationality = Text(cNationality, sheet, row);
                Member.EmirateOfVisa = Text(cEmirate, sheet, row);
                Member.EmiratesID = eid;
                Member.PassportNO = Text(cPassport, sheet, row);
                Member.VisaFileNo = Text(cVisaFile, sheet, row);
                Member.Category = Text(cCategory, sheet, row);
                Member.EffectiveDate = eff.Value;
                Member.PrincipalEmiratesID = pEid;
                listOfMembers.Add(Member);
            }

            AddDuplicates(sheet, lastRow, cEid, "Emirates ID", errors);
            AddDuplicates(sheet, lastRow, cPassport, "Passport No.", errors);
            return errors;
        }

        public static List<GetRemovedUsers> GetRemovedUsers(IFormFile file, string? sheetName = null)
        {
           var result =new List<GetRemovedUsers>();

            ExcelPackage.License.SetNonCommercialPersonal("Your Name");

            using var stream = new MemoryStream();
            file.CopyTo(stream);          // copied once
            stream.Position = 0;

            using var package = new ExcelPackage(stream);   // parsed once

            var sheet = sheetName == null ? package.Workbook.Worksheets[0]
                                      : package.Workbook.Worksheets[sheetName];

            int lastRow = sheet.Dimension?.End.Row ?? 1;

            for (int row = 2; row <= lastRow; row++)   // row 1 = header
            {
                if (Enumerable.Range(ColCount, ColCount+1).All(c => Text(c, sheet, row) == "")) continue;
                if (Text(Action, sheet, row) == "TRUE")
                {
                    result.Add(new Dtos.Census.GetRemovedUsers
                    {
                        Id = Convert.ToInt32(Text(IdNumber, sheet, row))
                    });
                }

            }

            return result;
        }

        public static byte[] DownloadCensusList(string PolicyCode,ApplicationDbContext _context)
        {
            var policy = _context.Policies.FirstOrDefault(o => o.Code == PolicyCode);
            var censuse = _context.Census.Where(o=>o.PolicyId == policy.Id).ToList();

            ExcelPackage.License.SetNonCommercialPersonal("Your Name");

            int row = 2;
            using var resultPackage = new ExcelPackage();
            var resultWorksheet = resultPackage.Workbook.Worksheets.Add("Breakdown");
            string Header =
             "Full Name\t" +
             "Date of Birth (DD/MM/YYYY)\t" +
             "Gender (Male/Female)\t" +
             "Relation (Principal/Spouse/Child/Parent)\t" +
             "Marital Status (Single/Married/Divorced/Widowed)\t" +
             "Nationality\t" +
             "Emirate of Visa\t" +
             "Emirates ID (784-YYYY-NNNNNNN-N)\t" +
             "Passport No.\t" +
             "Visa File No.\t" +
             "Category\t" +
             "Effective Date (DD/MM/YYYY)\t" +
             "Principal Emirates ID (dependants only)\tID\tRemove? (True/ False)";
            string[] headers = Header.Split('\t');
            var header = resultWorksheet.Row(1);

            header.Style.Fill.PatternType = ExcelFillStyle.Solid;
            header.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            header.Height = 20;
            header.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            header.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            header.Style.Font.Bold = true;


            // Write headers to the first row
            for (int col = 0; col < headers.Length; col++)
            {
                resultWorksheet.Cells[1, col + 1].Value = headers[col];
                resultWorksheet.Column(col + 1).Width = 25;
            }

            // Column O (Remove?), from row 2 to the very end of the sheet
            var validation = resultWorksheet.DataValidations
                .AddListValidation($"O2:O{ExcelPackage.MaxRows}");

            validation.Formula.Values.Add("True");
            validation.Formula.Values.Add("False");
            validation.ShowErrorMessage = true;
            validation.ErrorStyle = OfficeOpenXml.DataValidation.ExcelDataValidationWarningStyle.stop;
            validation.ErrorTitle = "Invalid value";
            validation.Error = "Only True or False is allowed.";
            validation.AllowBlank = true;


            foreach (var user in censuse)
            {
                resultWorksheet.Cells[row, 1].Value = user.FullName;
                resultWorksheet.Cells[row, 2].Value = user.DOB;
                resultWorksheet.Cells[row, 2].Style.Numberformat.Format = "dd/MM/yyyy";
                resultWorksheet.Cells[row, 3].Value = user.Geneder;
                resultWorksheet.Cells[row, 4].Value = user.Relation;
                resultWorksheet.Cells[row, 5].Value = user.MaritalStatus;
                resultWorksheet.Cells[row, 6].Value = user.Nationality;
                resultWorksheet.Cells[row, 7].Value = user.EmirateOfVisa;
                resultWorksheet.Cells[row, 8].Value = user.EmiratesID;
                resultWorksheet.Cells[row, 9].Value = user.PassportNO;
                resultWorksheet.Cells[row, 10].Value = user.VisaFileNo;
                resultWorksheet.Cells[row, 11].Value = user.Category;
                resultWorksheet.Cells[row, 12].Value = user.EffectiveDate;
                resultWorksheet.Cells[row, 12].Style.Numberformat.Format = "dd/MM/yyyy";
                resultWorksheet.Cells[row, 13].Value = user.PrincipalEmiratesID;
                resultWorksheet.Cells[row, 14].Value = user.Id;

                row++;
            }
            // Auto-fit columns
            resultWorksheet.Cells.AutoFitColumns();
            // Return Excel file as byte array
            using var resultStream = new MemoryStream();
            resultPackage.SaveAs(resultStream);
            return resultStream.ToArray();


        }



        // Handles real Excel dates, numeric date serials, and text dates
        /*static DateTime? ReadDate(ExcelRange cell)
        {
            switch (cell.Value)
            {
                case DateTime dt: return dt.Date;
                case double d:
                    try { return DateTime.FromOADate(d).Date; } catch { return null; }
            }
            var s = (cell.Text ?? "").Trim();
            return DateTime.TryParseExact(s, DateFormats, CultureInfo.InvariantCulture,
                                          DateTimeStyles.None, out var parsed) ? parsed : null;
        }*/
        static DateTime? ParseExcelDate(ExcelRange cell)
        {
            if (cell.Value == null) return null;

            // Case 1: already a real Excel date/number
            if (cell.Value is DateTime dt) return dt;

            if (double.TryParse(cell.Value.ToString(), out double oaDate) && cell.Style.Numberformat.Format.Contains("d"))
            {
                try { return DateTime.FromOADate(oaDate); } catch { /* fall through */ }
            }

            // Case 2: text date - try known formats explicitly (avoids culture guessing)
            var raw = cell.Value.ToString()?.Trim();
            if (string.IsNullOrEmpty(raw)) return null;

            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd", "dd-MMM-yy", "dd-MMM-yyyy" };
            if (DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
                return parsed;

            // Case 3: last resort - culture-aware generic parse
            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fallback))
                return fallback;

            return null;
        }
        // Helper local functions (keeps the mapping clean)

        // Emirates ID last digit is a Luhn check digit
        static bool LuhnValid(string digits, DateTime? DOB,bool chekYear =false)
        {
            if (string.IsNullOrWhiteSpace(digits))
                return false;

            digits = digits.Trim();

            // Format: 784-YYYY-NNNNNNN-N
            // 784 - 4 digits (year) - dash - 7 digits - dash - 1 digit
            if (!Regex.IsMatch(digits, @"^784-\d{4}-\d{7}-\d$"))
                return false;

            // Remove dashes: 784-1990-1234567-1 -> 784199012345671
            digits = digits.Replace("-", "");

            // Year must match DOB
            if (chekYear )
                if(int.Parse(digits.Substring(3, 4)) != DOB.Value.Year)
                return false;

            return true;
        }

        static void AddDuplicates(ExcelWorksheet ws, int lastRow, int col, string colName,
                                  List<ValidationError> errors)
        {
            var seen = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int r = 2; r <= lastRow; r++)
            {
                var v = (ws.Cells[r, col].Text ?? "").Trim();
                if (v == "") continue;
                if (seen.TryGetValue(v, out int first))
                    errors.Add(new(r, colName, $"Duplicate of row {first}."));
                else seen[v] = r;
            }
        }
    }

    // Usage:
    // var errors = MemberSheetValidator.Validate(@"C:\data\members.xlsx");
    // foreach (var e in errors) Console.WriteLine($"Row {e.Row} | {e.Column}: {e.Message}");
    // if (errors.Count == 0) Console.WriteLine("All rows are valid.");
}
