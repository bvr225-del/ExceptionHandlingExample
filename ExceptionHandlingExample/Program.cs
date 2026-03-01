using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionHandlingExample
{
    internal class Program
    {
        /*
Errors are 2 types
1.compiletime error:if you write the code,in that time if you face any error ,we called that error is compiletime error.
2.Runtime error:if you execute the program if you face error at running the program that error we called runtime error.
*/
        /*
         * Exception Handling Synatx:
        =======================================
        ***To handle the Exceptions we have 3 blocks.(1.Try  block,2.Catch  block,3.Finally  block)*****
        ========
         Try       ===>(Try Block)
        {
        //code expected to generate a runtime ever
        }
        Catch (Exceptionclassname refrencevariable)    ====>(Catch Block)
        {
        // what to do in exception case
        }
        Finally             ====>(Finally Block)==>(it is optional not a mandatoory block)
        {
        //Finally block always write the code for object removing/cleanup code we will write it's optional(not a mandatory)
        //code to close the  object  (or) clearing/Removing the object data code written in finally block.
        }
        =========================================
        */
        static void Main(string[] args)
        {
            ArrayList obj = new ArrayList();//here you are creating a object for arraylist.
            string _collegeName = "JNTU";
            bool _isResult = true;
            int _employeeId = 1;
            try
            {//whaterver the c#code or c# llogic may be throw the errors that code we need to kept in this try block
             //By using Exception handling mechanism we can Handle the termination of the program at runtime..
                Dictionary<string, int> dictstringintObj = new Dictionary<string, int>();
                dictstringintObj.Add("1", 11);
                dictstringintObj.Add("2", 12);
                dictstringintObj.Add("3", 13);
                dictstringintObj.Add("4", 14);
                dictstringintObj.Add("5", 15);
                dictstringintObj.Add("6", 16);
                dictstringintObj.Add("7", 17);
                dictstringintObj.Add("8", 18);
                dictstringintObj.Add("8", 19);//here it will throw run time error.key should not duplicate.compiletime it will not throw any error.only runtime it will throw error.
                Console.WriteLine("==============I am printing string, int data starts here===============");
                foreach (KeyValuePair<string, int> kv in dictstringintObj)
                {
                    Console.WriteLine(kv.Key + " - " + kv.Value);
                }
                Console.WriteLine("==============I am printing string, int  data ends here===============");



                //Console is  a static class.we can access static class methods by using staticclassname.methodname();
                Console.WriteLine("hai");
            }//try close block
            catch (Exception ex)
            {
                //Exception is a predefined class.it is a parent class for all the the exception classes.it contains some properties to get the error information.
                // 
                var _exception1 = ex.ToString();//it converts to string format.
                var _exception2 = ex.Message;//Gets a message that describes the current exception.
                var _exception3 = ex.StackTrace;
                var _exception4 = ex.InnerException;

                Console.WriteLine("*****************************");
                Console.WriteLine(_exception1);

                Console.WriteLine("*****************************");

                Console.WriteLine("########################");
                Console.WriteLine(_exception2);
                Console.WriteLine("########################");
                Console.WriteLine(_exception3);
                Console.WriteLine("@@@@@@@@@@@@@@@@@@@@@@@@@");
                Console.WriteLine(_exception4);
                Console.WriteLine("$$$$$$$$$$$$$$$$$$$$$");
            }
            finally
            {//Each and everytime Finally block will be executed.
             //whether you are getting error or not no issue.finally block executed everytime.
             //Finally block we have written only object cleanup code and varibales data cleanup code.
             //In finally Block only object cleanupcode/destroying code or clearing the varibles code write here.
             //object cleanup code you can write here.
                obj = null;//To remove the object assign null value to object.
                _collegeName = null;//To clear the variable data use variablename=defaultvalue;
                _isResult = false;//assign the default value to your variable(to clear the dat of variable)
                _employeeId = 0;//assign the default value to your variable(to clear the dat of variable)
            }
            Console.ReadLine(); 
        }
    }
}

/*  conmbination of try,catch blocks
 *1)only Try block     (it will throw error)
 *2)try +catch     (valid scenario)
 *3) try +finally (valid scenario)
 *4)try+catch+finally (valid scenario)
 *
 *
 **/


/* error out put:
 * *****************************
System.ArgumentException: An item with the same key has already been added.
   at System.ThrowHelper.ThrowArgumentException(ExceptionResource resource)
   at System.Collections.Generic.Dictionary`2.Insert(TKey key, TValue value, Boolean add)
   at System.Collections.Generic.Dictionary`2.Add(TKey key, TValue value)
   at ExceptionHandlingExample.Program.Main(String[] args) in D:\My Examples Practise\C#\ExceptionHandlingExample\ExceptionHandlingExample\Program.cs:line 55
*****************************
########################
An item with the same key has already been added.
########################
   at System.ThrowHelper.ThrowArgumentException(ExceptionResource resource)
   at System.Collections.Generic.Dictionary`2.Insert(TKey key, TValue value, Boolean add)
   at System.Collections.Generic.Dictionary`2.Add(TKey key, TValue value)
   at ExceptionHandlingExample.Program.Main(String[] args) in D:\My Examples Practise\C#\ExceptionHandlingExample\ExceptionHandlingExample\Program.cs:line 55
@@@@@@@@@@@@@@@@@@@@@@@@@

$$$$$$$$$$$$$$$$$$$$$
*/