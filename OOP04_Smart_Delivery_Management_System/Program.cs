namespace OOP04_Smart_Delivery_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01_a
            /*
             Abstraction is an OOP concept that hides implementation details and exposes only the necessary functionality to the user. It is commonly achieved using abstract classes and interfaces.
             */
            #endregion

            #region Q01_b
            /*
             - Reduces complexity by hiding implementation details.
             - Improves security by preventing direct access to internal data and logic.
             - Makes code easier to maintain because internal implementations can change without affecting users oftheclass.
             - Promotes reusability by providing clear and simple interfaces.
             */
            #endregion

            #region Q02_a
            /*
             * Abstract Class
              - Can contain both abstract and implemented methods
              - Can have fields (instance variables).
              - Can have constructors.
              - Can have access modifiers (public, protected, private).
              - Used when related classes share common behavior and data.
              - A class can inherit from only one abstract class.
            
             * Interface
              - Can only contain method signatures (no implementation).
              - Cannot have fields (instance variables).
              - Cannot have constructors.
              - All members are public by default.
              - Used to define a contract that multiple classes can implement.
              - A class can implement multiple interfaces.
             */
            #endregion

            #region Q02_b
            /*
             - Different classes need the same capability
             - You need multiple inheritance of behavior
             - You only want to specify what must be done, not how it is done
             */
            #endregion

            #region Q02_c
            /*
             - Can a class inherit from multiple abstract classes?
                No, a class can inherit from only one abstract class.

            - Can a class implement multiple interfaces?
                Yes, a class can implement multiple interfaces.
             */
            #endregion
        }
    }
}

