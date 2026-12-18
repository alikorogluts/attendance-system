import 'package:firebase_core/firebase_core.dart';
import 'package:flutter/material.dart';
import 'package:shared_preferences/shared_preferences.dart';
import 'package:yoklama_mobil/Screen/Login/LoginScreen.dart';
import 'package:yoklama_mobil/Screen/Teacher/TeacherMainScreen.dart';
import 'package:yoklama_mobil/Services/LoginServices/SessionServices.dart';
import 'package:yoklama_mobil/Screen/Student/StudentMainScreen.dart';
import 'package:yoklama_mobil/Services/NotificationServices/NotificationService.dart';
import 'package:yoklama_mobil/firebase_options.dart';
import 'package:firebase_messaging/firebase_messaging.dart';

@pragma('vm:entry-point') // Çok önemli!
Future<void> firebaseMessagingBackgroundHandler(RemoteMessage message) async {
  await Firebase.initializeApp();
  print("🔔 Arka planda mesaj alındı: ${message.messageId}");
}

void main() async {
  WidgetsFlutterBinding.ensureInitialized();
  await Firebase.initializeApp(options: DefaultFirebaseOptions.currentPlatform);
  FirebaseMessaging.onBackgroundMessage(firebaseMessagingBackgroundHandler);

  runApp(const MyApp());
}

class MyApp extends StatefulWidget {
  const MyApp({super.key});

  @override
  State<MyApp> createState() => _MyAppState();
}

class _MyAppState extends State<MyApp> {
  Widget _defaultScreen = const Scaffold(
    body: Center(child: CircularProgressIndicator()),
  );

  @override
  void initState() {
    super.initState();
    _checkSession();
    NotificationService.initNotifications(context);
  }

  Future<void> _checkSession() async {
    SharedPreferences prefs = await SharedPreferences.getInstance();

    // Session kontrolü yap
    String? email = prefs.getString("user_email");
    String? role = prefs.getString("user_role");

    if (email == null || role == null) {
      // Eğer oturum bilgileri yoksa, giriş ekranına yönlendir
      _setLoginScreen();
      return;
    }

    // Eğer session doluysa API'ye gidip oturumu doğrula
    Map<String, dynamic>? response = await sessionCheck(email);

    if (response != null && response['message'] == "True") {
      String fetchedRole = response['role'] ?? "Student";

      setState(() {
        _defaultScreen =
            fetchedRole == "Teacher"
                ? TeacherMainScreen()
                : StudentMainScreen();
      });

      // Rolü güncelle (değişmiş olabilir)
      prefs.setString("user_role", fetchedRole);
    } else {
      _setLoginScreen();
    }
  }

  void _setLoginScreen() {
    setState(() {
      _defaultScreen = const LoginScreen();
    });
  }

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      debugShowCheckedModeBanner: false,
      theme: ThemeData.dark(),
      home: _defaultScreen,
    );
  }
}
