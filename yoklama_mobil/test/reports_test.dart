import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:yoklama_mobil/Models/GetAttendanceListModel.dart';
import 'package:yoklama_mobil/Screen/Teacher/_partialScreen/ReportsScreen.dart';

void main() {
  final entry = Attendance(attendanceId: 1, student: Student(studentId: 1, fullName: '=SUM(1;2)'),
    status: 'Present', startTime: '09:00', endTime: '10:00');
  Session session(String date) => Session(sessionDate: date, startTime: '09:00', endTime: '10:00', attendances: [entry]);
  final source = [Lesson(lessonId: 1, lessonName: 'Yazılım', sessions: [session('2025-05-01T10:00:00'), session('2025-05-02T10:00:00')])];

  test('date filtering includes final day and excludes unrelated sessions', () {
    final filtered = filterReports(source, 'yazılım', DateTimeRange(start: DateTime(2025, 5, 2), end: DateTime(2025, 5, 2)));
    expect(filtered.single.sessions.single.sessionDate, '2025-05-02T10:00:00');
    expect(filterReports(source, 'missing', null), isEmpty);
    expect(source.single.sessions.length, 2);
  });

  test('CSV protects formula prefixes and includes only filtered records', () {
    final filtered = filterReports(source, '', DateTimeRange(start: DateTime(2025, 5, 2), end: DateTime(2025, 5, 2)));
    final csv = reportCsv(filtered);
    expect(csv, contains("'=SUM(1;2)"));
    expect(csv, isNot(contains('2025-05-01')));
  });
}
