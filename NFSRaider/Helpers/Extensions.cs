using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NFSRaider.Helpers
{
    public static class Extensions
    {
        public static IEnumerable<string> SplitBy(this string text, char[] splitBy, char escape, StringSplitOptions stringSplitOptions = StringSplitOptions.None)
        {
            var word = new StringBuilder();
            var listOfWords = new List<string>();

            for (int i = 0; i < text.Length; i++)
            {
                var current = text[i];

                if (current == escape && i + 1 < text.Length)
                {
                    word.Append(text[++i]);
                }
                else if (splitBy.Contains(current))
                {
                    if (current == '\r' && i + 1 < text.Length && text[i + 1] == '\n' && splitBy.Contains('\n'))
                        i++;

                    listOfWords.Add(word.ToString());
                    word.Clear();
                }
                else
                {
                    word.Append(current);
                }
            }

            listOfWords.Add(word.ToString());

            if (stringSplitOptions == StringSplitOptions.RemoveEmptyEntries)
                listOfWords = listOfWords.Where(s => !string.IsNullOrEmpty(s)).ToList();

            return listOfWords;
        }
    }
}
