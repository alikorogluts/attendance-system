import 'package:flutter/material.dart';
import 'package:shared_preferences/shared_preferences.dart';
import 'package:yoklama_mobil/Models/StudentModel/RegisterLessonModel.dart';
import 'package:yoklama_mobil/Screen/Student/StudentMyLessonScreen/_GetAttendanceDetails.dart';
import 'package:yoklama_mobil/Services/StudentServices/RegisterLessonServices/GetLessons.dart'
    as LessonServices;

class StudentMyLessonsScreen extends StatefulWidget {
  const StudentMyLessonsScreen({Key? key}) : super(key: key);

  @override
  State<StudentMyLessonsScreen> createState() => _StudentMyLessonsScreenState();
}

class _StudentMyLessonsScreenState extends State<StudentMyLessonsScreen> {
  late Future<List<RegisterLessonModel>> _lessonsFuture;

  @override
  void initState() {
    super.initState();
    _lessonsFuture = _fetchMyLessons();
  }

  Future<List<RegisterLessonModel>> _fetchMyLessons() async {
    final prefs = await SharedPreferences.getInstance();
    final email = prefs.getString('user_mail');
    if (email != null) {
      final idPart = email.split('@').first;
      final studentId = int.tryParse(idPart);
      if (studentId != null) {
        return await LessonServices.getMyLessons(studentId);
      }
    }
    return [];
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: Colors.black87,

      body: RefreshIndicator(
        color: Colors.tealAccent,
        onRefresh: () async {
          // 1 saniye gecikme eklenerek yenileme
          await Future.delayed(const Duration(seconds: 1));
          _lessonsFuture = _fetchMyLessons();
          setState(() {});
        },
        child: FutureBuilder<List<RegisterLessonModel>>(
          future: _lessonsFuture,
          builder: (context, snapshot) {
            if (snapshot.connectionState == ConnectionState.waiting) {
              return const Center(
                child: CircularProgressIndicator(color: Colors.tealAccent),
              );
            } else if (snapshot.hasError) {
              return Center(
                child: Text(
                  'Hata: ${snapshot.error}',
                  style: const TextStyle(color: Colors.redAccent),
                ),
              );
            }
            final lessons = snapshot.data ?? [];
            if (lessons.isEmpty) {
              return Center(
                child: Text(
                  'Kayıtlı ders bulunamadı',
                  style: TextStyle(color: Colors.grey.shade400, fontSize: 16),
                ),
              );
            }
            return ListView.separated(
              padding: const EdgeInsets.all(16),
              itemCount: lessons.length,
              separatorBuilder: (_, __) => const SizedBox(height: 12),
              itemBuilder: (context, index) {
                final lesson = lessons[index];
                return _buildLessonCard(lesson);
              },
            );
          },
        ),
      ),
    );
  }

  Widget _buildLessonCard(RegisterLessonModel lesson) {
    final remainingWeeks = lesson.totalWeeks - lesson.completedWeeks;
    final remainingAbsence = lesson.maxAbsence - lesson.absenceCount;

    return InkWell(
      onTap: () {
        Navigator.push(
          context,
          MaterialPageRoute(
            builder:
                (_) => LessonDetailsScreen(
                  studentLessonId: lesson.lessonId,
                  // eğer farklı bir ID kullanıyorsanız onu geçin
                ),
          ),
        );
      },
      borderRadius: BorderRadius.circular(12),
      child: Card(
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
                    'Kalan Hafta: $remainingWeeks',
                    style: const TextStyle(color: Colors.white70),
                  ),
                  Text(
                    'Kalan Devamsızlık: $remainingAbsence',
                    style: TextStyle(
                      color: remainingAbsence > 1 ? Colors.green : Colors.red,
                    ),
                  ),
                ],
              ),
            ],
          ),
        ),
      ),
    );
  }
}
