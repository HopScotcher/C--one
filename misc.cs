//             string name;
//             bool isValid;
//             do
//             {

//                 Console.WriteLine("enter your name");
//                 name = Console.ReadLine();



//                 isValid = !string.IsNullOrWhiteSpace(name) && IsAllLetters(name);

//                 if (!isValid)
//                 {
//                     Console.WriteLine("Invalid input");
//                 }
//             }
//             while (!isValid);
        

//         static bool IsAllLetters(string input)
//         {
//             foreach (char c in input)
//             {
//                 if (!char.IsLetter(c))
//                     return false;
//             }

//             return true;
//         }
 

// // iterating through 2D array with for loop
// static void MyProgram()
// {

//     int[,] numbers = { { 1, 4, 2 }, { 3, 6, 8 } };

//     for (int i = 0; i < numbers.GetLength(0); i++)
//     {
//         for (int j = 0; j < numbers.GetLength(1); j++)
//         {
//             Console.WriteLine(numbers[i, j]);
//         }
//     }
// }




/* Method overloading */

// using System;

// class Program
// {
//     static int PlusMethodInt(int x, int y)
//     {
//         return x + y;
//     }

//     static double PlusMethodDouble(double x, double y)
//     {
//         return x + y;
//     }

//     static void Main(string[] args)
//     {
//         int myNum1 = PlusMethodInt(8, 5);
//         double myNum2 = PlusMethodDouble(4.3, 6.26);
//         Console.WriteLine("Int: " + myNum1);
//         Console.WriteLine("Double: " + myNum2);
//     }
// }


// using System;

// class Program{

//      class Car{
//         string color;
//         int price;
//         string name;

//         public void speed(){
//             Console.WriteLine("CAr go vroom!");
//         }

//         /* A constructor   */
//         public Car(string modelColor, int modelPrice, string modelName){
//             color = modelColor;
//             price = modelPrice;
//             name = modelName;
//         }

//     static void Main(){

//         Car Porsche = new Car("white", 3_000_000, "911");
//         Car Ford = new Car("black", 5_000_000, "Ranger");
     

//         Console.WriteLine(Porsche.name);
//         Console.WriteLine(Ford.price);
//     }}
// }



/*   ENCAPSULATION WITH PROPERTIES  */

// using System;

// class Car{
//     public string model = "Porsche";
//     private int mileage = 30_000;
//     /*   A property   */
//     public int Mileage {
//         get {return mileage;}
//         private set {mileage = value;}
//     }

//     public int ResetMileage(int newMileage){
//         Mileage = newMileage;
//         return Mileage;
//     }
// }

// class Program{
//     static void Main(string[] args){
//         Car myCar = new Car();
//         Car oldCar = new Car();

//         // oldCar.Mileage = 23_000;
//         oldCar.ResetMileage(23_000);
        

//         Console.WriteLine(myCar.model);
//         Console.WriteLine(oldCar.Mileage);
//     }

// }




/*  ABSTRACT CLASS, ONLY ACCESSED FULLY THROUGH INHERITANCE, BUT CAN ACCESS SOME OF ITS MEMBERS THROUGH A BASE-CLASS REFERENCE. */
// using System;

// class Program{

//     public abstract class Vehicle{
        
//         public abstract void bodyKit();

//     }

//     class Car: Vehicle{
//         public override void bodyKit()
//         {
//         Console.WriteLine("bodykit is vw");
//     }}


//     static void Main(string[] arg){

//         Car myBenz = new Car();
//         myBenz.bodyKit();
    
         
//     }
// }




/*    OF INTERFACES AND CLASSES */

// using System;

// class Program{

//     static void Main(string[] arg){
//         Goat myGoat = new Goat();
//         myGoat.eats();
//     }

// }


// interface IAnimal
// {
//    public void eats();
//    public void shits(); 
// }


// class Goat: IAnimal{
//     public void eats(){
//         Console.WriteLine("Goats eat shrubs");
//     }

//     public void shits(){
//         Console.WriteLine("Goats shit pebbles");
//     }
// }


/*    ENUMS - enumerations; statically mapped values. by default starts at 0      */

// using System;

// class Program{
// static void Main(string[] args){
//     int myDays = (int) Days.Wednesday;
//     Console.WriteLine(myDays);
// }

// }
 

//  enum Days{
//     Monday,
//     Tuesday,
//     Wednesday,
// }


/*  FILES    */

// using System.IO;

// string writeText = "I am inevitable";
// File.WriteAllText("myfile.txt", writeText);


// string readText = File.ReadAllText("myfile.txt");
// Console.WriteLine(readText);















