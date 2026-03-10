using System;
using CharacterSpace;

public class Program
{
    static void Main()
    {
        //another exampple of an instance is Random random = new Random();

        //Character can be treated like a tpe, object IS a type
        //hero is an "instance" of object character
        
        Character hero = new Character("Doug");
        //hero.levelup();

        int num = GetNumber();

    }




    public static int GetNumber()
    {
        return 5;
    }

    public static Characteristics CharacterBuilder()
    {
        Random random = new Random();
        List<string> names = new List<string>()
        {
            "Kevin", "Doug", "Kevin", "Kevin", "Dave", "Bob", 
        };
        int number = random.Next(0, names.Count());
        return new Chacter (names[number]);
    }

    static void levelup;
}