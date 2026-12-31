namespace Play.Identity.Service.Consumers;

[Serializable]
internal class InsufficientFundsException : Exception
{


    public InsufficientFundsException(Guid userId, decimal GilToDebt)
        : base($"Not enough gil to debit {GilToDebt} from user '{userId}'")
    {
        this.UserId = userId;
        this.GilToDebt = GilToDebt;
    }

    public Guid UserId { get; }
    public decimal GilToDebt { get; }
}