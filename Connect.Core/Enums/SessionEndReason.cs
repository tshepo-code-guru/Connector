namespace Connect.Core.Enums;

public enum SessionEndReason : byte
{
    UserEnded       = 1,
    TokensDepleted  = 2,
    HostEnded       = 3,
    Timeout         = 4
}
