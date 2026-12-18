import 'package:flutter/material.dart';
import 'package:shared_preferences/shared_preferences.dart';
import 'package:yoklama_mobil/Models/StudentModel/RegisterLessonModel.dart';
import 'package:yoklama_mobil/Services/StudentServices/RegisterLessonServices/GetLessons.dart'
    as StudnetMyLessonScreen;
import 'package:yoklama_mobil/Services/StudentServices/RegisterLessonServices/RegisterLesson.dart'
    as RegisterLessonServices;

class RegisterLessonScreen extends StatefulWidget {
  const RegisterLessonScreen({Key? key}) : super(key: key);

  @override
  State<RegisterLessonScreen> createState() => _RegisterLessonScreenState();
}

class _RegisterLessonScreenState extends State<RegisterLessonScreen> {
  final TextEditingController _lessonCodeController = TextEditingController();
  late Future<List<RegisterLessonModel>> _lessonsFuture;
  bool _isLoading = false;

  @override
  void initState() {
    super.initState();
    _lessonsFuture = _loadLessons();
  }

  Future<List<RegisterLessonModel>> _loadLessons() async {
    final pref = await SharedPreferences.getInstance();
    String? email = pref.getString("user_mail");

    if (email != null) {
      String studentId = email.split("@").first;
      int? studentNumber = int.tryParse(studentId);
      if (studentNumber != null) {
        return await StudnetMyLessonScreen.getMyLessons(studentNumber);
      }
    }
    return [];
  }

  Future<void> _enrollLesson() async {
    if (_lessonCodeController.text.isEmpty) return;

    setState(() => _isLoading = true);
    try {
      final pref = await SharedPreferences.getInstance();
      String? email = pref.getString("user_mail");
      if (email == null) throw Exception("Kullanıcı maili bulunamadı.");
      int? studentId = int.tryParse(email.split("@").first);

      final response = await RegisterLessonServices.registerLesson(
        studentId!,
        _lessonCodeController.text,
      );

      String message = response.message ?? "İşlem tamamlandı";
      bool isSuccess = response.success ?? false;

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(message),
          backgroundColor: isSuccess ? Colors.green : Colors.red,
        ),
      );

      if (isSuccess) {
        _lessonCodeController.clear();
        _lessonsFuture = _loadLessons();
        setState(() {});
      }
    } catch (e) {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text("Bir hata oluştu: ${e.toString()}"),
          backgroundColor: Colors.red,
        ),
      );
    } finally {
      setState(() => _isLoading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: Colors.black87,
      body: RefreshIndicator(
        onRefresh: () async {
          _lessonsFuture = _loadLessons();
          setState(() {});
        },
        color: Colors.tealAccent,
        child: Padding(
          padding: const EdgeInsets.all(16.0),
          child: Column(
            children: [
              _buildRegistrationCard(),
              const SizedBox(height: 24),
              Expanded(
                child: FutureBuilder<List<RegisterLessonModel>>(
                  future: _lessonsFuture,
                  builder: (context, snapshot) {
                    if (snapshot.connectionState == ConnectionState.waiting) {
                      return _buildLoadingIndicator();
                    } else if (snapshot.hasError) {
                      return _buildErrorWidget(snapshot.error.toString());
                    }
                    final lessons = snapshot.data ?? [];
                    if (lessons.isEmpty) {
                      return Center(
                        child: Text(
                          'Kayıtlı ders bulunamadı',
                          style: TextStyle(
                            color: Colors.grey.shade400,
                            fontSize: 16,
                          ),
                        ),
                      );
                    }
                    return _buildLessonsList(lessons);
                  },
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildRegistrationCard() {
    return Container(
      decoration: BoxDecoration(
        borderRadius: BorderRadius.circular(15),
        color: Colors.grey[850],
        boxShadow: [
          BoxShadow(
            color: Colors.black54,
            spreadRadius: 2,
            blurRadius: 8,
            offset: const Offset(0, 2),
          ),
        ],
      ),
      child: Padding(
        padding: const EdgeInsets.all(20),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Icon(Icons.add_circle_outline, color: Colors.tealAccent),
                const SizedBox(width: 10),
                Text(
                  "Yeni Derse Katıl",
                  style: TextStyle(
                    fontSize: 20,
                    fontWeight: FontWeight.bold,
                    color: Colors.white,
                  ),
                ),
              ],
            ),
            const SizedBox(height: 20),
            TextField(
              controller: _lessonCodeController,
              style: const TextStyle(color: Colors.white),
              decoration: InputDecoration(
                labelText: "Ders Kodu",
                labelStyle: const TextStyle(color: Colors.grey),
                hintText: "Örn: JLTGZ4",
                hintStyle: const TextStyle(color: Colors.grey),
                enabledBorder: OutlineInputBorder(
                  borderRadius: BorderRadius.circular(10),
                  borderSide: const BorderSide(color: Colors.grey),
                ),
                focusedBorder: OutlineInputBorder(
                  borderRadius: BorderRadius.circular(10),
                  borderSide: const BorderSide(color: Colors.tealAccent),
                ),
                prefixIcon: const Icon(Icons.code, color: Colors.grey),
                fillColor: Colors.grey[900],
                filled: true,
              ),
            ),
            const SizedBox(height: 20),
            SizedBox(
              width: double.infinity,
              child: ElevatedButton(
                onPressed: _isLoading ? null : _enrollLesson,
                style: ElevatedButton.styleFrom(
                  padding: const EdgeInsets.symmetric(vertical: 16),
                  backgroundColor: Colors.tealAccent,
                  disabledBackgroundColor: Colors.grey,
                ),
                child:
                    _isLoading
                        ? const SizedBox(
                          width: 24,
                          height: 24,
                          child: CircularProgressIndicator(
                            color: Colors.black,
                            strokeWidth: 2,
                          ),
                        )
                        : const Text(
                          "Derse Katıl",
                          style: TextStyle(color: Colors.black),
                        ),
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildLessonsList(List<RegisterLessonModel> lessons) {
    return ListView.separated(
      physics: const AlwaysScrollableScrollPhysics(),
      itemCount: lessons.length,
      separatorBuilder: (_, __) => const SizedBox(height: 12),
      itemBuilder: (context, index) {
        final lesson = lessons[index];
        return LessonCard(lesson: lesson);
      },
    );
  }

  Widget _buildLoadingIndicator() {
    return const Center(
      child: CircularProgressIndicator(color: Colors.tealAccent),
    );
  }

  Widget _buildErrorWidget(String error) {
    return Center(
      child: Text(
        "Hata: $error",
        style: const TextStyle(color: Colors.redAccent),
      ),
    );
  }
}

class LessonCard extends StatelessWidget {
  final RegisterLessonModel lesson;

  const LessonCard({Key? key, required this.lesson}) : super(key: key);

  @override
  Widget build(BuildContext context) {
    final int remainingWeeks = lesson.totalWeeks - lesson.completedWeeks;
    final int remainingAbsence = lesson.maxAbsence - lesson.absenceCount;

    return Card(
      color: Colors.grey[800],
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              lesson.name,
              style: Theme.of(
                context,
              ).textTheme.titleLarge?.copyWith(color: Colors.white),
            ),
            const SizedBox(height: 8),
            LinearProgressIndicator(
              value:
                  lesson.totalWeeks > 0
                      ? lesson.completedWeeks / lesson.totalWeeks
                      : 0,
              backgroundColor: Colors.grey,
              color: Colors.tealAccent,
            ),
            const SizedBox(height: 12),
            Row(
              mainAxisAlignment: MainAxisAlignment.spaceBetween,
              children: [
                Text(
                  "Kalan Hafta: $remainingWeeks",
                  style: const TextStyle(color: Colors.white70),
                ),
                Text(
                  "Kalan Devamsızlık: $remainingAbsence",
                  style: TextStyle(
                    color: remainingAbsence > 1 ? Colors.green : Colors.red,
                  ),
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }
}
