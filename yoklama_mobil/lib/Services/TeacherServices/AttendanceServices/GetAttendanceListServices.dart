// getAttendanceListServices.dart
import 'dart:convert';
import 'dart:io';

import 'package:http/io_client.dart';
import 'package:yoklama_mobil/Models/TeacherModel/GetAttendanceListModel.dart'
    as GetAttendaceList;
import 'package:yoklama_mobil/connection/connectionstring.dart';

Future<List<GetAttendaceList.Lesson>> getAttendaceList(
  String teacherEmail,
) async {
  final HttpClient client = HttpClient();
  client.badCertificateCallback =
      (X509Certificate cert, String host, int port) => true;
  final ioClient = IOClient(client);
  var connection = Connection();

  final url = Uri.parse(
    '${connection.url}/api/Teacher/GetAttendancesByTeacher/$teacherEmail',
  );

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
          .map((lesson) => GetAttendaceList.Lesson.fromJson(lesson))
          .toList();
    } else if (response.statusCode == 404) {
      final errorMessage = response.body;
      print('Hata: $errorMessage');
      throw errorMessage; // sadece mesajı fırlat
    } else {
      print('Beklenmeyen hata: ${response.statusCode}, ${response.body}');
      throw 'Beklenmeyen bir hata oluştu';
    }
  } catch (e) {
    print('İstek başarısız: $e');
    throw e; // sadece e'yi fırlat
  }
}
