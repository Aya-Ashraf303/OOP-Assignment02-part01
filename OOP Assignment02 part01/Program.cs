namespace OOP_Assignment02_part01
{
    internal class Program
    {
        #region Properities
        private decimal _price;
        private int _amount;
        public decimal TotalPrice => _price * _amount;
        public Program(decimal price, int amount)
        {
            _price = price;
            _amount = amount;
        }

        #endregion

        static void Main(string[] args)
        {
            #region Q01
            //    public class BankAccount
            //{
            //    public string Owner;
            //    public double Balance;

            //    public void Withdraw(double amount)
            //    {
            //        Balance -= amount;
            //    }
            //}

            /*a) Identify at least two problems with this design from an encapsulation perspective*/
            // 1- The fields `Owner` and `Balance` are public, which means they can be accessed and modified directly from outside the class .
            // 2- The `Withdraw` method does not have any validation to check if the withdrawal amount is greater than the balance or if it is a negative number.

            /* b) Describe how you would fix this class to follow proper encapsulation principles. You do not need to write the full code.*/
            // To fix this class, I would make the fields `Owner` and `Balance` private and provide public properties to access them.
            // I would also add validation logic in the `Withdraw` method to ensure that the withdrawal amount is valid and does not exceed the balance.

            /* c) Explain why exposing fields directly (as public) is considered a bad practice in OOP.*/
            // Exposing fields directly is considered a bad practice because it breaks encapsulation, It allows external code to modify the internal state of the object without any control or validation.

            #endregion

            #region Q02
            /* Q02 : What is the difference between a field and a property in C#? 
                     * Field : is a Direct data storage , breaks Encapsulation  , No Validation
                     * Property : is Controlled access , Enforces Encapsulation , Can Validate 

             * Can a property contain logic?
                     * Yes , a property can contain logic in its getter and setter.

             * Give an example of a read-only property that returns a calculated value.*/

            Program program = new Program(100 , 50);
                Console.WriteLine($"Total Price  is : {program.TotalPrice}");
            #endregion

            #region Q03
            //public class StudentRegister
            //{
            //    private string[] names = new string[5];

            //public string this[int index]
            //{
            //    get { return names[index]; }
            //    set { names[index] = value; }
            //}

            /* a) What is `this[int index]` called? Explain its purpose.*/
            // It is called Indexer . Indexers are used to allow accessing an abject using array-like syntax []
            // This indexer is used to return student name by its index (which is indexer param )

            /* b) What happens if someone writes `register[10] = "Ali";` ? How would you make the indexer safer?*/
            // This will cause an `IndexOutOfRangeException` 
            // To make it safer we have to check if an index is greater than or equal 0 and index < names.Length.

            /*c) Can a class have more than one indexer? If yes, give an example of when that would be useful.*/
            // Yes , a class can have more than one indexer if they have different parameter types 
            #endregion

            #region Q04
            //public class Order
            // {
            //public static int TotalOrders = 0;
            //public string Item;

            //public Order(string item)
            //{
            //    Item = item;
            //    TotalOrders++;
            //}

            /* a) What does the `static` keyword mean on `TotalOrders`? How is it different from the `Item` field?*/
            //  The static keyword means that  `TotalOrders` belongs to the type itself, not to a specific object instance.
            // But ` Item ` belongs to an object and it is called instance member 
            /*b) Can a static method inside `Order` access the `Item` field directly? Why or why not?*/
            // No , Because we can not use a non-static field into a static method 
            #endregion
        }
    }
}
