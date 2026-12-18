// lib/Services/TeacherServices/ReportsServices/PdfService.dart

import 'package:flutter/services.dart';
import 'package:pdf/pdf.dart';
import 'package:pdf/widgets.dart' as pw;
import 'package:printing/printing.dart';
import 'package:shared_preferences/shared_preferences.dart';
import 'package:yoklama_mobil/Models/TeacherModel/GetAttendanceListModel.dart'
    as GetAttendaceList;

class PdfService {
  /// Dersin tüm oturumlarını tek bir PDF'de, generateSessionPdf formatında birleştirir.
  static Future<void> generateLessonPdf(GetAttendaceList.Lesson lesson) async {
    final doc = pw.Document();
    final logo = await _loadLogoImage();
    final font = await PdfGoogleFonts.robotoRegular();
    final bold = await PdfGoogleFonts.robotoBold();
    final teacher = await _getTeacherName();

    // Oturumları tarih ve saat bazında gruplandır
    final groupedSessions = <String, List<GetAttendaceList.Attendance>>{};

    for (var session in lesson.sessions) {
      final date = DateTime.parse(session.sessionDate);
      final timeKey =
          '${_formatDate(date)} - ${session.startTime.substring(0, 5)} to ${session.endTime.substring(0, 5)}';

      groupedSessions.putIfAbsent(timeKey, () => []);
      groupedSessions[timeKey]!.addAll(session.attendances);
    }

    // Gruplanmış oturumları PDF'ye ekle
    for (var group in groupedSessions.entries) {
      final timeDetails = group.key.split(' - ');
      final dateStr = timeDetails[0];
      final timeStr = timeDetails[1];

      doc.addPage(
        pw.Page(
          pageFormat: PdfPageFormat.a4,
          margin: const pw.EdgeInsets.all(30),
          build:
              (ctx) => pw.Column(
                crossAxisAlignment: pw.CrossAxisAlignment.start,
                children: [
                  _buildHeader(logo, bold),
                  pw.SizedBox(height: 16),
                  _buildTitle('YOKLAMA RAPORU', bold),
                  pw.Divider(height: 20, thickness: 1),
                  _buildInfoRow('Ders Adı:', lesson.lessonName, font),
                  _buildInfoRow('Öğretim Görevlisi:', teacher, font),
                  _buildInfoRow('Tarih:', dateStr, font),
                  _buildInfoRow('Saat:', timeStr, font),
                  pw.SizedBox(height: 16),
                  _buildAttendanceTable(group.value, font, bold),
                  pw.Spacer(),
                  _buildFooter(ctx, font),
                ],
              ),
        ),
      );
    }

    // PDF'yi indir
    await Printing.layoutPdf(onLayout: (_) => doc.save());
  }

  /// Tek bir oturumun PDF'ini oluşturur (ayrı çağrı için hâlâ mevcut).
  static Future<void> generateSessionPdf(
    GetAttendaceList.Session session,
    String lessonName,
    String teacherName,
  ) async {
    final doc = pw.Document();
    final logo = await _loadLogoImage();
    final font = await PdfGoogleFonts.robotoRegular();
    final bold = await PdfGoogleFonts.robotoBold();
    final date = DateTime.parse(session.sessionDate);
    final dateStr = _formatDate(date);
    final timeStr =
        '${session.startTime.substring(0, 5)} - ${session.endTime.substring(0, 5)}';

    doc.addPage(
      pw.Page(
        pageFormat: PdfPageFormat.a4,
        margin: const pw.EdgeInsets.all(30),
        build:
            (ctx) => pw.Column(
              crossAxisAlignment: pw.CrossAxisAlignment.start,
              children: [
                _buildHeader(logo, bold),
                pw.SizedBox(height: 16),
                _buildTitle('YOKLAMA RAPORU', bold),
                pw.Divider(height: 20, thickness: 1),
                _buildInfoRow('Ders Adı:', lessonName, font),
                _buildInfoRow('Öğretim Görevlisi:', teacherName, font),
                _buildInfoRow('Tarih:', dateStr, font),
                _buildInfoRow('Saat:', timeStr, font),
                pw.SizedBox(height: 16),
                _buildAttendanceTable(session.attendances, font, bold),
                pw.Spacer(),
                _buildFooter(ctx, font),
              ],
            ),
      ),
    );

    await Printing.layoutPdf(onLayout: (_) => doc.save());
  }

  static pw.Widget _buildHeader(pw.ImageProvider logo, pw.Font font) {
    return pw.Row(
      mainAxisAlignment: pw.MainAxisAlignment.spaceBetween,
      children: [
        pw.Image(logo, height: 40),
        pw.Column(
          crossAxisAlignment: pw.CrossAxisAlignment.end,
          children: [
            pw.Text(
              'T.C. ARTVİN ÇORUH ÜNİVERSİTESİ',
              style: pw.TextStyle(
                fontSize: 14,
                fontWeight: pw.FontWeight.bold,
                font: font,
              ),
            ),
            pw.Text(
              'Resmî Yoklama Belgesi',
              style: pw.TextStyle(fontSize: 10, font: font),
            ),
          ],
        ),
      ],
    );
  }

  static pw.Widget _buildTitle(String text, pw.Font font) {
    return pw.Center(
      child: pw.Text(
        text,
        style: pw.TextStyle(
          fontSize: 16,
          fontWeight: pw.FontWeight.bold,
          font: font,
          letterSpacing: 1.1,
        ),
      ),
    );
  }

  static pw.Widget _buildInfoRow(String label, String value, pw.Font font) {
    return pw.Padding(
      padding: const pw.EdgeInsets.symmetric(vertical: 2),
      child: pw.RichText(
        text: pw.TextSpan(
          children: [
            pw.TextSpan(
              text: '$label ',
              style: pw.TextStyle(fontWeight: pw.FontWeight.bold, font: font),
            ),
            pw.TextSpan(text: value, style: pw.TextStyle(font: font)),
          ],
        ),
      ),
    );
  }

  static pw.Widget _buildAttendanceTable(
    List<GetAttendaceList.Attendance> atts,
    pw.Font font,
    pw.Font bold,
  ) {
    return pw.Table(
      border: pw.TableBorder.all(width: 0.5),
      columnWidths: {
        0: const pw.FlexColumnWidth(2),
        1: const pw.FlexColumnWidth(3),
        2: const pw.FlexColumnWidth(2),
        3: const pw.FlexColumnWidth(4),
      },
      children: [
        pw.TableRow(
          decoration: pw.BoxDecoration(color: PdfColors.grey300),
          children:
              ['Öğrenci No', 'Ad Soyad', 'Durum', 'Açıklama']
                  .map(
                    (h) => pw.Padding(
                      padding: const pw.EdgeInsets.all(4),
                      child: pw.Text(
                        h,
                        style: pw.TextStyle(font: bold, fontSize: 10),
                      ),
                    ),
                  )
                  .toList(),
        ),
        for (var a in atts)
          pw.TableRow(
            children:
                [
                      a.student.studentId.toString(),
                      a.student.fullName,
                      _statusText(a.status),
                      a.explanation ?? '-',
                    ]
                    .map(
                      (c) => pw.Padding(
                        padding: const pw.EdgeInsets.all(4),
                        child: pw.Text(
                          c,
                          style: pw.TextStyle(font: font, fontSize: 10),
                        ),
                      ),
                    )
                    .toList(),
          ),
      ],
    );
  }

  static pw.Widget _buildFooter(pw.Context ctx, pw.Font font) {
    return pw.Row(
      mainAxisAlignment: pw.MainAxisAlignment.end,
      children: [
        pw.Text(
          'Sayfa ${ctx.pageNumber}/${ctx.pagesCount}',
          style: pw.TextStyle(fontSize: 9, font: font),
        ),
      ],
    );
  }

  static String _formatDate(DateTime date) =>
      '${date.day.toString().padLeft(2, '0')}/${date.month.toString().padLeft(2, '0')}/${date.year}';

  static Future<String> _getTeacherName() async {
    final prefs = await SharedPreferences.getInstance();
    return prefs.getString('user_name') ?? '-';
  }

  static Future<pw.MemoryImage> _loadLogoImage() async {
    final data = await rootBundle.load('assets/logo.png');
    return pw.MemoryImage(data.buffer.asUint8List());
  }

  static String _statusText(String s) {
    switch (s) {
      case 'Present':
        return 'Katıldı';
      case 'Excused':
        return 'İzinli';
      case 'Absent':
        return 'Yok';
      default:
        return s;
    }
  }
}
