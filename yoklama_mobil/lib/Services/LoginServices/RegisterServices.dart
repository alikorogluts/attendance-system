import 'dart:convert';

import 'package:yoklama_mobil/Services/api.dart';

Future<int> register(String email, String password, String fullName, String code) async {


  // Android emülatörü için localhost yerine 10.0.2.2 kullanılmalı
  final url = Uri.parse('$apiBase/api/Acount/Register');

  try {
    final response = await apiClient.post(
      url,
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({
        'email': email,
        'password': password,
        'fullName': fullName,
        'code': code,
      }),
    );

    if (response.statusCode == 200) {
      final data = jsonDecode(response.body);

      print('Giriş başarılı: $data');
    } else {
      print('Hata: ${response.statusCode}, ${response.body}');
    }
    return response.statusCode;
  } catch (e) {
    print('İstek başarısız: $e');
    return -1;
  }
}
