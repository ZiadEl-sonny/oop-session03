using oop_session02;
using oop_session02.Delivery;
using oop_session02.Shipments;
using oop_session03.Delivery;
using System.Collections;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using System.Text;
using static System.Reflection.Metadata.BlobBuilder;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part1
            #region Overloading, Overriding, and Binding
            #region Overloading, Overriding
            //a) What is the difference between Method Overloading and Method Overriding?

            //  -Two or more methods in the same class share one name but have a
            //  different parameter list(different number of parameters, different
            //  types, or a different order of types).
            //- The return type alone cannot make an overload.Overloads must differ
            //  in their parameters.
            //- The compiler picks the right version from the arguments you pass,
            //  so it is resolved at compile time (static binding).
            //- It does not need inheritance.


            //Method Overriding
            //-A derived class replaces the implementation of a method it inherited.
            //- The base method must be marked virtual (or abstract), and the derived
            //  method must be marked override, with the same name, the same
            //  parameters and the same return type.
            //- It requires inheritance, and the version that runs depends on the real
            //  type of the object, not on the type of the variable, so it is resolved
            //  at run time(dynamic binding).
            #endregion

            #region Binding
            //  Static Binding
            //-The compiler decides which method body will run while compiling.
            //- Used with: non -virtual methods, static methods, private methods, and
            //  overloaded methods(the choice is made from the argument types).
            //- The declared type of the variable decides the call.
            //- Faster, because the target is fixed in the compiled code.

            //  Dynamic Binding
            //-The decision is postponed to run time, and the CLR looks at the actual
            //  object the variable points to.
            //- Used with virtual methods that are overridden in derived classes.
            //- The real type of the object decides the call, which is exactly what
            //  polymorphism means.
            #endregion


            #endregion

            #region Sealed Classes and Methods

            //What is the purpose of the sealed keyword when applied to a class?

            //sealed on a class means the class cannot be inherited from.No other class
            //can use it as a base class; trying to do so is a compile error.

            //b) What is the difference between a sealed class and a sealed method?

            //sealed class
            //-Applies to the whole type.
            //-Blocks inheritance completely: no derived class at all.
            //- It can itself inherit from another class, it just cannot be a base.

            //sealed method
            //- Applies to a single member, not to the type.
            //- It must be an override of a virtual method
            //- It blocks further overriding of that one method in classes that derive
            //  from this class, while the class itself stays inheritable and its other
            //  members can still be overridden.

            //c) Can a sealed method be overridden? Why?


            //-A sealed method is already an override; sealed means "this is the final
            //  implementation of this virtual method".
            //- If a class derives from the class that sealed the method and tries to
            //  override it
            //- The whole point of sealing is the guarantee that the behavior cannot be
            //  changed by any class further down the hierarchy, so allowing another
            //  override would defeat the purpose.





            #endregion

            #endregion

            // a. Create a Driver.
            Driver driver = new Driver("D001", "Ahmed Mohamed", "01012345678");

            // b. Create a DeliveryCenter.
            DeliveryCenter deliveryCenter = new DeliveryCenter("Main Delivery Center");

            // c. Assign the Driver to the DeliveryCenter.
            deliveryCenter.Driver = driver;

            // d. Create one StandardShipment.
            DeliveryAddress standardAddress = new DeliveryAddress("Cairo", "Abbas El Akkad", 12);
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, standardAddress);

            // e. Create one ExpressShipment.
            DeliveryAddress expressAddress = new DeliveryAddress("Giza", "El Haram", 25);
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, expressAddress, 30);

            // f. Create one InternationalShipment.
            DeliveryAddress internationalAddress = new DeliveryAddress("Alexandria", "Corniche", 7);
            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, internationalAddress, "Germany", 100);

            // g. Add all shipments to the DeliveryCenter.
            deliveryCenter.AddShipment(standard);
            deliveryCenter.AddShipment(express);
            deliveryCenter.AddShipment(international);

            PrintSeparator('=');
            Console.WriteLine("Delivery Center");
            PrintSeparator('=');
            Console.WriteLine();
            Console.WriteLine($"Driver : {deliveryCenter.Driver.FullName}");
            Console.WriteLine();

            // h. Print all shipments using PrintAllShipments().
            deliveryCenter.PrintAllShipments();

            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.
            // NOTE : the sheet's Expected Output shows only one line per shipment here
            // ("Standard Shipment Printed Successfully."), but item 7 says this method
            // must call shipment.PrintShipment(), so the full block is printed.
            PrintSeparator('=');
            Console.WriteLine();
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine();

            // j. Demonstrate both versions of UpdateWeight().
            PrintSeparator('=');
            Console.WriteLine();
            Console.WriteLine("Updating Weight...");
            Console.WriteLine();
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            Console.WriteLine();

            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            Console.WriteLine();

            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
            Console.WriteLine();

            // k. Build a Shipment[] holding mixed types and print all of them in a loop.
            PrintSeparator('=');
            Console.WriteLine();
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine();

            Shipment[] mixedShipments = { standard, express, international };

            foreach (Shipment shipment in mixedShipments)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }

            PrintSeparator('=');

            // l. The sealed class and the sealed method are shown here as comments,
            // so the console output stays identical to the sheet's Expected Output.
            //
            // sealed class :
            //     CompletedShipment completed = new CompletedShipment("SH004", "Tablet", 1, 50, standardAddress);
            //     completed.PrintShipment();
            //     // class DeliveredShipment : CompletedShipment { }   // error : cannot inherit from a sealed class
            //
            // sealed method :
            //     PriorityInternationalShipment priority = new PriorityInternationalShipment(
            //         "SH005", "Monitor", 4, 90, internationalAddress, "Germany", 120);
            //     Console.WriteLine(priority.GenerateCustomsReport());
            //     // class SameDayPriority : PriorityInternationalShipment { public override string GenerateCustomsReport() ... }
            //     // error : the sealed override cannot be overridden again
        }

        static void PrintSeparator(char symbol)
        {
            Console.WriteLine(new string(symbol, 42));
        }

    }
}

