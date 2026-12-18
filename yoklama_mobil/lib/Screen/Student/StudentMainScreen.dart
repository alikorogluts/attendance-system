import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;
import 'package:yoklama_mobil/Services/api.dart';
import 'package:yoklama_mobil/Services/LoginServices/SessionServices.dart';
import 'package:yoklama_mobil/Screen/Login/LoginScreen.dart';

const _base = '$apiBase/api/Student';
typedef _Row = Map<String, dynamic>;

Future<List<_Row>> _load(http.Client client, String path) async {
  final result = await client.get(Uri.parse('$_base/$path'));
  if (result.statusCode != 200) throw Exception('Ders bilgileri alınamadı.');
  return (jsonDecode(utf8.decode(result.bodyBytes)) as List).cast<_Row>();
}

class StudentMainScreen extends StatefulWidget {
  const StudentMainScreen({super.key, this.client});
  final http.Client? client;

  @override
  State<StudentMainScreen> createState() => _StudentMainScreenState();
}

class _StudentMainScreenState extends State<StudentMainScreen> {
  http.Client get client => widget.client ?? apiClient;
  late Future<List<_Row>> lessons = _load(client, 'GetMyLesson');
  bool busy = false;

  void refresh() => setState(() => lessons = _load(client, 'GetMyLesson'));

  Future<void> join() async {
    var code = '';
    final value = await showDialog<String>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: const Text('Derse katıl'),
        content: TextField(
          autofocus: true,
          maxLength: 16,
          textCapitalization: TextCapitalization.characters,
          decoration: const InputDecoration(labelText: 'Ders kodu'),
          onChanged: (v) => code = v.trim(),
          onSubmitted: (v) => Navigator.pop(ctx, v.trim()),
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx), child: const Text('İptal')),
          FilledButton(onPressed: () => Navigator.pop(ctx, code), child: const Text('Katıl')),
        ],
      ),
    );
    if (!mounted || value == null || value.isEmpty) return;
    setState(() => busy = true);
    String notice;
    try {
      final result = await client.post(Uri.parse('$_base/RegisterLesson'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'uniqueCode': value}),
      );
      if (!mounted) return;
      notice = switch (result.statusCode) {
        200 => 'Derse katıldınız.',
        409 => 'Bu derse zaten kayıtlısınız.',
        404 => 'Ders kodu bulunamadı.',
        429 => 'Lütfen bir dakika sonra tekrar deneyin.',
        401 => 'Oturum sona erdi. Tekrar giriş yapın.',
        _ => 'Kayıt tamamlanamadı.',
      };
      if (result.statusCode == 200 || result.statusCode == 409) refresh();
    } catch (_) {
      notice = 'Bağlantınızı kontrol edin.';
    }
    if (!mounted) return;
    setState(() => busy = false);
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(notice)));
  }

  void details(_Row lesson) {
    final history = _load(client,
        'GetStudentMyLessonDetails?studentLessonId=${lesson["studentLessonId"]}');
    Navigator.push(context, MaterialPageRoute<void>(builder: (_) => Scaffold(
      appBar: AppBar(title: Text(lesson['name'] as String)),
      body: FutureBuilder<List<_Row>>(
        future: history,
        builder: (_, snapshot) {
          if (snapshot.hasError) return const Center(child: Text('Yoklama bilgileri alınamadı.'));
          if (!snapshot.hasData) return const Center(child: CircularProgressIndicator());
          final rows = snapshot.data!;
          if (rows.isEmpty) return const Center(child: Text('Henüz yoklama alınmadı.'));
          return ListView.builder(itemCount: rows.length, itemBuilder: (_, i) {
            final row = rows[i];
            final status = const {'Absent': 'Yok', 'Present': 'Katıldı', 'Excused': 'İzinli'}[row['status']];
            final date = (row['sessionDate'] as String).split('T').first.split('-').reversed.join('.');
            return ListTile(
              title: Text('$date · ${row["lessonPeriod"]}. ders'),
              subtitle: row['explanation'] == null ? null : Text(row['explanation'] as String),
              trailing: Text(status ?? 'Belirsiz'),
            );
          });
        },
      ),
    )));
  }

  @override
  Widget build(BuildContext context) => Scaffold(
    appBar: AppBar(title: const Text('Derslerim'), actions: [
      IconButton(tooltip: 'Yenile', icon: const Icon(Icons.refresh), onPressed: refresh),
      IconButton(tooltip: 'Çıkış', icon: const Icon(Icons.logout), onPressed: () async {
        await logout();
        if (context.mounted) {
          Navigator.pushAndRemoveUntil(context, MaterialPageRoute(builder: (_) => const LoginScreen()), (_) => false);
        }
      }),
    ]),
    floatingActionButton: FloatingActionButton.extended(
      onPressed: busy ? null : join, icon: const Icon(Icons.add), label: const Text('Derse katıl'),
    ),
    body: FutureBuilder<List<_Row>>(
      future: lessons,
      builder: (_, snapshot) {
        if (snapshot.hasError) return Center(child: TextButton(onPressed: refresh, child: const Text('Dersler alınamadı. Tekrar dene')));
        if (!snapshot.hasData) return const Center(child: CircularProgressIndicator());
        final rows = snapshot.data!;
        if (rows.isEmpty) return const Center(child: Text('Öğretmeninden aldığın kodla ilk dersine katıl.'));
        return ListView.builder(
          padding: const EdgeInsets.fromLTRB(12, 12, 12, 104),
          itemCount: rows.length,
          itemBuilder: (_, i) {
            final row = rows[i];
            return Card(child: ListTile(
              onTap: () => details(row),
              title: Text(row['name'] as String),
              subtitle: Text('Devamsızlık  ${row["absenceCount"]} / ${row["maxAbsence"]}'),
              trailing: const Icon(Icons.chevron_right),
            ));
          },
        );
      },
    ),
  );
}
