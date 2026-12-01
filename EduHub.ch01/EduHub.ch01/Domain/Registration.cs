namespace EduHub.Ch01.Domain;

public class Registration
{
    public Guid Id { get; private set; }
    public Guid MemberId { get; private set; }
    public Guid EventId { get; private set; }
    public DateTime RegisteredAt { get; private set; }
    public RegistrationStatus Status { get; private set; }

    private Registration(Guid memberId, Guid eventId)
    {
        Id = Guid.NewGuid();
        MemberId = memberId;
        EventId = eventId;
        RegisteredAt = DateTime.Now;
        Status = RegistrationStatus.Pending;
    }

    public static Registration Create(Member member, Event ev, int currentValidRegistrations)
    {
        ArgumentNullException.ThrowIfNull(member);
        ArgumentNullException.ThrowIfNull(ev);

        if (!member.IsActive())
            throw new InvalidOperationException($"Thành viên {member.Name} đang ở trạng thái ngừng hoạt động, không thể đăng ký.");

        if (!ev.HasCapacity(currentValidRegistrations))
            throw new InvalidOperationException($"Sự kiện '{ev.Title}' đã hết chỗ (Sức chứa tối đa: {ev.Capacity}).");

        return new Registration(member.Id, ev.Id);
    }

    public void Confirm()
    {
        if (Status != RegistrationStatus.Pending)
            throw new InvalidOperationException($"Không thể xác nhận phiếu đang ở trạng thái {Status}.");

        Status = RegistrationStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
            throw new InvalidOperationException("Phiếu đăng ký này đã được hủy trước đó.");

        Status = RegistrationStatus.Cancelled;
    }
}