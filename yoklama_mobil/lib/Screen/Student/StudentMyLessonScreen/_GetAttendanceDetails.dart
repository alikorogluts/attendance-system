import 'package:flutter/material.dart';
import 'package:yoklama_mobil/Models/StudentModel/AttendanceDetailModel.dart';
import 'package:yoklama_mobil/Services/StudentServices/StudentMyLessonServices/GetLessonDetails.dart';

class LessonDetailsScreen extends StatefulWidget {
  final int studentLessonId;

  const LessonDetailsScreen({Key? key, required this.studentLessonId})
    : super(key: key);

  @override
  _LessonDetailsScreenState createState() => _LessonDetailsScreenState();
}

class _LessonDetailsScreenState extends State<LessonDetailsScreen> {
  late Future<List<AttendanceDetailModel>> _detailsFuture;

  @override
  void initState() {
    super.initState();
    _detailsFuture = getLessonDetails(widget.studentLessonId);
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: Colors.black87,
      appBar: AppBar(
        title: const Text('Yoklama Detayları'),
        backgroundColor: Colors.grey[900],
      ),
      body: RefreshIndicator(
        color: Colors.tealAccent,
        onRefresh: () async {
          await Future.delayed(const Duration(seconds: 1));
          setState(() {
            _detailsFuture = getLessonDetails(widget.studentLessonId);
          });
        },
        child: FutureBuilder<List<AttendanceDetailModel>>(
          future: _detailsFuture,
          builder: (context, snapshot) {
            if (snapshot.connectionState == ConnectionState.waiting) {
              return const Center(
                child: CircularProgressIndicator(color: Colors.tealAccent),
              );
            } else if (snapshot.hasError) {
              return const SizedBox(); // hata mesajı göstermiyoruz
            }
            final details = snapshot.data ?? [];
            if (details.isEmpty) {
              return Center(
                child: Text(
                  'Yoklama kaydı yok',
                  style: TextStyle(color: Colors.grey.shade400, fontSize: 16),
                ),
              );
            }
            return ListView.separated(
              padding: const EdgeInsets.all(16),
              itemCount: details.length,
              separatorBuilder: (_, __) => const SizedBox(height: 12),
              itemBuilder: (context, index) {
                final d = details[index];
                // Durumu Türkçeye çevir
                String statusText;
                IconData statusIcon;
                Color statusColor;
                switch (d.status) {
                  case 'Absent':
                    statusText = 'Devamsız';
                    statusIcon = Icons.close;
                    statusColor = Colors.redAccent;
                    break;
                  case 'Excused':
                    statusText = 'Mazeretli';
                    statusIcon = Icons.remove_circle_outline;
                    statusColor = Colors.orangeAccent;
                    break;
                  default:
                    statusText = 'Katıldı';
                    statusIcon = Icons.check;
                    statusColor = Colors.greenAccent;
                }
                return Card(
                  color: Colors.grey[800],
                  shape: RoundedRectangleBorder(
                    borderRadius: BorderRadius.circular(12),
                  ),
                  child: Padding(
                    padding: const EdgeInsets.all(16),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(
                          '${d.sessionDate.toLocal().toString().split(' ').first} - Dönem ${d.lessonPeriod}',
                          style: const TextStyle(
                            color: Colors.white,
                            fontWeight: FontWeight.bold,
                          ),
                        ),
                        const SizedBox(height: 8),
                        Row(
                          children: [
                            Icon(statusIcon, color: statusColor),
                            const SizedBox(width: 8),
                            Text(
                              statusText,
                              style: const TextStyle(color: Colors.white70),
                            ),
                            const Spacer(),
                            Text(
                              '${d.startTime} - ${d.endTime}',
                              style: const TextStyle(color: Colors.white54),
                            ),
                          ],
                        ),
                        if (d.explanation != null &&
                            d.explanation!.isNotEmpty) ...[
                          const SizedBox(height: 8),
                          Text(
                            'Açıklama: ${d.explanation}',
                            style: const TextStyle(
                              color: Colors.white60,
                              fontStyle: FontStyle.italic,
                            ),
                          ),
                        ],
                      ],
                    ),
                  ),
                );
              },
            );
          },
        ),
      ),
    );
  }
}
