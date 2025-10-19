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
        public static int AskQuestions(List<Question>questions)
        {
            int questionsLeft = questions.Count;
            Random random = new Random();
            if (questionsLeft < 2)
            {
                Console.WriteLine(questions[0].Query);
            }
            else
            {
                int number = random.Next(0, (questionsLeft-1));
                Console.Write("Question: " + questions[number].Query);
                return number;
            }
            return 0;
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
                Console.WriteLine($"Sadly that's the wrong answer, the correct answer is {questions[number].Answer}. -1 points!");
            }
            return answer;
        }
        public static List<Question> CreateQuestionList()
        {
            List<Question> questions = new List<Question>();
            Question first = new("What kitchen spice is used to repel ghosts?", "salt");
            questions.Add(first);
            Question second = new("What sound does a cat make?", "meow");
            questions.Add(second);
            Question third = new("What flavor of coffee is the most popular in fall?", "pumpkin spice");
            questions.Add(third);
            Question fourth = new("What monster is allergic to garlic?", "vampire");
            questions.Add(fourth);
            Question fifth = new("What vegetable was originally used for Jack-o-lantens before pumpkins?", "turnip");
            questions.Add(fifth);
            Question sixth = new("The bat sleeps ......?", "upside down");
            questions.Add(sixth);
            Question seventh = new("There is a popular game where you quit your job at an evil corporation and start your life over as a farmer when you inherit a farm from your grandpa, what is the name of this game?", "stardew valley");
            questions.Add(seventh);
            Question eight = new("In the twillight saga, what monster is created to fight against the vampires?", "werewolf");
            questions.Add(eight);
            Question nine = new("Which nocturnal animal is linked to wisdom?", "owl");
            questions.Add(nine);
            Question ten = new("What is the name of the three headed dog that guards the realm of the dead?", "cerberus");
            questions.Add(ten);
            return questions;
        }
        public static void WinOrLoss(int points)
        {
            if (points < 4)
            {
                Console.WriteLine("Sadly you lost this game BIG TIME, better study up for the next time!");
            }
            else if (points < 7)
            {
                Console.WriteLine("You tried your best and it was a valliant effort, but not enough this time. I believe in you to do better next time!");
            }
            else
            {
                Console.WriteLine("YOU DID IT!!!! YOU ACTUALY WON THIS REALLY HARD GAME!! CONGRATULATIONS!!! ");
            }
        }
  
    }
}
