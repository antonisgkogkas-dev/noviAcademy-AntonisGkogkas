using System;

public interface IPlayer
{
    public Guid Id { get; }
    public string Name { get; }
    public int Score { get; }

}
