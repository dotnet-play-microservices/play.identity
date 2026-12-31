namespace Play.Identity.Service.Consumers;

[Serializable]
internal class UnknownUserException : Exception
{
    public UnknownUserException(Guid userId)
        : base($"Unknow User '{userId}'")
    {
        this.UserId = userId;
    }

    public Guid UserId { get; }
}