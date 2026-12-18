class RegisterLessonModel {
  final int lessonId;
  final String name;
  final int totalWeeks;
  final int completedWeeks;
  final int maxAbsence;
  final int absenceCount;

  RegisterLessonModel({
    required this.lessonId,
    required this.name,
    required this.totalWeeks,
    required this.completedWeeks,
    required this.maxAbsence,
    required this.absenceCount,
  });

  factory RegisterLessonModel.fromJson(Map<String, dynamic> json) {
    return RegisterLessonModel(
      lessonId: json['studentLessonId'],
      name: json['name'],
      totalWeeks: json['totalWeeks'],
      completedWeeks: json['completedWeeks'],
      maxAbsence: json['maxAbsence'],
      absenceCount: json['absenceCount'],
    );
  }
}

class RegisterLessonResponseModel {
  final bool success;
  final String message;

  RegisterLessonResponseModel({required this.success, required this.message});

  factory RegisterLessonResponseModel.fromJson(Map<String, dynamic> json) {
    return RegisterLessonResponseModel(
      success: json["success"] ?? false,
      message: json["message"] ?? "Bilinmeyen hata",
    );
  }
}
