class Connection {
  final String _url = const String.fromEnvironment("ATTENDANCE_API_URL", defaultValue: "https://localhost:7223"); // Private değişken
  final String _key = const String.fromEnvironment("ATTENDANCE_API_KEY"); // Private değişken

  // Getter metodu ile dışarıdan erişim sağlıyoruz ama değiştirilmesine izin vermiyoruz.
  String get url => _url;
  String get key => _key;
}
