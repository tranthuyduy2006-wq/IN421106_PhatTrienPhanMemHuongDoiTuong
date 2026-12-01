namespace EduHub.Ch01.Domain;

public class CheckIn
{
    public Guid Id { get; private set; }
    public Guid RegistrationId { get; private set; }
    public DateTime CheckedInAt { get; private set; }
    public string Method { get; private set; }

    private CheckIn(Guid registrationId, string method)
    {
        Id = Guid.NewGuid();
        RegistrationId = registrationId;
        CheckedInAt = DateTime.Now;
        Method = method;
    }

    public static CheckIn Create(Registration registration, string method = CheckInMethod.Manual)
    {
        ArgumentNullException.ThrowIfNull(registration);

        if (registration.Status != RegistrationStatus.Confirmed)
            throw new InvalidOperationException($"Chỉ phiếu ở trạng thái Confirmed mới được phép check-in (Hiện tại: {registration.Status}).");

        string validMethod = string.IsNullOrWhiteSpace(method) ? CheckInMethod.Manual : method.Trim();
        return new CheckIn(registration.Id, validMethod);
    }

    public string Summary() => $"[CheckIn] Phiếu {RegistrationId.ToString()[..8]}... | Lúc: {CheckedInAt:HH:mm:ss dd/MM/yyyy} | Hình thức: {Method}";
}