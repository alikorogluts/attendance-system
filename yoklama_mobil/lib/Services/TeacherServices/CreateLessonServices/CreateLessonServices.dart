import 'dart:convert';
import 'dart:io';
import 'package:http/io_client.dart';
import 'package:yoklama_mobil/connection/connectionstring.dart';

Future<Map<String, dynamic>?> createLesson(
  String email,
  String lessonName,
  int totalWeeks,
  int sessionsPerWeek,
  int maxAbsence,
) async {
  final HttpClient client = HttpClient();
  client.badCertificateCallback =
      (X509Certificate cert, String host, int port) => true;
  final ioClient = IOClient(client);
  var connection = Connection();
  final url = Uri.parse('${connection.url}/api/Teacher/CreateLesson');

  try {
    final response = await ioClient.post(
      url,
      headers: {
        'Content-Type': 'application/json',
        'X-API-KEY': '${connection.key}',
      },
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
