import 'dart:convert';


import 'package:yoklama_mobil/Services/api.dart';

import 'package:yoklama_mobil/Models/LessonModel.dart'
    as LessonModel; // Alias for LessonModel

Future<List<LessonModel.Lesson>> getLessons(String email) async {
  // Using the alias for LessonModel


  final url = Uri.parse(
    '$apiBase/api/Teacher/GetLesson?email=$email',
  );

  try {
    final response = await apiClient.get(
      url,
      headers: {'Content-Type': 'application/json'},
    );

    if (response.statusCode == 200) {
      final List<dynamic> data = jsonDecode(response.body);
      return data
          .map((lesson) => LessonModel.Lesson.fromJson(lesson))
          .toList(); // Use the alias here
    } else {
      print('Hata: ${response.statusCode}, ${response.body}');
      throw Exception('Failed to load lessons');
    }
  } catch (e) {
    print('İstek başarısız: $e');
    throw Exception('Network error');
  }
}
