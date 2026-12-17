import 'dart:convert';

import 'package:yoklama_mobil/Services/api.dart';

Future<Map<String, dynamic>?> createLesson(
  String email,
  String lessonName,
  int totalWeeks,
  int sessionsPerWeek,
  int maxAbsence,
) async {

  final url = Uri.parse('$apiBase/api/Teacher/CreateLesson');

  try {
    final response = await apiClient.post(
      url,
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({
        'email': email,
        'lessonName': lessonName,
        'totalWeeks': totalWeeks,
        'sessionsPerWeek': sessionsPerWeek,
        'maxAbsence': maxAbsence,
      }),
    );

    if (response.statusCode == 200) {
      final data = jsonDecode(response.body);
      return data;
    } else {
      print('Hata: ${response.statusCode}, ${response.body}');
      return null;
    }
  } catch (e) {
    print('İstek başarısız: $e');
    return null;
  }
}
