using System;
using System.Collections;

namespace ConsoleApp1
{
    interface I_Calc{
        int Less(int value);
        int Greater(int value);
    }

    interface I_Calc2{
        int CountofDistinct();
        int EqualToValue(int valueToCompare);
    }

    interface I_Output{
        void ShowEven();
        void ShowOdd();
    }

    class MyArray : I_Calc, I_Output, I_Calc2
    {
        public int[] Array { get; set; } = new int[5] { 112, 85, 85, 34, 54 };
        public int Greater(int valueToCompare){
            int countof_greaters = 0;
            for (int i = 0; i < Array.Length; i++)
            {
                if (Array[i] > valueToCompare)
                {
                    countof_greaters += 1;
                }
        }
            return countof_greaters;
        }

        public int Less(int valueToCompare)
        {
            int countof_lesses = 0;
            for (int i = 0; i < Array.Length; i++)
            {
                if (Array[i] < valueToCompare)
                {
                    countof_lesses += 1;
                }
            }
            return countof_lesses;
        }

        public void ShowEven(){
            Console.WriteLine("EVENS:");
            for (int i = 0; i < Array.Length; i++)
            {
                if (Array[i] % 2 == 0)
                {
                    Console.WriteLine(Array[i]);
                }
            }
        }

        public void ShowOdd(){
            Console.WriteLine("ODDS:");
            for (int i = 0; i < Array.Length; i++){
                if (Array[i] % 2 == 1){
                    Console.WriteLine(Array[i]);
                }
            }
        }

        public int CountofDistinct(){
            int countof_distincts = 0;
            for (int i = 0; i < Array.Length; i++){
                for (int j = 0; j < Array.Length; j++){
                    if (Array[i] == Array[j] && i != j){
                        countof_distincts++;
                    }
                }

            }
            int result = Array.Length - countof_distincts;
            return result;
        }

        public int EqualToValue(int valueToCompare){
            int countof_equals = 0;
            for (int i = 0; i < Array.Length; i++) {
                if (Array[i] == valueToCompare) {
                    countof_equals++;
                }
            }
            return countof_equals;
        }

    }

    internal class Program{
        static void Main(string[] args){
            var arr = new MyArray();
            
            //Array Length = 5

            // ValueToCompareLess
            Console.WriteLine(arr.Less(56));


            // ValueToCompareLess
            Console.WriteLine(arr.Greater(56));

            Console.WriteLine();

            // ShowEven
            arr.ShowEven();

            // ShowOdd
            arr.ShowOdd();

            Console.WriteLine();

            // CountOfDistincs
            Console.WriteLine(arr.CountofDistinct());

            // EqualToValue
            Console.WriteLine(arr.EqualToValue(56));

        }
    }
}