namespace HomeWork2.TestCases;

public static class Task29Cases
{
    public static IEnumerable<SubstringCase> Cases
    {
        get
        {
            yield return new SubstringCase(
                "Standard",
                "aaba",
                8);

            yield return new SubstringCase(
                "SingleCharacter",
                "a",
                1);

            yield return new SubstringCase(
                "TwoEqualCharacters",
                "aa",
                2);

            yield return new SubstringCase(
                "TwoDifferentCharacters",
                "ab",
                3);

            yield return new SubstringCase(
                "AllCharactersEqual",
                "aaaaa",
                5);

            yield return new SubstringCase(
                "AllCharactersDifferent",
                "abcde",
                15);

            // a, b, ab, ba, aba.
            yield return new SubstringCase(
                "OverlappingOccurrences",
                "aba",
                5);

            yield return new SubstringCase(
                "AlternatingCharacters",
                "ababa",
                9);

            yield return new SubstringCase(
                "RepeatedBlock",
                "abcabc",
                15);

            yield return new SubstringCase(
                "Banana",
                "banana",
                15);

            // Все буквы различны: 26 * 27 / 2.
            yield return new SubstringCase(
                "WholeAlphabet",
                "abcdefghijklmnopqrstuvwxyz",
                351);

            yield return new SubstringCase(
                "MaxLength_AllEqual",
                new string('a', 5000),
                5000);

            // Для чередующейся строки длины N ответ равен 2N - 1.
            yield return new SubstringCase(
                "MaxLength_Alternating",
                string.Concat(Enumerable.Repeat("ab", 2500)),
                9999);

            // 4999 подстрок только из a
            // и 5000 различных подстрок, заканчивающихся на b.
            yield return new SubstringCase(
                "MaxLength_DifferentLastCharacter",
                new string('a', 4999) + "b",
                9999);

            // Для каждой длины число вариантов равно
            // min(26, 5000 - length + 1).
            yield return new SubstringCase(
                "MaxLength_RepeatedAlphabet",
                new string(
                    Enumerable.Range(0, 5000)
                        .Select(i => (char)('a' + i % 26))
                        .ToArray()),
                129675);
        }
    }

    public sealed class SubstringCase(
        string name,
        string text,
        int expected)
    {
        public string Text { get; } = text;
        public int Expected { get; } = expected;

        public override string ToString()
        {
            return name;
        }
    }
}