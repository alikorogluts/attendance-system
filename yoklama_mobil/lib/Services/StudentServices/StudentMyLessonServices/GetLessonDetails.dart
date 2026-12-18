import 'dart:convert';
import 'dart:io';
import 'package:http/io_client.dart';
import 'package:yoklama_mobil/Models/StudentModel/AttendanceDetailModel.dart';
import 'package:yoklama_mobil/connection/connectionstring.dart';

Future<List<AttendanceDetailModel>> getLessonDetails(
  int studentLessonId,
) async {
  final client =
      HttpClient()..badCertificateCallback = (cert, host, port) => true;
  final ioClient = IOClient(client);
  var connection = Connection();
  final url = Uri.parse(
    '${connection.url}/api/Student/GetStudentMyLessonDetails?studentLessonId=$studentLessonId',
  );

  final response = await ioClient.get(
    url,
    headers: {
      'Content-Type': 'application/json',
      'X-API-KEY': '${connection.key}',
    },
  );

  if (response.statusCode == 200) {
    final List<dynamic> data = jsonDecode(response.body);
    return data.map((e) => AttendanceDetailModel.fromJson(e)).toList();
  } else {
    throw Exception('Detaylar yüklenirken hata: ${response.statusCode}');
  }
}
