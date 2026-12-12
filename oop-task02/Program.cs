namespace oop_task02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 (Theoretical)

            // a) What is the difference between a class and a struct?

            // Class:
            //  Reference type.
            //  Supports inheritance.
            //  Copying a class variable copies the reference.

            // Struct:
            //  Value type.
            //  Does not support class inheritance.
            //  Copying a struct variable copies its value.

            // b) Why are classes more suitable than structs for large applications?

            // Because classes support inheritance, polymorphism, and code reusability,
            // making large applications easier to maintain and extend.

            #endregion

            #region Q2 (Theoretical)

            // a) Which class is the parent class?
            // Shipment

            // b) Which class is the child class?
            // ExpressShipment

            // c) What members are inherited by ExpressShipment?
            // TrackingCode property

            // d) Why is inheritance better than duplicating the same code in multiple classes?

            // Because inheritance allows code reuse, reduces code duplication, and makes maintenance easier.

            #endregion
        }
    }
}
