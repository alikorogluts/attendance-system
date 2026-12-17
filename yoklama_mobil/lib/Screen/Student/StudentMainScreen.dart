import 'package:yoklama_mobil/Services/LoginServices/SessionServices.dart';
import 'package:yoklama_mobil/Screen/Login/LoginScreen.dart';
import 'package:flutter/material.dart';

class StudentMainScreen extends StatelessWidget {
  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text("Öğrenci Paneli"), actions: [
        IconButton(icon: const Icon(Icons.logout), onPressed: () async {
          await logout();
          if (context.mounted) {
            Navigator.pushAndRemoveUntil(context, MaterialPageRoute(builder: (_) => const LoginScreen()), (_) => false);
          }
        })
      ]),
      body: Center(child: Text("Hoş geldiniz, Öğrenci!")),
    );
  }
}
