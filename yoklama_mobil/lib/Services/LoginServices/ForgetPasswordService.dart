import 'dart:convert';
import 'dart:io';
import 'package:firebase_messaging/firebase_messaging.dart';
import 'package:flutter/material.dart';
import 'package:http/io_client.dart';
import 'package:yoklama_mobil/Screen/Teacher/TeacherMainScreen.dart';
import 'package:yoklama_mobil/Screen/Student/StudentMainScreen.dart';

import 'package:shared_preferences/shared_preferences.dart';
import 'package:yoklama_mobil/connection/connectionstring.dart';

Future<String> forgetPassword(String email) async {
  final HttpClient client = HttpClient();
  client.badCertificateCallback =
      (X509Certificate cert, String host, int port) => true;

  final ioClient = IOClient(client);
  var connection = Connection();
  final url = Uri.parse('${connection.url}/api/Account/ForgetPassword');

  try {
    final response = await ioClient.post(
      url,
      headers: {
        'Content-Type': 'application/json',
        'X-API-KEY': '${connection.key}',
      },
      body: jsonEncode({'email': email}),
    );

    final Map<String, dynamic> data = jsonDecode(response.body);

    if (response.statusCode == 200) {
      return data["message"] ?? "Şifre sıfırlama kodu gönderildi.";
    } else {
      return data["message"] ?? "Hata oluştu: ${response.statusCode}";
    }
  } catch (e) {
    return "İstek başarısız: $e";
  }
}
