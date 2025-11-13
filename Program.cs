// using System;

// class Program{

//     static int getValueA(){

//         string a;
//         int intA;
//         bool isValid;

//         do{
//         Console.WriteLine("Enter value a");
//         a = Console.ReadLine();
//         if(!int.TryParse(a, out intA)){
//             isValid = false;
//             Console.WriteLine("its not an int");
//         }else{
//             Console.WriteLine("its an int");
//             isValid = true;
//         }

//         }while(!isValid);

//         Console.WriteLine(intA.GetType());
//         return intA;
        
//     }


//     static int getValueB(){

//         string b;
//         int intB;
//         bool isValid;

//         do{
//         Console.WriteLine("Enter value b");
//         b = Console.ReadLine();
//         if(!int.TryParse(b, out intB)){
//             isValid = false;
//             Console.WriteLine("its not an int");
//         }else{
//             Console.WriteLine("its an int");
//             isValid = true;
//         }

//         }while(!isValid);

//         Console.WriteLine(intB.GetType());
//         return intB;
        
//     }


//     static void getOp(){

//         int a = getValueA();
//         int b = getValueB();


//         Console.WriteLine("choose operand from below:\n +\n -\n *\n /\n");
//         string op = Console.ReadLine();

//         bool isValidOp;
//         do{
//         switch (op)
//         {
//             case "+":
//                 Console.WriteLine(addNums(a, b)) ;
//                 break;
//             case "-":
//                 Console.WriteLine(subNums(a, b));
//                 break;
//             case "*":
//                 Console.WriteLine(multNums(a, b));
//                 break;
//             case "/":
//                 Console.WriteLine(divNums(a, b));
//                 break;

//             default:
//                 Console.WriteLine("Please enter a valid operand");
//                 isValidOp = false;
//                 break;
//         }
//         }while(!isValidOp);

     
//     }

//     static int addNums(int a, int b){
//         return (a+b);
//     }

//      static int subNums(int a, int b){
//         return a-b;
//     }
//      static int multNums(int a, int b){
//         return a*b;
//     }
//      static int divNums(int a, int b){
//         return a/b;
//     }


//     static void Main(){
//         Console.WriteLine("Type 'exit' to exit calculator");
//         string command = Console.ReadLine();
//         bool keepGoing = true;
//         do{
//             if(command == "exit"){
//             keepGoing = false;
//             }else{
//                 getOp();
//                 keepGoing = true;    
//             }

//         }while(keepGoing);
        
//     }
// }



using System;
using System.IO.Pipes;


namespace SimpleCalculator
{
    class Calculator
    {
        static void Main()
        {
            Console.WriteLine("Welcome to simple calculator.");
            Console.WriteLine("Enter \"exit\" to exit the app at any time.");


            while (true)
            {

                try
                {
                    double num1 = GetNum("Enter first value:");
                    double num2 = GetNum("Enter second value:");

                    Console.WriteLine("Enter operand: \n + | - | * | /");
                    string op = Console.ReadLine();

                    if(op.ToLower() == "exit")
                    {
                        break;
                    }

                    double result = 0;

                    bool isValidOp;

                    switch (op)
                    {
                        case "+":
                            result = addNums(num1, num2);
                            isValidOp = true;
                            break;
                        case "-":
                            result = subNums(num1, num2);
                            isValidOp = true;
                            break;

                        case "*":
                            result = multNums(num1, num2);
                            isValidOp = true;
                            break;

                        case "/":
                            result = divNums(num1, num2);
                            isValidOp = true;
                            break;

                        default:
                            Console.WriteLine("Please enter a valid operand");
                            isValidOp = false;
                            break;
                    }

                    Console.WriteLine($"{num1} {op} {num2} = {result}");

                }
                catch (DivideByZeroException e)
                {
                    Console.WriteLine($"An error occured: {e}");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }


            }
        }


        static double GetNum(string prompt)
        {
            double num;

            while (true)
            {

                Console.WriteLine(prompt);
                string input = Console.ReadLine();


                if (input.ToLower() == "exit")
                {
                    Console.WriteLine("Exitig calculator");
                    Environment.Exit(0);
                }
                if (double.TryParse(input, out num))
                {
                    return num;
                }

                else
                {
                    Console.WriteLine("Invalid input");
                }
            }
        }

        static double addNums(double a, double b)
        {
            return a + b;
        }

        static double subNums(double a, double b)
        {
            return a - b;
        }
        static double multNums(double a, double b)
        {
            return a * b;
        }
        static double divNums(double a, double b)
        {

            if (b == 0)
            {
                throw new DivideByZeroException("Error: cannot divide by 0");
            }

            return a / b;

        }

    }
}

 