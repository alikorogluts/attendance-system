import 'dart:convert';
import 'package:shared_preferences/shared_preferences.dart';
import 'package:yoklama_mobil/Services/api.dart';

Future<Map<String, dynamic>?> sessionCheck() async {
  try {
    final response = await apiClient.get(Uri.parse('$apiBase/api/Acount/CheckSession'));
    if (response.statusCode == 200) return jsonDecode(response.body);
    if (response.statusCode == 401) await sessionStorage.delete(key: tokenKey);
  } catch (_) {
    return null;
  }
  return null;
}

Future<void> logout() async {
  try {
    await apiClient.post(Uri.parse('$apiBase/api/Acount/Logout')).timeout(const Duration(seconds: 5));
  } catch (_) {
    // Offline logout clears the device. The server session expires independently.
  } finally {
    await sessionStorage.delete(key: tokenKey);
    final prefs = await SharedPreferences.getInstance();
    for (final key in ['user_mail', 'user_role', 'user_name']) {
      await prefs.remove(key);
    }
  }
}
