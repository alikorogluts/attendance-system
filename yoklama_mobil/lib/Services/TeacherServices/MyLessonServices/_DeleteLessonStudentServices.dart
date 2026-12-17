import 'dart:convert';

import 'package:yoklama_mobil/Services/api.dart';

Future<Map<String, dynamic>?> deleteLessonStudent(int id) async {

  final url = Uri.parse(
    '$apiBase/api/Teacher/DeleteLessonStudent?studentLessonId=$id',
  ); // Parametreyi URL'ye ekledik

  try {
    final response = await apiClient.delete(
      url,
      headers: {'Content-Type': 'application/json'},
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
