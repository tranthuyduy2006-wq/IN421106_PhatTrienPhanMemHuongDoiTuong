# EduHub - Hệ thống Quản lý Câu lạc bộ & Sự kiện Sinh viên

## Thông tin sinh viên
- **Họ và tên:** Trần Thúy Duy
- **MSSV:** `<Điền MSSV của bạn>`
- **Lớp / Học phần:** IN4211 - Phát triển phần mềm hướng đối tượng (Năm học 2026–2027)
- **Giảng viên hướng dẫn:** ThS. Nguyễn Tuấn Kiệt

## Nội dung Bài tập Chương 1
- `docs/user-stories.md`: 6 User Stories kèm tiêu chí nghiệm thu (Given-When-Then) cho 3 vai trò (Sinh viên, Ban CLB, Admin).
- `docs/class-diagram.md`: Sơ đồ lớp (Class Diagram) vẽ bằng Mermaid thể hiện 5 Entity, thuộc tính, phương thức và khóa ngoại.
- `EduHub.Ch01/Domain/`: Cài đặt 5 lớp Domain (`Member`, `Club`, `Event`, `Registration`, `CheckIn`) áp dụng tính đóng gói (`private set`, `private constructor`, factory `Create()`).
- `EduHub.Ch01/Program.cs`: Kịch bản Console Demo 8 bước từ khởi tạo CLB, đăng ký, xác nhận, check-in, xuất báo cáo và kiểm thử luật nghiệp vụ.

## Hướng dẫn chạy chương trình
```bash
dotnet run --project EduHub.Ch01/EduHub.Ch01.csproj