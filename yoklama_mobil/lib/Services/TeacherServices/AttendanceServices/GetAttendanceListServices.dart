// getAttendanceListServices.dart
import 'dart:convert';


import 'package:yoklama_mobil/Services/api.dart';
import 'package:yoklama_mobil/Models/GetAttendanceListModel.dart'
    as GetAttendaceList;

Future<List<GetAttendaceList.Lesson>> getAttendaceList(
  String teacherEmail,
) async {


  final url = Uri.parse(
    '$apiBase/api/Teacher/GetAttendancesByTeacher/${Uri.encodeComponent(teacherEmail)}',
  );

  try {
    final response = await apiClient.get(
      url,
      headers: {'Content-Type': 'application/json'},
    );

    if (response.statusCode == 200) {
      final List<dynamic> data = jsonDecode(response.body);
      return data
          .map((lesson) => GetAttendaceList.Lesson.fromJson(lesson))
          .toList();
    } else if (response.statusCode == 404) {
      return [];
    } else {
      throw Exception('Yoklama kayıtları alınamadı.');
    }
  } catch (_) {
    throw Exception('Yoklama servisine bağlanılamadı.');
  }
}
