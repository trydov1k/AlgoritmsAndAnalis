namespace HomeWork2.TestCases;

public static class Task24Cases
{
    public static IEnumerable<SpellCase> Cases
    {
        get
        {
            yield return new SpellCase(
                "Standard",
                "tebidohtebidoh",
                2);

            yield return new SpellCase(
                "SingleLetter",
                "a",
                1);

            yield return new SpellCase(
                "SingleLetterZ",
                "z",
                1);

            yield return new SpellCase(
                "AllLettersEqual",
                "aaaaa",
                5);

            yield return new SpellCase(
                "AllLettersDifferent",
                "abcdef",
                1);

            yield return new SpellCase(
                "OverlappingOccurrences",
                "abababa",
                4);

            yield return new SpellCase(
                "EqualMaximumFrequencies",
                "aabbcc",
                2);

            yield return new SpellCase(
                "MostFrequentLetterAtEnd",
                "abczzzz",
                4);

            yield return new SpellCase(
                "NonConsecutiveOccurrences",
                "abacada",
                4);

            yield return new SpellCase(
                "WholeAlphabet",
                "abcdefghijklmnopqrstuvwxyz",
                1);

            // Максимальная длина строки.
            yield return new SpellCase(
                "MaxLength_AllEqual",
                new string('a', 50),
                50);

            yield return new SpellCase(
                "MaxLength_Alternating",
                string.Concat(Enumerable.Repeat("ab", 25)),
                25);

            yield return new SpellCase(
                "MaxLength_LastLetterWins",
                new string('a', 24) + new string('z', 26),
                26);

            yield return new SpellCase(
                "MaxLength_AlphabetRepeated",
                "abcdefghijklmnopqrstuvwxyz" +
                "abcdefghijklmnopqrstuvwx",
                2);
        }
    }

    public sealed class SpellCase(
        string name,
        string spell,
        int expectedPower)
    {
        public string Spell { get; } = spell;
        public int ExpectedPower { get; } = expectedPower;

        public override string ToString()
        {
            return name;
        }
    }
}