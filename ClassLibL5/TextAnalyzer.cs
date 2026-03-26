using System.Text.RegularExpressions;

namespace ClassLibL5
{
    public class TextAnalyzer : ITextAnalyzer
    {
        public List<string> GetWordsWithNumbers(string text)
        {
            var result = new List<string>();
            var words = text.Split([' ', '.', ',', '!', '?', ':'])
                .Where(word =>
                    word.Any(char.IsDigit) && word.Any(char.IsLetter));

            int max = 0;

            foreach (var word in words)
            {
                int count = word.Count(char.IsDigit);
                if (count > max)
                {
                    result.Clear();
                    max = count;
                    result.Add(word);
                }
                else if (count == max)
                {
                    result.Add(word);
                }
            }
            foreach (var word in result)
            {
                Console.WriteLine(word);
            }
            return result;
        }

        public void LongestWordAAndCount(string text)
        {
            var words = Regex.Matches(text, @"\b\w+\b").Select(x => x.Value.ToLower())
                .GroupBy(word => word).ToDictionary(group => group.Key, group => group.Count());

            string largestWord = "";
            int count = 0, size = 0;


            foreach (var item in words)
            {
                if (size < item.Key.Length)
                {
                    largestWord = item.Key;
                    size = item.Key.Length;
                    count = item.Value;
                }
            }
            Console.WriteLine($"largestWord: {largestWord}, count: {count}");

        }

        public void ReplaceValueFromDigitToLetter(string text)
        {
            string[] numbersLikeWords = { "ноль", "один", "два", "три", "четыре", "пять", "шесть", "семь", "восемь", "девять" };

            for (int i = 0; i < 10; i++)
            {
                text = text.Replace(i.ToString(), numbersLikeWords[i]);
            }
            Console.WriteLine(text);
        }

        public List<string> GetWordsWithSameCharStartEnd(string text)
        {
            var result = new List<string>();
            var words = text.Split([' ', '.', ',', '!', '?', ':', '\n'])
                .Where(word => word.Any(char.IsLetterOrDigit));

            foreach (string word in words)
            {
                if (char.ToLower(word[0]) == char.ToLower(word[word.Length - 1]))
                {
                    result.Add(word);
                    Console.WriteLine(word);
                }
            }
            return result;
        }

        public void PrintPalindrome(string text)
        {
            var words = text.Split([' ', '.', ',', '!', '?', ':', '\n'])
                .Where(word => word.Any(char.IsLetterOrDigit));

            foreach (string word in words)
            {
                string wordReverse = word;
                if (word.ToLower() == (new string(wordReverse.Reverse().ToArray())).ToLower())
                {
                    Console.WriteLine(word);
                }
            }
        }

        public void PrintInterrogativeThenExclamatory(string text)
        {
            string pattern = @"[^?!.]*[?!](?:[""]*)";
            var matches = Regex.Matches(text, pattern);
            var questions = new List<string>();
            var exclamations = new List<string>();

            foreach (Match match in matches)
            {
                string sentence = match.Value.Trim();

                if (Regex.IsMatch(sentence, @"\?[""]*$"))
                {
                    questions.Add(sentence);
                    Console.WriteLine(sentence);
                    continue;
                }
                if (Regex.IsMatch(sentence, @"\![""]*$"))
                {
                    exclamations.Add(sentence);
                    continue;
                }
            }

            foreach (var e in exclamations)
                Console.WriteLine(e);
        }

        public void PrintSentencesWithoutCommas(string text)
        {
            string pattern = @"[^.?!]*[.?!](?:[""»”']*)";

            foreach (Match m in Regex.Matches(text, pattern))
            {
                string sentence = m.Value.Trim();

                if (!sentence.Contains(","))
                    Console.WriteLine(sentence);
            }
        }

        public void SearchByPartOfInput(string text)
        {
            Console.Write("Input string to search: ");
           
            string pattern = @"[^.?!]*[.?!](?:[""»”']*)";

            string inputLower = Console.ReadLine().ToLower();

            foreach (Match m in Regex.Matches(text, pattern))
            {
                string sentence = m.Value.Trim();
                string sentenceLower = sentence.ToLower();

                if (sentenceLower.Contains(inputLower))
                    Console.WriteLine(sentence);
            }
        }
    }
}