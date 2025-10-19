using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7AIQuiz
{
    internal class Game
    {
        public static void QuizGame() 
        {
            Console.WriteLine("Welcome to Quiztime! ");
            Console.WriteLine("Guess the correct answer to a question, if you are correct you get a point if you guess wrong you loose a point!");
            
            var questions = Service.CreateQuestionList();

            bool isRunning = true;
            while (isRunning)
            {
                int questionsLeft = questions.Count();
                if (questionsLeft < 1)
                {
                    Console.WriteLine("You have now reached the end of this game.");
                    Service.WinOrLoss(Question.correctGuesses);
                    Console.ReadKey();
                    isRunning = false;
                }
                int index= Service.AskQuestions(questions);
               
                string? guess = Console.ReadLine();
                while(string.IsNullOrWhiteSpace(guess))
                {
                    Console.WriteLine("Write your answer again");
                    guess = Console.ReadLine();
                }
                bool IsCorrect= Service.CheckAnswers(guess.Trim().ToLower(), index, questions);
                if (IsCorrect)
                {
                    Question.correctGuesses++;
                }
                else
                {
                    Question.correctGuesses--;
                }
                Console.WriteLine($"You know have {Question.correctGuesses} points!");
                questions.RemoveAt(index);
            }
            
        }
    }
}
