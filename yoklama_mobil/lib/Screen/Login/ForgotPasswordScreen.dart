import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:yoklama_mobil/Services/api.dart';

class ForgotPasswordScreen extends StatefulWidget {
  const ForgotPasswordScreen({super.key});

  @override
  State<ForgotPasswordScreen> createState() => _ForgotPasswordScreenState();
}

class _ForgotPasswordScreenState extends State<ForgotPasswordScreen> {
  final email = TextEditingController();
  final code = TextEditingController();
  final password = TextEditingController();
  bool sent = false;
  bool busy = false;
  String? message;

  Future<void> submit() async {
    if (busy) return;
    final address = email.text.trim().toLowerCase();
    if (!RegExp(r'^[^@\s]+@(ogrenci\.)?artvin\.edu\.tr$').hasMatch(address)) {
      setState(() => message = 'Üniversite e-posta adresinizi girin.');
      return;
    }
    if (sent && (!RegExp(r'^\d{6}$').hasMatch(code.text) || password.text.length < 10 || password.text.length > 128)) {
      setState(() => message = '6 haneli kod ve 10–128 karakterli yeni şifre girin.');
      return;
    }
    setState(() { busy = true; message = null; });
    try {
      final path = sent ? 'ResetPassword' : 'ForgetPassword';
      final body = {'email': address, if (sent) 'code': code.text, if (sent) 'newPassword': password.text};
      final response = await apiClient.post(Uri.parse('$apiBase/api/Acount/$path'),
          headers: {'Content-Type': 'application/json'}, body: jsonEncode(body));
      if (!mounted) return;
      if (response.statusCode == 204 && sent) {
        Navigator.pop(context);
        return;
      }
      setState(() {
        if (response.statusCode == 200 && !sent) {
          sent = true;
          message = 'Kayıtlı adresinize gelen kodu girin.';
        } else {
          message = response.statusCode == 429 ? 'Lütfen bir süre bekleyip tekrar deneyin.' : 'İşlem tamamlanamadı. Kodunuzu kontrol edin.';
        }
      });
    } catch (_) {
      if (mounted) setState(() => message = 'Bağlantı kurulamadı.');
    } finally {
      if (mounted) setState(() => busy = false);
    }
  }

  @override
  void dispose() {
    email.dispose();
    code.dispose();
    password.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) => Scaffold(
    appBar: AppBar(title: const Text('Şifremi unuttum')),
    body: ListView(padding: const EdgeInsets.all(24), children: [
      TextField(controller: email, enabled: !sent && !busy, keyboardType: TextInputType.emailAddress,
          decoration: const InputDecoration(labelText: 'E-posta')),
      if (sent) ...[
        TextField(controller: code, keyboardType: TextInputType.number,
            maxLength: 6, decoration: const InputDecoration(labelText: 'Doğrulama kodu')),
        TextField(controller: password, obscureText: true,
            decoration: const InputDecoration(labelText: 'Yeni şifre')),
        TextButton(onPressed: busy ? null : () => setState(() { sent = false; code.clear(); password.clear(); message = null; }),
            child: const Text('Yeni kod iste')),
      ],
      const SizedBox(height: 16),
      FilledButton(onPressed: busy ? null : submit, child: Text(sent ? 'Şifreyi değiştir' : 'Kod gönder')),
      if (message != null) Padding(padding: const EdgeInsets.all(12), child: Text(message!)),
    ]),
  );
}
