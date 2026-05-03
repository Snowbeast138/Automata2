using System;

using static System.Console;

public class Automata
{
    public List<string> States { get; set; } = ["q0", "q1", "q2"];

    public List<string> Alphabet = ["0", "1"];

    public string InitialState = "q0";

    public List<string> FinalStates = ["q1"];

    public string indexCurrentState = "q0";
}

class Program
{
    public  static void  Main(string[] args)
    {
        bool exit = false;
        do
        {
            WriteLine("Automata Menu:");
            WriteLine("1. Verify is it A Valid Word");
            WriteLine("2. Exit");
            Write("Select an option: ");
            string choice = ReadLine();

            switch (choice)
            {
                case "1":
                    //Verify word
                    VerifyWord();
                    break;
                case "2":
                    exit = true;
                    break;
                default:
                    WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
        while (!exit);
    }

    public  static void VerifyWord()
    {
        string word;
        do
        {
            WriteLine("------------------------------");
            Write("Enter a word to verify:");
            word = ReadLine();
        } while(VerifyAlphabet(word) == false);
    
        Automata automata = new Automata();

        foreach(char ch in word)
        {
            if(ch == '0')
            {
                switch (automata.indexCurrentState)
                {
                    case "q0":
                        automata.indexCurrentState = "q1";
                        break;
                    case "q1":
                        automata.indexCurrentState = "q1";
                        break;
                    case "q2":
                        automata.indexCurrentState = "q1";
                        break;
                }
            }
            else if(ch == '1')
            {
                switch (automata.indexCurrentState)
                {
                    case "q0":
                        automata.indexCurrentState = "q2";
                        break;
                    case "q1":
                        automata.indexCurrentState = "q2";
                        break;
                    case "q2":
                        automata.indexCurrentState = "q2";
                        break;
                }
            }
        }

        if(automata.FinalStates.Contains(automata.indexCurrentState))
        {
            WriteLine("The word is valid.");
        }
        else
        {
            WriteLine("The word is invalid.");
        }

        WriteLine("-------------------------");
    }

    public  static bool VerifyAlphabet(string word)
    {
        Automata automata = new Automata();

        foreach (char c in word)
        {
            if (!automata.Alphabet.Contains(c.ToString()))
            {
                WriteLine($"Invalid character '{c}' found in the word.");
                return false;
            }
        }
        return true;

    }

}
