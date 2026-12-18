import 'dart:convert';
import 'dart:io';

import 'package:http/io_client.dart';

import 'package:yoklama_mobil/Models/TeacherModel/LessonModel.dart'
    as LessonModel;
import 'package:yoklama_mobil/connection/connectionstring.dart'; // Alias for LessonModel

Future<List<LessonModel.Lesson>> getLessons(String email) async {
  // Using the alias for LessonModel
  final HttpClient client = HttpClient();
  client.badCertificateCallback =
      (X509Certificate cert, String host, int port) => true;
  final ioClient = IOClient(client);
  var connection = Connection();

  final url = Uri.parse('${connection.url}/api/Teacher/GetLesson?email=$email');

  try {
    final response = await ioClient.get(
      url,
      headers: {
        'Content-Type': 'application/json',
        'X-API-KEY': '${connection.key}',
      },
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
