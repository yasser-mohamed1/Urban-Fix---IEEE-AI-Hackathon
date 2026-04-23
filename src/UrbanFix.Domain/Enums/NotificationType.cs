namespace UrbanFix.Domain.Enums;

public enum NotificationType
{
    ReportSubmitted = 0,
    ReportUnderReview = 1,
    ReportApproved = 2,
    ReportRejected = 3,
    TechnicianAssigned = 4,
    WorkInProgress = 5,
    WorkCompleted = 6,
    ReportVerified = 7,
    ReportArchived = 8,
    EscalationTriggered = 9,
    SystemAlert = 10
}
