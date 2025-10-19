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
            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("Welcome to Quiztime! ");
                Console.WriteLine("Quess the correct answer to a question, if you are correct you get a point if you guess wrong you loose a point!");

                var question = CreateQuestionList();
                int index= Service.AskQuestions(question);
               
                string? guess = Console.ReadLine();
                while(string.IsNullOrWhiteSpace(guess))
                {
                    Console.WriteLine("Write your question again");
                    guess = Console.ReadLine();
                }
                bool IsCorrect= Service.CheckAnswers(guess.Trim().ToLower(), index, question);
                if (IsCorrect)
                {
                    Question.correctGuesses++;
                }
                else
                {
                    Question.correctGuesses--;
                }
                Console.WriteLine($"You know have {Question.correctGuesses} points!");

            }
            
        }
        public static List<Question> CreateQuestionList()
        {
            List<Question> questions = new List<Question>();
            Question first = new("How many hours is in a week?", "168");
            questions.Add(first);
            Question second = new("What sound does a cat make?", "meow");
            questions.Add(second);
            Question third = new("What flavor of coffee is the most popular in fall?", "pumkin spice");
            questions.Add(third);
            Question fourth = new("What monster is allergic to garlic?", "vampire");
            questions.Add(fourth);
            Question fifth = new("What vegetable was originally used for Jack-o-lantens before pumkins?", "turnip");
            questions.Add(fifth);
            Question sixth = new("The bat sleeps ......?", "upside down");
            questions.Add(sixth);
            Question seventh = new("There is a popular game where you quit your job at an evil corporation and start your life over as a farmer when you inherit a farm from your grandpa, what is the name of this game?", "stardew valley");
            questions.Add(seventh);
            Question eight = new("How many movies are in the Twillight saga?", "4");
            questions.Add(eight);
            Question nine = new("Which nocturnal animal is linked to wisdom?", "owl");
            questions.Add(nine);
            Question ten = new("What is the name of the three headed dog that guards the realm of the dead?", "cerberus");
            questions.Add(ten);
            return questions;
        }
    }
}
