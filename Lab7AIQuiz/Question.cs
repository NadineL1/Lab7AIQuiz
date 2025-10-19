using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7AIQuiz
{
    // class Question, static field for saving points from each guess, Query and corresponding answer and a constructor
    internal class Question
    {
        public static int correctGuesses = 0;
        public string Query { get; set; }
        public string Answer { get; set; }

        public Question(string query, string answer)
        { 
            Query= query;
            Answer= answer;
        }

    }

}
