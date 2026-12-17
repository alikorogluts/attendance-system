import 'dart:convert';
import 'package:yoklama_mobil/Services/api.dart';

Future<bool> sendCode(String email) async {
  try {
    final response = await apiClient.post(
      Uri.parse('$apiBase/api/Acount/SendCode'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({'email': email}),
    );
    return response.statusCode == 200;
  } catch (_) {
    return false;
  }
}
