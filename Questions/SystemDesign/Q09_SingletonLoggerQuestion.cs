// File: Questions/SystemDesign/Q09_SingletonLoggerQuestion.cs
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.SystemDesign
{
    public class Q09_SingletonLoggerQuestion : ICodingQuestion
    {
        public void Execute()
        {
            AppLogger.Instance.Log("Question 9: Singleton logger demo - first log");
            AppLogger.Instance.Log("Second log from the same instance");
        }
    }
}
