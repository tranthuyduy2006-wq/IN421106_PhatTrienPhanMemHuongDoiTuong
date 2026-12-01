using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EduHub.Ch01.Domain;

Encoding uTF8 = Encoding.UTF8;

Console.OutputEncoding = uTF8;

Console.WriteLine("=================================================================");
Console.WriteLine("        HỆ THỐNG QUẢN LÝ CLB & SỰ KIỆN SINH VIÊN - EDUHUB        ");
Console.WriteLine("=================================================================\n");

// BƯỚC 1: Tạo Câu lạc bộ
Console.WriteLine("--- BƯỚC 1: TẠO CÂU LẠC BỘ ---");
var itClub = Club.Create("CLB Tin học Đại học Đồng Tháp", "Nơi giao lưu học thuật, lập trình và công nghệ.");
Console.WriteLine($"Đã tạo CLB: {itClub.Name} (ID: {itClub.Id.ToString()[..8]}...)\n");

// BƯỚC 2: Tạo và thêm 3 thành viên vào CLB
Console.WriteLine("--- BƯỚC 2: THÊM 3 THÀNH VIÊN VÀO CLB ---");
var sv1 = Member.Create("Trần Thúy Duy", "duy.tran@student.dthu.edu.vn", "0022410001");
var sv2 = Member.Create("Nguyễn Bùi Trọng Nghĩa", "nghia.nguyen@student.dthu.edu.vn", "0022410002");
var sv3 = Member.Create("Lê Minh Khôi", "khoi.le@student.dthu.edu.vn", "0022410003");

itClub.AddMember(sv1);
itClub.AddMember(sv2);
itClub.AddMember(sv3);
Console.WriteLine($"Tổng thành viên hiện tại của '{itClub.Name}': {itClub.MemberCount()} sinh viên.");
foreach (var m in itClub.Members)
{
    Console.WriteLine($"  + {m.Name} | MSSV: {m.StudentCode} | Email: {m.Email}");
}
Console.WriteLine();

// BƯỚC 3: Ban CLB tạo sự kiện mới (Giới hạn sức chứa = 2 để test đầy chỗ)
Console.WriteLine("--- BƯỚC 3: TẠO SỰ KIỆN MỚI ---");
var workshop = Event.Create(
    clubId: itClub.Id,
    title: "Workshop: Clean Architecture & .NET 9/10",
    date: DateTime.Now.AddDays(7),
    capacity: 2,
    isOnline: false
);
Console.WriteLine($"Sự kiện: {workshop.Title} | Sức chứa tối đa: {workshop.Capacity} chỗ\n");

// BƯỚC 4: Sinh viên đăng ký tham gia sự kiện (Trạng thái khởi tạo: Pending)
Console.WriteLine("--- BƯỚC 4: ĐĂNG KÝ THAM GIA SỰ KIỆN (PENDING) ---");
var registrations = new List<Registration>();

int CountActiveRegistrations() => registrations.Count(r => r.Status != RegistrationStatus.Cancelled);

var reg1 = Registration.Create(sv1, workshop, CountActiveRegistrations());
registrations.Add(reg1);
Console.WriteLine($"  [OK] {sv1.Name} đã đăng ký -> Trạng thái: {reg1.Status}");

var reg2 = Registration.Create(sv2, workshop, CountActiveRegistrations());
registrations.Add(reg2);
Console.WriteLine($"  [OK] {sv2.Name} đã đăng ký -> Trạng thái: {reg2.Status}\n");

// BƯỚC 5: Ban CLB xác nhận phiếu đăng ký (Confirmed)
Console.WriteLine("--- BƯỚC 5: BAN CLB XÁC NHẬN PHIẾU ĐĂNG KÝ (CONFIRMED) ---");
reg1.Confirm();
Console.WriteLine($"  [OK] Phiếu của {sv1.Name} -> Trạng thái mới: {reg1.Status}");
reg2.Confirm();
Console.WriteLine($"  [OK] Phiếu của {sv2.Name} -> Trạng thái mới: {reg2.Status}\n");

// BƯỚC 6: Điểm danh (Check-in) tại sự kiện qua QR & Manual
Console.WriteLine("--- BƯỚC 6: ĐIỂM DANH (CHECK-IN) TẠI SỰ KIỆN ---");
var checkIns = new List<CheckIn>();

var ci1 = CheckIn.Create(reg1, CheckInMethod.QR);
checkIns.Add(ci1);
Console.WriteLine($"  {sv1.Name}: {ci1.Summary()}");

// Giả sử sv2 hủy sát giờ nên không check-in
reg2.Cancel();
Console.WriteLine($"  {sv2.Name}: Đã hủy phiếu đăng ký ({reg2.Status}) nên không thể check-in.\n");

// BƯỚC 7: In báo cáo tham dự sự kiện (US-05)
Console.WriteLine("--- BƯỚC 7: BÁO CÁO TỔNG HỢP THAM DỰ SỰ KIỆN ---");
int validRegCount = CountActiveRegistrations();
Console.WriteLine($"Sự kiện: {workshop.Title}");
Console.WriteLine($"Tình hình đăng ký: {validRegCount}/{workshop.Capacity} chỗ hợp lệ | Đã Check-in: {checkIns.Count} người");
Console.WriteLine("Chi tiết danh sách:");

var allMembers = new[] { sv1, sv2, sv3 };
foreach (var reg in registrations)
{
    var member = allMembers.First(m => m.Id == reg.MemberId);
    var ci = checkIns.FirstOrDefault(c => c.RegistrationId == reg.Id);
    string statusText = ci != null
        ? $"ĐÃ CHECK-IN ({ci.Method} lúc {ci.CheckedInAt:HH:mm})"
        : $"CHƯA CHECK-IN (Phiếu: {reg.Status})";

    Console.WriteLine($"  - {member.StudentCode} | {member.Name,-25} | {statusText}");
}
Console.WriteLine();

// BƯỚC 8: Kiểm thử các quy tắc nghiệp vụ (Cố tình vi phạm để kiểm tra ngoại lệ)
Console.WriteLine("--- BƯỚC 8: KIỂM THỬ CÁC QUY TẮC NGHIỆP VỤ (VALIDATION) ---");

// Test 8.1: Thêm trùng thành viên vào CLB
try
{
    itClub.AddMember(sv1);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  [Chặn trùng thành viên] -> {ex.Message}");
}

// Test 8.2: Xác nhận lại phiếu đã hủy (Cancelled)
try
{
    reg2.Confirm();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  [Chặn xác nhận phiếu Cancelled] -> {ex.Message}");
}

// Test 8.3: Check-in phiếu chưa Confirmed
try
{
    CheckIn.Create(reg2, CheckInMethod.QR);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  [Chặn check-in phiếu chưa Confirmed] -> {ex.Message}");
}

// Test 8.4: Tạo Member với email sai định dạng
try
{
    Member.Create("Sinh Viên Lỗi", "emailsaidinhdang.com", "0022419999");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"  [Chặn tạo Member sai Email] -> {ex.Message}");
}

Console.WriteLine("\n=================================================================");
Console.WriteLine("               CHƯƠNG TRÌNH DEMO KẾT THÚC THÀNH CÔNG!            ");
Console.WriteLine("=================================================================");