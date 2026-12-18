import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:yoklama_mobil/Screen/Student/StudentMainScreen.dart';

void main() {
  testWidgets('Student opens their own history without sending a student ID', (tester) async {
    final client = MockClient((request) async {
      expect(request.url.queryParameters.containsKey('studentId'), isFalse);
      if (request.url.path.endsWith('/GetMyLesson')) {
        return http.Response('[{"name":"Math","studentLessonId":7,"absenceCount":1,"maxAbsence":4}]', 200);
      }
      expect(request.url.queryParameters['studentLessonId'], '7');
      return http.Response('[{"sessionDate":"2026-10-01","lessonPeriod":1,"status":"Absent"}]', 200);
    });
    await tester.pumpWidget(MaterialApp(home: StudentMainScreen(client: client)));
    await tester.pumpAndSettle();
    await tester.tap(find.text('Math'));
    await tester.pumpAndSettle();
    expect(find.text('Yok'), findsOneWidget);
    client.close();
  });
}
