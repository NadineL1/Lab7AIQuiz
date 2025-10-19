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
        // Class game with game functionality inside QuizGame method
        public static void QuizGame() 
        {
            // welcome & explanation of pointsystem
            Console.WriteLine("Welcome to Quiztime! ");
            Console.WriteLine("Guess the correct answer to a question, if you are correct you get a point if you guess wrong you loose a point!");
            // creates a list of objects Question and saves them inside of a var
            var questions = Service.CreateQuestionList();
            
            bool isRunning = true;
            while (isRunning)
            {
                // check how many questions are left, if less than one == game is done, check with method WinOrLoss and correctGuesses as parameter
                int questionsLeft = questions.Count();
                if (questionsLeft < 1)
                {
                    Console.WriteLine("You have now reached the end of this game.");
                    Service.WinOrLoss(Question.correctGuesses);
                    Console.ReadKey();
                    isRunning = false;
                }
                // ask questions. this one returns index of the picked object in list to be used in check answers later on
                int index= Service.AskQuestions(questions);
               // user input, gets to guess + urge to answer until its done
                string? guess = Console.ReadLine();
                while(string.IsNullOrWhiteSpace(guess))
                {
                    Console.WriteLine("Write your answer again");
                    guess = Console.ReadLine();
                }
                // Check answers takes guess ( trimmed from whitespace and to lowercase) index and the var questions(list).
                // Returns a bool if guess is correct. After we add points if yes or deduct points if no
                bool IsCorrect= Service.CheckAnswers(guess.Trim().ToLower(), index, questions);

                if (IsCorrect)
                {
                    Question.correctGuesses++;
                }
                else
                {
                    Question.correctGuesses--;
                }
                // shows current points
                Console.WriteLine($"You know have {Question.correctGuesses} points!");
                // removes the already asked question from the list to not get repeats
                questions.RemoveAt(index);
            }
            
        }
    }
}
