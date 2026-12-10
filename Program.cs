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
        }
}
}
