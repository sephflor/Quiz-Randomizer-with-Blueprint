using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab_19
{
    public class Question
    {
        public string Text { get; set; }
        public string Topic { get; set; }
        public string Difficulty { get; set; }

        public Question(string text, string topic, string difficulty)
        {
            Text = text;
            Topic = topic;
            Difficulty = difficulty;
        }
    }
    public class BlueprintRequirement
    {
        public string Topic { get; set; }
        public string Difficulty { get; set; }
        public int Count { get; set; }
    }
    public class QuizRandomizer
    {
        private readonly List<Question> _questionBank;
        private readonly int _seed;

        public QuizRandomizer(List<Question> questionBank, int seed)
        {
            _questionBank = questionBank;
            _seed = seed;
        }

        public List<Question> BuildQuiz(List<BlueprintRequirement> blueprint)
        {
            var rnd = new Random(_seed);
            var selected = new List<Question>();
            var used = new HashSet<Question>();

            foreach (var req in blueprint)
            {
                var pool = _questionBank
                    .Where(q => q.Topic == req.Topic && q.Difficulty == req.Difficulty && !used.Contains(q))
                    .ToList();

                if (pool.Count < req.Count)
                {
                    req.Count = pool.Count;
                }
                pool = pool.OrderBy(q => rnd.Next()).ToList();

                foreach (var q in pool.Take(req.Count))
                {
                    selected.Add(q);
                    used.Add(q);
                }
            }

            return selected;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var questionBank = new List<Question>
            {
                new Question("Q1", "Math", "Easy"),
                new Question("Q2", "Math", "Medium"),
                new Question("Q3", "Math", "Hard"),
                new Question("Q4", "Science", "Easy"),
                new Question("Q5", "Science", "Medium"),
                new Question("Q6", "Science", "Hard"),
                new Question("Q7", "Math", "Easy"),
                new Question("Q8", "Science", "Easy"),
            };
            var blueprint = new List<BlueprintRequirement>
            {
                new BlueprintRequirement { Topic = "Math", Difficulty = "Easy", Count = 2 },
                new BlueprintRequirement { Topic = "Science", Difficulty = "Medium", Count = 1 }
            };

            int seed = 42;
            var randomizer = new QuizRandomizer(questionBank, seed);
            var quiz = randomizer.BuildQuiz(blueprint);

            Console.WriteLine("Quiz:");
            foreach (var q in quiz)
            {
                Console.WriteLine($"{q.Topic} - {q.Difficulty}: {q.Text}");
            }
        }
    }
}