using System.Collections;
using System.Numerics;

namespace Demo
{
    internal class Program
    {
        //public static int SumArrayList(ArrayList? arrayList)
        //{
        //    int Sum = 0;
        //    if (arrayList is not null)
        //    {
        //        for (int i = 0; i < arrayList.Count; i++)
        //        {
        //            Sum += (int?) arrayList[i] ?? 0;
        //        }
        //    }
        //    return Sum;
        //}



        static void Main(string[] args)
        {

            #region ArrayList

            // ArrayList Internally Is An Array Of Object
            // ArrayList Has Capacity Which Is Number Of Elements That it Can Hold
            // ArrayList Has Count Which Is Number Of Elements That is Actually Hold
            // _items = new Array Of Object [size = 0]

            #region Add Element
            //Console.WriteLine("========Add Element =======");
            //array.Add(1); // Boxing 
            //// Add new Element To End Of Array List

            //Console.WriteLine("After Adding First");
            //Console.WriteLine($"Capasity : {array.Capacity} and Count : {array.Count}");


            //array.AddRange(new int[] { 2, 3, 4 });
            //Console.WriteLine("After Adding 2nd , 3nd , 4nd Element");
            //Console.WriteLine($"Capasity : {array.Capacity} and Count : {array.Count}");

            //array.Add(5);
            //Console.WriteLine("After Adding 5th Element");
            //Console.WriteLine($"Capasity : {array.Capacity} and Count : {array.Count}");









            #endregion

            #region Insert Element
            //Console.WriteLine("=======Insert Element=======");
            //Console.WriteLine($"Capasity : {array.Capacity} and Count : {array.Count}");
            //foreach (var item in array)Console.WriteLine($"{item}");
            //array.Insert(1, 10);

            //Console.WriteLine("\n After Inserting 10 in Index 1");
            //foreach (var item in array)Console.WriteLine($"{item}");

            //array.Insert(6, 20);
            //Console.WriteLine("\n After Inserting 20 in Index 6");
            //foreach (var item in array) Console.WriteLine($"{item}");


            #endregion

            #region Trim Space
            //Console.WriteLine("=======Trim Space=======");
            //Console.WriteLine($"Capasity : {array.Capacity} and Count : {array.Count}");
            //foreach (var item in array) Console.WriteLine($"{item}");
            //array.TrimToSize();
            //Console.WriteLine("\nAfter TRIM");
            //Console.WriteLine($"Capasity : {array.Capacity} and Count : {array.Count}");

            //array.Add(100);
            //Console.WriteLine("After Adding 100");
            ////Create New Array Withe The Double Size Of Old Array
            //Console.WriteLine($"Capasity : {array.Capacity} and Count : {array.Count}");
            #endregion

            #region Remove Element
            //Console.WriteLine("=======Remove Element=======");
            //Console.WriteLine($"Capasity : {array.Capacity} and Count : {array.Count}");
            //foreach (var item in array) Console.WriteLine($"{item}");

            //array.Remove(10); // Remove The First Occerance For This Element
            //Console.WriteLine("\n After Removing 10 ");
            //foreach (var item in array) Console.WriteLine($"{item}");

            //array.RemoveAt(0);
            //Console.WriteLine("\n After Removing index 0 ");
            //foreach (var item in array) Console.WriteLine($"{item}");

            //array.RemoveRange(1,2);
            //Console.WriteLine("\n After Removing Two Elements From index 1");
            //foreach (var item in array) Console.WriteLine($"{item}");


            #endregion

            #region Access Element Like Array Using Indexer

            //Console.WriteLine("=======Access Element Like Array Using Indexer=======");
            //Console.WriteLine($"Capasity : {array.Capacity} and Count : {array.Count}");
            //foreach (var item in array) Console.WriteLine($"{item}");

            //int? FirstElement = (int?)array[0];
            //Console.WriteLine($"First Element = {FirstElement}");


            //Console.WriteLine("use Indexer To Change Value");
            //array[0] = 200; // Boxing
            //foreach (var item in array) Console.WriteLine($"{item}");



            #endregion

            #region Check If Elements Exist 
            //Console.WriteLine("=======Check If Elements Exist =======");
            //foreach (var item in array) Console.WriteLine($"{item}");
            //bool flag = array.Contains(100);
            //Console.WriteLine($"Flag is {flag}");

            #endregion

            #region Using 3 Constructors
            //ArrayList array = new ArrayList(10) {10,20,30,40,50,60 };
            //Console.WriteLine("new ArrayList()");

            //Console.WriteLine($"Capasity : {array.Capacity} and Count : {array.Count}");

            //array = new ArrayList(11) {20,30,50,100,80 };
            //Console.WriteLine($"Capasity : {array.Capacity} and Count : {array.Count}");

            //array = new ArrayList(new int[] {1,2,3,4,5 });
            //Console.WriteLine("new ArrayList()");

            //Console.WriteLine($"Capasity : {array.Capacity} and Count : {array.Count}");

            #endregion

            #region Type Saftey

            //ArrayList arrayList = new ArrayList(5);
            //arrayList.Add(1);//Boxing
            //arrayList.Add(2);//Boxing
            //arrayList.Add(3);//Boxing
            //arrayList.Add(4);//Boxing
            ////arrayList.Add("Route");// Can Not Enforce Type Saftey

            ////int Result = SumArrayList(arrayList);
            ////Console.WriteLine(Result);

            //foreach (var item in arrayList) //Un Boxing
            //{
            //    Console.WriteLine(item);
            //}



            #endregion


            #endregion














        }
    }
}
