using System;

class Program{

    static void getValueA(){

        string a;
        int intA;
        bool isValid;

// continue from here, create another method for getting values for b and the operand, using the brute force approach first
        do{
        Console.WriteLine("Enter value a");
        a = Console.ReadLine();
        if(!int.TryParse(a, out intA)){
            isValid = false;
            Console.WriteLine("its not an int");
        }else{
            Console.WriteLine("its an int");
            isValid = true;
        }

        }while(!isValid);

        Console.WriteLine(intA.GetType());
        
    }

    static void calculator(){
        // string a;
        // string b;
        // char op;


 getValueA();     
    }

    static void Main(){
        calculator();
        
    }
}