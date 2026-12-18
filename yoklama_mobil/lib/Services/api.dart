import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:http/http.dart' as http;

const apiBase = String.fromEnvironment('API_BASE_URL', defaultValue: 'https://10.0.2.2:7170');
const sessionStorage = FlutterSecureStorage();
const tokenKey = 'attendance.session.v1';

final apiClient = SessionClient(http.Client(), () => sessionStorage.read(key: tokenKey));

class SessionClient extends http.BaseClient {
  final http.Client inner;
  final Future<String?> Function() readToken;
  SessionClient(this.inner, this.readToken);

  @override
  Future<http.StreamedResponse> send(http.BaseRequest request) async {
    if (request.url.scheme != 'https' || request.url.origin != Uri.parse(apiBase).origin) {
      throw http.ClientException('Unexpected API origin');
    }
    request.followRedirects = false;
    if (!const ['/api/Acount/Login', '/api/Acount/Register', '/api/Acount/SendCode', '/api/Acount/ForgetPassword', '/api/Acount/ResetPassword'].contains(request.url.path)) {
      final token = await readToken();
      if (token != null) request.headers['Authorization'] = 'Bearer $token';
    }
    return inner.send(request).timeout(const Duration(seconds: 25));
  }

  @override
  void close() => inner.close();
}
