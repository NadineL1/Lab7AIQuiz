using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7AIQuiz
{
    internal class Service
    {
        
        public static int AskQuestions(List<Question>question)
        {
            Random  random = new Random();
            int number = random.Next(1,10);
            // LEFT TO DO MAKE SURE THE QUESTIONS ONLY COME UP ONCE!!! NOT MULTIPLE TIMES/GAME
            Console.Write("Question: "+question[number].Query);
            return number;
        }

        public static bool CheckAnswers(string guess,int number, List<Question> questions)
        {
            bool answer = false;
            if (guess.Contains(questions[number].Answer))
            {
                Console.WriteLine("You guessed correct! +1 points!");
                answer = true;
            }
            else
            {
                Console.WriteLine($"Sadly thats wrong, the correct answer is {questions[number].Answer}. -1 points!");
            }

            return answer;
        }
    }
}
