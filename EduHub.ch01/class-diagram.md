```mermaid
classDiagram
    class Member {
        +Guid Id
        +string Name
        +string Email
        +string StudentCode
        +DateTime JoinedAt
        +MemberStatus Status
        +Create(name, email, studentCode) Member$
        +IsActive() bool
        +Deactivate() void
    }

    class Club {
        -List~Member~ _members
        +Guid Id
        +string Name
        +string Description
        +DateTime CreatedAt
        +IReadOnlyList~Member~ Members
        +Create(name, description) Club$
        +AddMember(member) void
        +MemberCount() int
    }

    class Event {
        +Guid Id
        +Guid ClubId
        +string Title
        +DateTime Date
        +int Capacity
        +bool IsOnline
        +Create(clubId, title, date, capacity, isOnline) Event$
        +HasCapacity(registeredCount) bool
    }

    class Registration {
        +Guid Id
        +Guid MemberId
        +Guid EventId
        +DateTime RegisteredAt
        +RegistrationStatus Status
        +Create(memberId, eventId) Registration$
        +Confirm() void
        +Cancel() void
    }

    class CheckIn {
        +Guid Id
        +Guid RegistrationId
        +DateTime CheckedInAt
        +string Method
        +Create(registration, method) CheckIn$
        +Summary() string
    }

    Club "*" o-- "*" Member : có thành viên
    Club "1" --> "*" Event : tổ chức (ClubId)
    Member "1" --> "*" Registration : đăng ký (MemberId)
    Event "1" --> "*" Registration : nhận đăng ký (EventId)
    Registration "1" --> "0..1" CheckIn : điểm danh (RegistrationId)