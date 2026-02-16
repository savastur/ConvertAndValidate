using System.Linq.Expressions;
//Sturm Savage
//RCET2265
//Spring Semester 2026
//https://github.com/savastur/ConvertAndValidate.git
namespace ConvertAndValidate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please type a number to verify it's numeric deignation, or enter \"Q\" to quit.");
            string userInput = "";
            bool endLoop = false;
            do
            {
                userInput = Console.ReadLine();
                //Integer output if static bool is true
                if (ConvertToIntegerInt(userInput, out int convertedValue))
                {
                    Console.WriteLine($"Conversion succesful! Your result is int: {convertedValue}");
                   
                }
                //Double output if static bool is true
                if (ConvertToDBL(userInput, out double decimalValue))
                {
                    Console.WriteLine($"Conversion succesful! Your result is double value: {decimalValue}");
                }
                //non numeric catch and end loop code.
                else
                {
                    Console.WriteLine($"{userInput} is not a number please try again.");
                    if (userInput == "q" || userInput == "Q")
                    {
                        Console.WriteLine("Have a nice day!!");
                        endLoop = true;
                    }
                }   
                                     
                                             
            }
            while (!endLoop);
            //pause
            Console.Read();
            

        }
        //integer verification
        static bool ConvertToIntegerInt(string input, out int result) //static bool requires two arguments (input and output) input is userInput and out is the number conversion
        {
            try
            {
                result = Convert.ToInt16(input);
                return true; //return tells the scope (static bool) when it's complete
            }
            catch
            {
                result = 0;
                return false; 
            }
        }
        //Decimal verification 
        static bool ConvertToDBL(string input, out double result) 
        {
            try
            {
                result = Convert.ToDouble(input);
                return true;
            }
            catch
            {
                result = 0;
                return false;
            }
        }
}
    }
