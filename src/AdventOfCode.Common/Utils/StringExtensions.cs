namespace AdventOfCode.Common.Utils;

public static class StringExtensions
{
    extension(string input)
    {
        public string[] SplitTrimRemoveEmpty(char splitChar)
        {
            return input.Split(splitChar, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        }

        public string[] SplitTrimRemoveEmpty(string splitChar)
        {
            return input.Split(splitChar, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        }

        public IEnumerable<string> SplitChunk(int chunkSize)
        {
            if (input.Length % chunkSize != 0)
            {
                throw new ArgumentException("The length of the input string must be divisible by the chunk size.");
            }
        
            return Enumerable
                .Range(0, input.Length / chunkSize)
                .Select(i => input
                    .Substring(i * chunkSize, chunkSize));
        }

        public IEnumerable<string> ExpandWildcards(char wildcard, IEnumerable<char> replacements)
        {
            return ExpandRecursive(input.ToCharArray(), 0, wildcard, replacements);

            static IEnumerable<string> ExpandRecursive(char[] current, int index, char wildcard, IEnumerable<char> replacements)
            {
                var wildcardIndex = Array.IndexOf(current, wildcard, index);
                if (wildcardIndex == -1)
                {
                    yield return new string(current);
                    yield break;
                }

                var replacementsChars = replacements.ToArray();
                foreach (var replacement in replacementsChars)
                {
                    current[wildcardIndex] = replacement;

                    foreach (var result in ExpandRecursive(current, wildcardIndex + 1, wildcard, replacementsChars))
                    {
                        yield return result;
                    }
                }
                
                // replace wildcard for next iteration
                current[wildcardIndex] = wildcard;
            }
        }
    }
}
