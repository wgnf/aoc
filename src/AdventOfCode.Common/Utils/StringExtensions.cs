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

        public string[] SplitTrimRemoveEmpty(string splitChar, int count)
        {
            return input.Split(splitChar, count, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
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

        public string FindShortestSequence(IEnumerable<char>? wildcards = null, char wildcardFallbackChar = '*')
        {
            if (input.Length == 0)
            {
                return string.Empty;
            }
            var wildcardChars = wildcards?.ToArray() ?? [];

            for (var length = 1; length <= input.Length; length++)
            {
                if (TryBuildSequence(input, length, wildcardChars, wildcardFallbackChar, out var sequence))
                {
                    return sequence;
                }
            }
            
            throw new InvalidOperationException("Could not find shortest sequence!");

            static bool TryBuildSequence(
                string original,
                int length,
                char[] wildcards,
                char fallback,
                out string sequence)
            {
                var slots = new char[length];

                for (var index = 0; index < original.Length; index++)
                {
                    var originalChar = original[index];
                    if (wildcards.Contains(originalChar))
                    {
                        continue;
                    }

                    var slotIndex = index % length;
                    var existingChar = slots[slotIndex];

                    if (existingChar == '\0')
                    {
                        slots[slotIndex] = originalChar;
                    }
                    else if (existingChar != originalChar)
                    {
                        sequence = string.Empty;
                        return false;
                    }
                }

                for (var index = 0; index < slots.Length; index++)
                {
                    if (slots[index] == '\0')
                    {
                        slots[index] = fallback;
                    }
                }
                
                sequence = new string(slots);
                return true;
            }
        }
    }
}
