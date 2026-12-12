namespace YMH219_Translator;

public record Language(string Name, string Code)
{
    public override string ToString() => Name;
}