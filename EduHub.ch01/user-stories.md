# Danh sách User Stories - Hệ thống EduHub

## US-01: Sinh viên xem thông tin chi tiết và danh sách thành viên của một CLB
- **Vai trò:** Sinh viên
- **Story:** Là một Sinh viên, tôi muốn xem thông tin mô tả và số lượng thành viên hiện tại của một CLB, để quyết định có nên đăng ký tham gia CLB đó hay không.
- **Tiêu chí nghiệm thu (Acceptance Criteria):**
  1. **Given** một CLB đã được khởi tạo hợp lệ trên hệ thống, **When** sinh viên truy vấn thông tin CLB, **Then** hệ thống hiển thị đầy đủ Tên CLB, Mô tả, Ngày thành lập và Tổng số thành viên hiện tại.
  2. **Given** một CLB chưa có thành viên nào tham gia, **When** sinh viên xem danh sách thành viên, **Then** hệ thống trả về danh sách rỗng với số lượng thành viên bằng 0 (không báo lỗi hệ thống).

## US-02: Sinh viên hủy phiếu đăng ký tham gia sự kiện
- **Vai trò:** Sinh viên
- **Story:** Là một Sinh viên, tôi muốn hủy phiếu đăng ký sự kiện trước khi sự kiện diễn ra nếu bận việc đột xuất, để nhường lại suất tham gia cho các bạn sinh viên khác.
- **Tiêu chí nghiệm thu (Acceptance Criteria):**
  1. **Given** phiếu đăng ký sự kiện của sinh viên đang ở trạng thái `Pending` hoặc `Confirmed`, **When** sinh viên thực hiện thao tác hủy phiếu (`Cancel`), **Then** trạng thái phiếu chuyển sang `Cancelled` và suất đăng ký được giải phóng.
  2. **Given** phiếu đăng ký đã ở trạng thái `Cancelled` từ trước, **When** sinh viên tiếp tục gửi yêu cầu hủy hoặc xác nhận lại phiếu đó, **Then** hệ thống từ chối thao tác và thông báo lỗi nghiệp vụ hợp lệ.

## US-03: Ban CLB phê duyệt (xác nhận) phiếu đăng ký sự kiện của sinh viên
- **Vai trò:** Ban CLB
- **Story:** Là thành viên Ban điều hành CLB, tôi muốn xác nhận các phiếu đăng ký đang chờ duyệt sang trạng thái hợp lệ, để chốt danh sách sinh viên được phép check-in vào ngày diễn ra sự kiện.
- **Tiêu chí nghiệm thu (Acceptance Criteria):**
  1. **Given** một phiếu đăng ký đang ở trạng thái `Pending` và sự kiện vẫn còn chỗ trống, **When** Ban CLB thực hiện xác nhận (`Confirm`), **Then** trạng thái phiếu cập nhật thành `Confirmed`.
  2. **Given** một phiếu đăng ký đã bị hủy (`Cancelled`) hoặc đã xác nhận trước đó (`Confirmed`), **When** Ban CLB bấm xác nhận lại, **Then** hệ thống chặn thao tác và ném ra ngoại lệ thông báo trạng thái không hợp lệ.

## US-04: Ban CLB kiểm tra sức chứa trước khi nhận thêm đăng ký sự kiện
- **Vai trò:** Ban CLB
- **Story:** Là thành viên Ban điều hành CLB, tôi muốn hệ thống tự động kiểm tra sức chứa tối đa của sự kiện, để tránh tình trạng nhận quá số lượng ghế ngồi thực tế của hội trường.
- **Tiêu chí nghiệm thu (Acceptance Criteria):**
  1. **Given** một sự kiện có sức chứa `Capacity = 50` và hiện mới có `49` lượt đăng ký hợp lệ, **When** kiểm tra khả năng nhận khách (`HasCapacity`), **Then** hệ thống trả về `true` (còn chỗ).
  2. **Given** sự kiện đã đạt đủ `50` lượt đăng ký hợp lệ, **When** sinh viên mới gửi yêu cầu đăng ký, **Then** hàm kiểm tra trả về `false` và hệ thống từ chối tạo phiếu đăng ký mới.

## US-05: Ban CLB ghi nhận hình thức điểm danh (QR hoặc Thủ công) khi sinh viên check-in
- **Vai trò:** Ban CLB
- **Story:** Là thành viên Ban điều hành CLB, tôi muốn hệ thống lưu lại thời gian chính xác và phương thức điểm danh (`QR` hoặc `Manual`) của từng sinh viên, để làm minh chứng cộng điểm rèn luyện cuối kỳ.
- **Tiêu chí nghiệm thu (Acceptance Criteria):**
  1. **Given** sinh viên có phiếu đăng ký ở trạng thái `Confirmed`, **When** Ban CLB quét mã QR check-in tại cổng sự kiện, **Then** hệ thống tạo bản ghi `CheckIn` với thời gian hiện tại và phương thức `QR`.
  2. **Given** sinh viên chưa đăng ký hoặc phiếu đăng ký đang ở trạng thái `Pending`, **When** Ban CLB thực hiện check-in cho sinh viên đó, **Then** hệ thống từ chối tạo bản ghi `CheckIn` và báo lỗi yêu cầu xác nhận phiếu trước.

## US-06: Admin kiểm tra tính hợp lệ của dữ liệu hồ sơ sinh viên khi tạo mới
- **Vai trò:** Admin
- **Story:** Là Quản trị viên hệ thống (Admin), tôi muốn hệ thống bắt buộc kiểm tra định dạng Email và Mã số sinh viên (MSSV) khi khởi tạo tài khoản, để đảm bảo dữ liệu thành viên luôn chính xác và không bị rác.
- **Tiêu chí nghiệm thu (Acceptance Criteria):**
  1. **Given** thông tin nhập vào có Họ tên đầy đủ, MSSV hợp lệ và Email chứa ký tự `@`, **When** Admin tạo mới `Member`, **Then** hệ thống khởi tạo thành công đối tượng với trạng thái mặc định `Active` và chuẩn hóa email về chữ thường.
  2. **Given** thông tin nhập vào bị bỏ trống MSSV hoặc Email sai định dạng (không có `@`), **When** Admin tạo mới `Member`, **Then** hệ thống từ chối khởi tạo và trả về thông báo lỗi cụ thể từng trường dữ liệu.