using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibL5
{

    //    Строка содержит буквы латинского алфавита, знаки препинания и цифры.
    //    Реализовать меню выбора действий:
    //+ Найти слова, содержащие максимальное количество цифр.
    //+ Найти самое длинное слово и определить, сколько раз оно встретилось в тексте.
    //+ Заменить цифры от 0 до 9 на слова «ноль», «один», ..., «девять».
    //+ Найти слова, начинающиеся и заканчивающиеся на одну и ту же букву.

    //+ Вывести палиндромы, если они есть.

    //+ Вывести на экран сначала вопросительные, а затем восклицательные предложения.
    //+ Вывести на экран только предложения, не содержащие запятых.

    //+ Добавить возможность поиска по части ввода. (не учитывать регистр)


    public interface ITextAnalyzer
    {
        List<string> GetWordsWithNumbers(string text);
        void LongestWordAAndCount (string text);
        void ReplaceValueFromDigitToLetter (string text);
        List<string> GetWordsWithSameCharStartEnd(string text);
        void PrintPalindrome(string text);
        void PrintInterrogativeThenExclamatory(string text);
        public void PrintSentencesWithoutCommas(string text);
        public void SearchByPartOfInput(string text);
    }
}