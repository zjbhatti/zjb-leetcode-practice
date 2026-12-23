using Practice;
using System;
using System.Globalization;

Console.WriteLine("Hello world from twoNumberSum program:");
var testTwoSumNumber = new TestTwoSumNumber();
testTwoSumNumber.Testme();
var find2ndLargestNumber = new Find2ndLargetNumber();
find2ndLargestNumber.Find2ndLargest();
//------------------------------------------

// Console.WriteLine("This program is checking is there any duplicate in array int");
// var checkDuplicate=new CheckDuplicateinArrayInt();
// bool result = checkDuplicate.TestDuplicate();
// Console.WriteLine("The result for duplicate is: {0}", result);
//-------------------------------------------

// Console.WriteLine("This program show the number of duplicate char in string");
// var anaGram=new Anagram();
// anaGram.TestDuplicateCount();
// var result=anaGram.TestAnagram();
// Console.WriteLine("Anagram is: {0}", result);

//--------------------------------------------
//Console.WriteLine("This is program to check the Stack and we are using bracket like ({[]}) ");
//Console.WriteLine("please give the brackets");
//string? input=Console.ReadLine ();
//var stackTest=new StackTest();
//bool result =stackTest.BracketTest(input);
//Console.WriteLine("Brackets are good: {0}", result);


//--------------------------------------------

//Binary Search is nothing but the search algorithm which is used to find the target number in the sorted array.
//It works by repeatedly dividing the search interval in half.
//If the value of the target number is less than the middle element of the interval,
//it continues searching in the lower half, otherwise it continues searching in the upper half.
//This process continues until the target number is found or the search interval is empty.
Console.WriteLine("This is program to check the Binary Search in array");
int[] Num = Console.ReadLine().Split(',').Select(int.Parse).ToArray();
Console.WriteLine("Please give the target number");
int target = int.Parse(Console.ReadLine());
var binarySearch = new BinarySearch();
int result = binarySearch.Search(Num, target);
Console.WriteLine($"Target number {target} is in index: {result}");

//---------------------------------------------------------------
// Test Reverse string with two pointer moves
ReverseString.DoReverseString();
    Console.WriteLine("This is the reverse string");

// Test Palindrome string with two pointer moves
bool result1=CheckPalinDrome.CheckPalinDromeString();
    Console.WriteLine(result1);

//Bubble sort test
BubbleSort.DoBubbleSort();
    Console.WriteLine("This is the bubble sort test");


//---------------------------------------------------------------
// Test Concurrent class
Console.WriteLine("Test concurrent class for item. we running parallet task here");

List<Task> tasks = new List<Task>();
ConcurrentCart cart= new ConcurrentCart();

//First task to add 10 apples
Console.WriteLine("Adding 10 apples");
tasks.Add(Task.Run(() =>
{
    for (int i = 0; i < 10; i++)
    {
        Console.WriteLine("Adding Apple");
        cart.AddOrUpdateItem("Apple", 2);
        Task.Delay(10).Wait(); // wait for 10 milliseconds to simulate some work
    }

}));
//Second task to add 5 bananas
Console.WriteLine("Adding 5 bananas");
tasks.Add(Task.Run(() =>
{
    for (int i = 0; i < 5; i++)
    {
        Console.WriteLine("Adding Banana");
        cart.AddOrUpdateItem("Banana", 3);
        Task.Delay(10).Wait(); // wait for 10 milliseconds to simulate some work
    }
}));
//Third task to add 5 oranges
Console.WriteLine("Adding 5 oranges");
tasks.Add(Task.Run(() =>
{
    for (int i= 0; i < 5; i++)

    {
        Console.WriteLine("Adding Orange");
        cart.AddOrUpdateItem("Orange", 1);
        Task.Delay(10).Wait(); // wait for 10 milliseconds to simulate some work
    }

}));

Task.WaitAll(tasks.ToArray());
Console.WriteLine($"Item: {cart.GetItemQuantity("Apple")}");
Console.WriteLine($"Item: {cart.GetItemQuantity("Banana")}");
Console.WriteLine($"Item: {cart.GetItemQuantity("Orange")}");


