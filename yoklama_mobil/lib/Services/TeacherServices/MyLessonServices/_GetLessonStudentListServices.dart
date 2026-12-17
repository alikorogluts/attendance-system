import 'dart:convert';


import 'package:yoklama_mobil/Services/api.dart';

import 'package:yoklama_mobil/Models/GetLessonStudentListModel.dart'
    as GetLessonStudentList; // Alias for LessonModel

Future<List<GetLessonStudentList.StudentLesson>> getLessonStudentList(
  int lessonId,
) async {
  // Using the alias for LessonModel


  final url = Uri.parse(
    '$apiBase/api/Teacher/GetLessonStudentList?LessonId=$lessonId',
  );

  try {
    final response = await apiClient.get(
      url,
      headers: {'Content-Type': 'application/json'},
    );

    if (response.statusCode == 200) {
      final List<dynamic> data = jsonDecode(response.body);
      return data
          .map((lesson) => GetLessonStudentList.StudentLesson.fromJson(lesson))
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
