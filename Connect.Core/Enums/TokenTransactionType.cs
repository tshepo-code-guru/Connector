namespace Connect.Core.Enums;

public enum TokenTransactionType : byte
{
    Purchase      = 1,
    SessionSpend  = 2,
    Refund        = 3,
    AdminAdjust   = 4,
    Tip           = 5
}
