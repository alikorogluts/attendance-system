import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:shared_preferences/shared_preferences.dart';
import 'package:yoklama_mobil/Models/GetAttendanceListModel.dart';
import 'package:yoklama_mobil/Services/TeacherServices/AttendanceServices/GetAttendanceListServices.dart';

List<Lesson> filterReports(List<Lesson> lessons, String query, DateTimeRange? dates) {
  final term = query.trim().toLowerCase();
  return lessons.where((lesson) => lesson.lessonName.toLowerCase().contains(term)).map((lesson) {
    final sessions = lesson.sessions.where((session) {
      if (dates == null) return true;
      final parsed = DateTime.tryParse(session.sessionDate);
      if (parsed == null) return false;
      final date = DateUtils.dateOnly(parsed);
      return !date.isBefore(DateUtils.dateOnly(dates.start)) && !date.isAfter(DateUtils.dateOnly(dates.end));
    }).toList();
    return Lesson(lessonId: lesson.lessonId, lessonName: lesson.lessonName, sessions: sessions);
  }).where((lesson) => lesson.sessions.isNotEmpty).toList();
}

// Escape delimiters, quotes and spreadsheet formula prefixes in exported cells.
String reportCsv(List<Lesson> lessons) {
  String cell(Object? raw) {
    var value = raw?.toString() ?? '';
    if (RegExp(r'^\s*[=+\-@]').hasMatch(value) || value.startsWith('\t') || value.startsWith('\r')) {
      value = "'$value";
    }
    return '"${value.replaceAll('"', '""')}"';
  }
  final rows = <List<Object?>>[
    ['Ders', 'Tarih', 'Başlangıç', 'Bitiş', 'Öğrenci No', 'Ad Soyad', 'Durum', 'Açıklama'],
    for (final lesson in lessons)
      for (final session in lesson.sessions)
        for (final student in session.attendances)
          [lesson.lessonName, session.sessionDate, session.startTime, session.endTime, student.student.studentId,
            student.student.fullName, student.status, student.explanation],
  ];
  return rows.map((row) => row.map(cell).join(';')).join('\r\n');
}

class ReportsScreen extends StatefulWidget {
  const ReportsScreen({super.key});
  @override
  State<ReportsScreen> createState() => _ReportsScreenState();
}

class _ReportsScreenState extends State<ReportsScreen> {
  late Future<List<Lesson>> lessons;
  String filter = '';
  DateTimeRange? dates;

  @override
  void initState() {
    super.initState();
    lessons = load();
  }

  Future<List<Lesson>> load() async {
    final prefs = await SharedPreferences.getInstance();
    return getAttendaceList(prefs.getString('user_mail') ?? 'me');
  }

  Future<void> selectDates() async {
    final now = DateTime.now();
    final selection = await showDateRangePicker(context: context,
        firstDate: DateTime(now.year - 10), lastDate: now, initialDateRange: dates);
    if (mounted && selection != null) setState(() => dates = selection);
  }

  @override
  Widget build(BuildContext context) {
    return FutureBuilder<List<Lesson>>(
      future: lessons,
      builder: (context, snapshot) {
        if (snapshot.connectionState == ConnectionState.waiting) {
          return const Center(child: CircularProgressIndicator());
        }
        if (snapshot.hasError) {
          return Center(child: FilledButton(onPressed: () => setState(() => lessons = load()),
            child: const Text('Rapor alınamadı. Tekrar dene')));
        }
        final filtered = filterReports(snapshot.data ?? [], filter, dates);
        return Column(children: [
          Padding(padding: const EdgeInsets.all(12), child: TextField(
            onChanged: (value) => setState(() => filter = value),
            decoration: const InputDecoration(prefixIcon: Icon(Icons.search), labelText: 'Ders ara'),
          )),
          Wrap(spacing: 8, crossAxisAlignment: WrapCrossAlignment.center, children: [
            OutlinedButton.icon(onPressed: selectDates, icon: const Icon(Icons.date_range),
              label: Text(dates == null ? 'Tarih aralığı' : '${dates!.start.toString().substring(0, 10)} – ${dates!.end.toString().substring(0, 10)}')),
            if (dates != null) IconButton(tooltip: 'Tarih filtresini temizle', onPressed: () => setState(() => dates = null), icon: const Icon(Icons.clear)),
            IconButton(tooltip: 'Yenile', onPressed: () => setState(() => lessons = load()), icon: const Icon(Icons.refresh)),
            OutlinedButton.icon(onPressed: filtered.isEmpty ? null : () async {
              await Clipboard.setData(ClipboardData(text: reportCsv(filtered)));
              if (context.mounted) ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Filtrelenen CSV panoya kopyalandı. Kişisel verileri güvenli saklayın.')));
            }, icon: const Icon(Icons.copy), label: const Text('CSV kopyala')),
          ]),
          Expanded(child: filtered.isEmpty ? const Center(child: Text('Eşleşen yoklama bulunamadı.')) :
            ListView.builder(itemCount: filtered.length, itemBuilder: (context, i) {
              final lesson = filtered[i];
              return ExpansionTile(title: Text(lesson.lessonName), subtitle: Text('${lesson.sessions.length} oturum'),
                children: [for (final session in lesson.sessions)
                  ExpansionTile(title: Text('${session.sessionDate.split("T").first} • ${session.startTime} – ${session.endTime}'),
                    subtitle: Text('${session.attendances.length} öğrenci'),
                    children: [for (final entry in session.attendances)
                      ListTile(title: Text(entry.student.fullName), subtitle: Text('${entry.student.studentId} · ${entry.status}'),
                        trailing: entry.explanation?.isNotEmpty == true ? const Icon(Icons.notes) : null,
                        onTap: entry.explanation?.isNotEmpty == true ? () => showDialog<void>(context: context,
                          builder: (_) => AlertDialog(title: const Text('Açıklama'), content: Text(entry.explanation!))) : null),
                    ]),
                ]);
            })),
        ]);
      },
    );
  }
}
