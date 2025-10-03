class main
{
    
    static String equasion = "";
    public static void Main(string[] args)
    {
        welcome();
        calculator();
    }

    static void calculator()
    {
        
                enterEquasion();
                
                char[] chars = equasion.ToCharArray();
        
                int answer = getEquasoins(chars);
                
                Console.WriteLine("Odpowiedz: " + answer);
                
        
    }

    static void welcome()
    {
        Console.WriteLine("Witaj w kalkulatorze");
        Console.Write("Wpisz dzialanie: ");

        
    }
    static void enterEquasion()
    {
        equasion = Console.ReadLine();
    }

    static int getEquasoins(char[] chars)
    {
        string first = "";
        string second = "";
        char numberChar = '\0'; 
        bool isSecond = false;

        foreach (char c in chars)
        {
            if (char.IsDigit(c))
            {
                if (!isSecond)
                    first += c;   
                else
                    second += c; 
            }
            else
            {
                numberChar = c;  
                isSecond = true;  
            }
        }

        int firstNumber = int.Parse(first);
        int secondNumber = int.Parse(second);
        
        int answer = 0;
       
        switch(numberChar)
        {
            case '+':
                answer = firstNumber + secondNumber;
                return answer;
                break;
            case '-':
                answer = firstNumber - secondNumber;
                return answer;
                break;
            case '*':
                answer = firstNumber * secondNumber;
                return answer;
                break;
            case '/':
                if (secondNumber == 0)
                {
                    Console.WriteLine("Nie mozna dzielic przez zero");
                    calculator();
                }
                else
                {
                    answer = firstNumber / secondNumber;
                    return answer;
                }
                break;
            default:
                Console.WriteLine("Cos poszlo nie tak");
                calculator();
                break;
        }
        return answer;
        
        
    }
}