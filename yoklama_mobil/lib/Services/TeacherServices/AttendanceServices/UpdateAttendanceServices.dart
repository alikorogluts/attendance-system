import 'dart:convert';

import 'package:yoklama_mobil/Services/api.dart';

Future<Map<String, dynamic>?> updateAttendance(
  int attendanceId,
  int status,
  String explanation,
) async {

  final url = Uri.parse('$apiBase/api/Teacher/UpdateAttendance');

  try {
    final response = await apiClient.put(
      url,
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({
        'attendanceId': attendanceId,
        'status': status,
        'explanation': explanation,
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
