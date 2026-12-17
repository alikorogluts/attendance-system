import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:yoklama_mobil/Services/api.dart';
import 'package:yoklama_mobil/main.dart';

void main() {
  test('Session credential stays on the trusted API and out of login requests', () async {
    final client = SessionClient(MockClient((request) async {
      final login = request.url.path.endsWith('/Login');
      expect(request.headers['Authorization'], login ? isNull : equals('Bearer sample'));
      return http.Response('{}', 200);
    }), () async => 'sample');
    await client.get(Uri.parse('$apiBase/api/Acount/CheckSession'));
    await client.post(Uri.parse('$apiBase/api/Acount/Login'));
    await expectLater(client.get(Uri.parse('https://example.invalid/api')), throwsA(isA<http.ClientException>()));
    client.close();
    expect(const MyApp(), isNotNull);
  });
}
