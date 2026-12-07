namespace Models.Entities;

public sealed record Page<T>(T[] Items, bool More = true);
