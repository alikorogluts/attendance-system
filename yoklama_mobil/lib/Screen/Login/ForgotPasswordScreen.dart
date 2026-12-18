import 'package:flutter/material.dart';
import 'dart:ui';
import 'package:yoklama_mobil/Services/LoginServices/ForgetPasswordService.dart';
import 'LoginScreen.dart'; // <-- Login ekranı dosya adını doğru verdiğinden emin ol

class ForgotPasswordScreen extends StatefulWidget {
  const ForgotPasswordScreen({super.key});

  @override
  _ForgotPasswordScreenState createState() => _ForgotPasswordScreenState();
}

class _ForgotPasswordScreenState extends State<ForgotPasswordScreen> {
  final TextEditingController _emailController = TextEditingController();
  String _emailError = '';
  String _errorMessage = '';
  String _successMessage = '';
  bool _isLoading = false;

  bool _isValidEmail(String email) {
    return RegExp(r'@(ogrenci\.)?artvin\.edu\.tr$').hasMatch(email);
  }

  void _sendResetCode() async {
    setState(() {
      _emailError =
          _emailController.text.isEmpty
              ? 'E-posta boş olamaz'
              : (!_isValidEmail(_emailController.text)
                  ? 'Geçersiz e-posta formatı'
                  : '');
      _errorMessage = '';
      _successMessage = '';
    });

    if (_emailError.isEmpty) {
      setState(() {
        _isLoading = true;
      });

      String responseMessage = await forgetPassword(_emailController.text);

      setState(() {
        _isLoading = false;
        if (responseMessage.contains("başarıyla gönderildi")) {
          _successMessage = responseMessage;

          // Başarılıysa 2 saniye bekleyip LoginScreen'e yönlendir
          Future.delayed(const Duration(seconds: 1), () {
            Navigator.pushReplacement(
              context,
              MaterialPageRoute(builder: (context) => const LoginScreen()),
            );
          });
        } else {
          _errorMessage = responseMessage;
        }
      });
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Container(
        decoration: const BoxDecoration(
          image: DecorationImage(
            image: AssetImage('assets/background.jpg'),
            fit: BoxFit.fill,
          ),
        ),
        child: LayoutBuilder(
          builder: (context, constraints) {
            return SingleChildScrollView(
              padding: EdgeInsets.only(
                bottom: MediaQuery.of(context).viewInsets.bottom,
              ),
              child: ConstrainedBox(
                constraints: BoxConstraints(minHeight: constraints.maxHeight),
                child: IntrinsicHeight(
                  child: BackdropFilter(
                    filter: ImageFilter.blur(sigmaX: 10, sigmaY: 10),
                    child: Container(
                      color: Colors.black.withOpacity(0.3),
                      child: Center(
                        child: Container(
                          width: MediaQuery.of(context).size.width * 0.9,
                          padding: const EdgeInsets.all(25),
                          margin: const EdgeInsets.all(20),
                          decoration: BoxDecoration(
                            color: Colors.white.withOpacity(0.2),
                            borderRadius: BorderRadius.circular(25),
                          ),
                          child: Column(
                            mainAxisSize: MainAxisSize.min,
                            children: [
                              _buildTextField(
                                _emailController,
                                'E-posta adresinizi girin',
                                Icons.email,
                                _emailError,
                                isEmail: true,
                              ),
                              const SizedBox(height: 30),

                              if (_errorMessage.isNotEmpty)
                                Padding(
                                  padding: const EdgeInsets.only(bottom: 15),
                                  child: Text(
                                    _errorMessage,
                                    style: const TextStyle(
                                      color: Colors.red,
                                      fontSize: 14,
                                    ),
                                    textAlign: TextAlign.center,
                                  ),
                                ),

                              if (_successMessage.isNotEmpty)
                                Padding(
                                  padding: const EdgeInsets.only(bottom: 15),
                                  child: Text(
                                    _successMessage,
                                    style: const TextStyle(
                                      color: Colors.green,
                                      fontSize: 14,
                                    ),
                                    textAlign: TextAlign.center,
                                  ),
                                ),

                              if (_isLoading) const CircularProgressIndicator(),

                              const SizedBox(height: 15),

                              ElevatedButton(
                                onPressed: _isLoading ? null : _sendResetCode,
                                style: ElevatedButton.styleFrom(
                                  backgroundColor: Colors.white.withOpacity(
                                    0.9,
                                  ),
                                  foregroundColor: Colors.blue[800],
                                  minimumSize: const Size(double.infinity, 50),
                                  shape: RoundedRectangleBorder(
                                    borderRadius: BorderRadius.circular(30),
                                  ),
                                  elevation: 5,
                                ),
                                child: const Text(
                                  'Şifre Sıfırlama Kodu Gönder',
                                  style: TextStyle(
                                    fontSize: 16,
                                    fontWeight: FontWeight.bold,
                                  ),
                                ),
                              ),
                            ],
                          ),
                        ),
                      ),
                    ),
                  ),
                ),
              ),
            );
          },
        ),
      ),
    );
  }

  Widget _buildTextField(
    TextEditingController controller,
    String hint,
    IconData icon,
    String errorText, {
    bool isEmail = false,
  }) {
    return TextField(
      controller: controller,
      keyboardType: isEmail ? TextInputType.emailAddress : TextInputType.text,
      decoration: InputDecoration(
        hintText: hint,
        prefixIcon: Icon(icon, color: Colors.white.withOpacity(0.7)),
        border: OutlineInputBorder(
          borderRadius: BorderRadius.circular(30),
          borderSide: BorderSide.none,
        ),
        filled: true,
        fillColor: Colors.white.withOpacity(0.1),
        errorText: errorText.isNotEmpty ? errorText : null,
      ),
      style: const TextStyle(color: Colors.white),
    );
  }
}
