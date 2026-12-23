using Microsoft.VisualBasic;

public class TestTwoSumNumber
{
    public   void Testme()
    {
        int[] num= [2,5,3,6,8,4];
        int target= 9;
        Dictionary<int, int> d=new Dictionary<int, int>();
        Console.WriteLine("We are finding the two number of sum of target");

        for (int i=0; i<num.Length; i++)
        {
            var need= target-num[i];
            if(d.ContainsKey(need))
            {
                Console.WriteLine("sum: {0},{1}", d[need],i);
                return;
            }
            else
            {
                d[num[i]]=i;
                Console.WriteLine($"{num[i]},{i}");
            }
            
        }
         
    }
}