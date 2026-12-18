import 'dart:convert';
import 'dart:io';
import 'package:http/io_client.dart';
import 'package:yoklama_mobil/Models/StudentModel/RegisterLessonModel.dart'
    as GetLessonList;
import 'package:yoklama_mobil/connection/connectionstring.dart';

Future<GetLessonList.RegisterLessonResponseModel> registerLesson(
  int studentId,
  String uniqueCode,
) async {
  final HttpClient client = HttpClient();
  client.badCertificateCallback =
      (X509Certificate cert, String host, int port) => true;
  final ioClient = IOClient(client);
  var connection = Connection();

  final url = Uri.parse('${connection.url}/api/Student/RegisterLesson');

  try {
    final response = await ioClient.post(
      url,
      headers: {
        'Content-Type': 'application/json',
        'X-API-KEY': '${connection.key}',
      },
      body: jsonEncode({"studentId": studentId, "uniqueCode": uniqueCode}),
    );

    if (response.statusCode == 200) {
      final jsonData = jsonDecode(response.body);
      return GetLessonList.RegisterLessonResponseModel.fromJson(jsonData);
    } else if (response.statusCode == 404) {
      return GetLessonList.RegisterLessonResponseModel(
        success: false,
        message: "Ders bulunamadı.",
      );
    } else if (response.statusCode == 409) {
      return GetLessonList.RegisterLessonResponseModel(
        success: false,
        message: "Öğrenci zaten bu derse kayıtlı.",
      );
    } else {
      return GetLessonList.RegisterLessonResponseModel(
        success: false,
        message: "Beklenmeyen hata: ${response.statusCode}",
      );
    }
  } catch (e) {
    return GetLessonList.RegisterLessonResponseModel(
      success: false,
      message: "İstek başarısız: $e",
    );
  }
}
