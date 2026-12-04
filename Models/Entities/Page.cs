namespace Models;

public sealed record Page<T>(T[] Items, bool More);
