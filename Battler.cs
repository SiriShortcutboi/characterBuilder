using CharacterSpace;

public class Program
{
    static void Main()
    {
        
        
        //another exampple of an instance is Random random = new Random();

        //Character can be treated like a tpe, object IS a type
        //hero is an "instance" of object character
        CharacterBuilder hero = Battler.ChacterBuilder();
        Character hero = new Character("Doug");
        
        //hero.levelup();
        CharacterBuilder Hero()
        {
            
        }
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