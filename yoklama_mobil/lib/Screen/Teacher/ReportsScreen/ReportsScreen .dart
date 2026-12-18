import 'package:flutter/material.dart';
import 'package:flutter_slidable/flutter_slidable.dart';
import 'package:intl/intl.dart';
import 'package:shared_preferences/shared_preferences.dart';
import 'package:yoklama_mobil/Models/TeacherModel/GetAttendanceListModel.dart'
    as GetAttendaceList;
import 'package:yoklama_mobil/Services/TeacherServices/AttendanceServices/GetAttendanceListServices.dart';
import 'package:printing/printing.dart';
import 'package:pdf/widgets.dart' as pw;
import 'package:yoklama_mobil/Services/TeacherServices/ReportsServices/WritePdfService.dart';

class ReportsScreen extends StatefulWidget {
  const ReportsScreen({Key? key}) : super(key: key);

  @override
  _ReportsScreenState createState() => _ReportsScreenState();
}

class _ReportsScreenState extends State<ReportsScreen> {
  String? teacherEmail;
  String? teacherName;

  DateTimeRange? selectedDateRange;
  String lessonFilter = '';
  final ScrollController _scrollController = ScrollController();
  late Future<List<GetAttendaceList.Lesson>> _lessonsFuture;

  @override
  void initState() {
    super.initState();
    _loadUserData();
  }

  @override
  void dispose() {
    _scrollController.dispose();
    super.dispose();
  }

  Future<void> _loadUserData() async {
    final prefs = await SharedPreferences.getInstance();
    setState(() {
      teacherEmail = prefs.getString("user_mail");
      teacherName = prefs.getString("user_name");
      if (teacherEmail != null) {
        _lessonsFuture = _fetchLessons();
      }
    });
  }

  Future<List<GetAttendaceList.Lesson>> _fetchLessons() async {
    if (teacherEmail == null) return [];
    return await getAttendaceList(teacherEmail!);
  }

  List<GetAttendaceList.Lesson> _applyFilters(
    List<GetAttendaceList.Lesson> lessons,
  ) {
    if (lessonFilter.trim().isNotEmpty) {
      final filtered =
          lessons
              .where(
                (l) => l.lessonName.toLowerCase().contains(
                  lessonFilter.trim().toLowerCase(),
                ),
              )
              .toList();
      if (filtered.isNotEmpty) lessons = filtered;
    }

    if (selectedDateRange != null) {
      lessons =
          lessons.where((lesson) {
            return lesson.sessions.any((s) {
              final d = DateTime.parse(s.sessionDate);
              return !d.isBefore(selectedDateRange!.start) &&
                  !d.isAfter(selectedDateRange!.end);
            });
          }).toList();
    }
    return lessons;
  }

  Future<void> _pickDateRange() async {
    final now = DateTime.now();
    final picked = await showDateRangePicker(
      context: context,
      firstDate: DateTime(now.year - 5),
      lastDate: now,
      initialDateRange: selectedDateRange,
    );
    if (picked != null) setState(() => selectedDateRange = picked);
  }

  Future<void> _refresh() async {
    await Future.delayed(const Duration(milliseconds: 500));
    setState(() {
      selectedDateRange = null;
      lessonFilter = '';
    });
    _scrollController.animateTo(
      0,
      duration: const Duration(milliseconds: 300),
      curve: Curves.easeOut,
    );
  }

  @override
  Widget build(BuildContext context) {
    final colors = Theme.of(context).colorScheme;
    if (teacherEmail == null) {
      return Scaffold(
        appBar: AppBar(title: const Text("Yoklama Listesi")),
        body: const Center(child: CircularProgressIndicator()),
      );
    }

    return Scaffold(
      appBar: AppBar(
        title: const Text("Yoklama Listesi"),
        actions: [
          IconButton(
            icon: const Icon(Icons.filter_alt_outlined),
            onPressed: _pickDateRange,
          ),
        ],
      ),
      body: RefreshIndicator(
        onRefresh: _refresh,
        child: FutureBuilder<List<GetAttendaceList.Lesson>>(
          future: _lessonsFuture,
          builder: (_, snap) {
            if (snap.connectionState == ConnectionState.waiting) {
              return const Center(child: CircularProgressIndicator());
            }
            if (snap.hasError) {
              return Center(child: Text("Hata: ${snap.error}"));
            }

            var lessons = snap.data ?? [];
            lessons = _applyFilters(lessons);

            if (lessons.isEmpty) {
              return const Center(child: Text("Henüz veri yok."));
            }

            return Column(
              children: [
                Padding(
                  padding: const EdgeInsets.all(16),
                  child: TextField(
                    decoration: const InputDecoration(
                      prefixIcon: Icon(Icons.search),
                      labelText: 'Ders adına göre filtrele',
                      border: OutlineInputBorder(),
                    ),
                    onChanged: (v) => setState(() => lessonFilter = v),
                  ),
                ),
                Expanded(
                  child: ListView.separated(
                    controller: _scrollController,
                    padding: const EdgeInsets.all(16),
                    physics: const AlwaysScrollableScrollPhysics(), // EKLENDİ
                    itemCount: lessons.length,
                    separatorBuilder: (_, __) => const SizedBox(height: 12),
                    itemBuilder: (_, i) => _buildLessonCard(lessons[i], colors),
                  ),
                ),
              ],
            );
          },
        ),
      ),
    );
  }

  Widget _buildLessonCard(GetAttendaceList.Lesson lesson, ColorScheme colors) {
    final sessions = _groupSessions(lesson.sessions);
    final count = sessions.length;
    final name =
        lesson.lessonName.isNotEmpty ? lesson.lessonName : 'İsimsiz Ders';

    return Card(
      margin: const EdgeInsets.only(bottom: 16),
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(16)),
      elevation: 4,
      child: ExpansionTile(
        leading: CircleAvatar(
          backgroundColor: colors.primaryContainer,
          child: Text(
            name[0],
            style: TextStyle(
              fontSize: 24,
              fontWeight: FontWeight.w600,
              color: colors.onPrimaryContainer,
            ),
          ),
        ),
        title: Text(
          name,
          style: TextStyle(
            fontSize: 20,
            fontWeight: FontWeight.w600,
            color: colors.onSurface,
          ),
        ),
        subtitle: Text(
          "$count Yoklama Kaydı",
          style: TextStyle(color: Colors.grey[500]),
        ),
        childrenPadding: const EdgeInsets.symmetric(
          horizontal: 16,
          vertical: 8,
        ),
        children: [
          if (count > 0)
            Row(
              mainAxisAlignment: MainAxisAlignment.end,
              children: [_buildPdfButton(lesson)],
            ),
          if (count > 0)
            ...sessions.map((s) => _buildSessionTile(s, name)).toList()
          else
            ListTile(
              leading: Icon(Icons.info_outline, color: colors.onSurface),
              title: const Text("Henüz yoklama kaydı bulunmuyor"),
            ),
        ],
      ),
    );
  }

  Widget _buildPdfButton(GetAttendaceList.Lesson lesson) {
    return OutlinedButton.icon(
      onPressed: () => _generatePdf(lesson),
      icon: Icon(
        Icons.picture_as_pdf,
        color: Theme.of(context).colorScheme.error,
      ),
      label: Text(
        "PDF İndir",
        style: TextStyle(color: Theme.of(context).colorScheme.error),
      ),
      style: OutlinedButton.styleFrom(
        side: BorderSide(color: Theme.of(context).colorScheme.error),
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
        padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 8),
        elevation: 2,
      ),
    );
  }

  Widget _buildSessionTile(
    GetAttendaceList.Session session,
    String lessonName,
  ) {
    final start = session.startTime.substring(0, 5);
    final end = session.endTime.substring(0, 5);
    final date = _formatDate(session.sessionDate);
    final cnt = session.attendances.length;

    return Card(
      margin: const EdgeInsets.only(bottom: 8),
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      elevation: 4,
      child: ExpansionTile(
        leading: const Icon(Icons.schedule, size: 24),
        title: Text(
          "$date ($start - $end)",
          style: const TextStyle(fontWeight: FontWeight.w500),
        ),
        subtitle: Text(
          "$cnt Kayıtlı öğrenci",
          style: TextStyle(color: Colors.grey[500]),
        ),
        children: [
          Row(
            mainAxisAlignment: MainAxisAlignment.end,
            children: [
              OutlinedButton.icon(
                onPressed: () => _generatePdfForSession(session, lessonName),
                icon: Icon(
                  Icons.download,
                  color: Theme.of(context).colorScheme.secondary,
                ),
                label: Text(
                  "PDF",
                  style: TextStyle(
                    color: Theme.of(context).colorScheme.secondary,
                  ),
                ),
                style: OutlinedButton.styleFrom(
                  side: BorderSide(
                    color: Theme.of(context).colorScheme.secondary,
                  ),
                  shape: RoundedRectangleBorder(
                    borderRadius: BorderRadius.circular(12),
                  ),
                  padding: const EdgeInsets.symmetric(
                    horizontal: 16,
                    vertical: 8,
                  ),
                  elevation: 2,
                ),
              ),
            ],
          ),
          ...session.attendances.map(_buildAttendanceTile).toList(),
        ],
      ),
    );
  }

  Widget _buildAttendanceTile(GetAttendaceList.Attendance a) {
    final status = _statusText(a.status);
    return Card(
      margin: const EdgeInsets.only(bottom: 8),
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      elevation: 4,
      child: ListTile(
        leading: CircleAvatar(
          backgroundColor: Colors.blueAccent,
          child: Text(
            a.student.fullName[0],
            style: const TextStyle(color: Colors.white),
          ),
        ),
        title: Text(
          a.student.fullName,
          style: const TextStyle(fontWeight: FontWeight.bold),
        ),
        subtitle: Text(
          "Durum: $status",
          style: const TextStyle(color: Colors.grey),
        ),
        trailing:
            a.explanation != null ? Text("Açıklama: ${a.explanation}") : null,
      ),
    );
  }

  Future<void> _generatePdf(GetAttendaceList.Lesson l) async {
    await PdfService.generateLessonPdf(l);
  }

  Future<void> _generatePdfForSession(
    GetAttendaceList.Session s,
    String lessonName,
  ) async {
    await PdfService.generateSessionPdf(s, lessonName, teacherName ?? '-');
  }

  String _statusText(String s) {
    switch (s) {
      case 'Present':
        return 'Katılım';
      case 'Excused':
        return 'İzinli';
      case 'Absent':
        return 'Yok';
      default:
        return s;
    }
  }

  String _formatDate(String dt) {
    final m = RegExp(r'^(\d{4}-\d{2}-\d{2})T').firstMatch(dt)?.group(1);
    if (m != null) {
      final d = DateFormat('yyyy-MM-dd').parse(m);
      return DateFormat('dd-MM-yyyy').format(d);
    }
    return dt;
  }

  List<GetAttendaceList.Session> _groupSessions(
    List<GetAttendaceList.Session> list,
  ) {
    final map = <String, GetAttendaceList.Session>{};
    for (var s in list) {
      final key = "${s.startTime}-${s.endTime}";
      if (!map.containsKey(key)) {
        map[key] = GetAttendaceList.Session(
          sessionDate: s.sessionDate,
          startTime: s.startTime,
          endTime: s.endTime,
          attendances: List.from(s.attendances),
        );
      } else {
        map[key]!.attendances.addAll(s.attendances);
      }
    }
    return map.values.toList();
  }
}
