using System;
using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.IO.Image;
using iText.Kernel.Font;
using iText.IO.Font;
using iText.Layout.Properties;
using AttendanceSystem.UI.Models;
using iText.IO.Font.Constants;

namespace AttendanceSystem.UI.Services
{
    public class DocumentServices
    {
        public byte[] AfterSaveAttendancePdf(Lesson lesson)
        {
            using var stream = new MemoryStream();
            using var writer = new PdfWriter(stream);
            using var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            // Başlık
            document.Add(new Paragraph("Yoklama Raporu")
                .SetFont(PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD))
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(18));

            // Tablo oluşturma
            Table table = new Table(5, true).SetWidth(UnitValue.CreatePercentValue(100));

            // Başlık satırı
            string[] headers = { "Öğrenci", "Tarih", "Durum", "Açıklama", "Son Düzenlenme" };
            foreach (var header in headers)
            {
                table.AddHeaderCell(new Cell().Add(new Paragraph(header)
                    .SetFont(PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD))));
            }

            // Verileri ekleme
            foreach (var studentLesson in lesson.StudentLessons)
            {
                foreach (var attendance in studentLesson.Attendances)
                {
                    table.AddCell(new Cell().Add(new Paragraph(studentLesson.Student.FullName)));
                    table.AddCell(new Cell().Add(new Paragraph(attendance.SessionDate.ToString("dd.MM.yyyy"))));
                    table.AddCell(new Cell().Add(new Paragraph(GetStatusText(attendance.Status)))); // ✅ Çağırılabilir!
                    table.AddCell(new Cell().Add(new Paragraph(attendance.Explanation ?? "-")));
                    table.AddCell(new Cell().Add(new Paragraph(attendance.ModifiedDate?.ToString("g") ?? "-")));
                }
            }

            document.Add(table);
            document.Close();
            return stream.ToArray();
        }

        private string GetStatusText(AttendanceStatus status) // ✅ Metot artık çağrılabilir!
        {
            return status switch
            {
                AttendanceStatus.Present => "Geldi",
                AttendanceStatus.Absent => "Gelmedi",
                AttendanceStatus.Excused => "Mazeretli",
                _ => "Bilinmiyor"
            };
        }
    }
}
