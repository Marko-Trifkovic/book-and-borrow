namespace BookBorrow.Model.Enums;

public enum BookCopyStatus
{
    Available,
    Reserved,
    Borrowed,
    Lost,
}

public enum LoanStatus
{
    Pending,
    Approved,
    Borrowed,
    Completed,
    Rejected,
    Cancelled,
}

public enum ReservationStatus
{
    Waiting,
    Notified,
    Fulfilled,
    Expired,
    Cancelled,
}

public enum ChatMessageRole
{
    User,
    Assistant,
}
