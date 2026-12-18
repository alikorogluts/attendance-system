class AttendanceDetailModel {
  final DateTime sessionDate;
  final int lessonPeriod;
  final String startTime;
  final String endTime;
  final String status;
  final String? explanation;

  AttendanceDetailModel({
    required this.sessionDate,
    required this.lessonPeriod,
    required this.startTime,
    required this.endTime,
    required this.status,
    this.explanation,
  });

  factory AttendanceDetailModel.fromJson(Map<String, dynamic> json) {
    return AttendanceDetailModel(
      sessionDate: DateTime.parse(json['sessionDate']),
      lessonPeriod: json['lessonPeriod'],
      startTime: json['startTime'],
      endTime: json['endTime'],
      status: json['status'],
      explanation: json['explanation'],
    );
  }
}
