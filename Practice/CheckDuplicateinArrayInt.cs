
//this program check the if the number repeat in the array integer, if repeated then true otherwise false
public class CheckDuplicateinArrayInt
{
    public bool TestDuplicate()
    {
        Console.WriteLine("Welcome to check duplicate");
        int[] num= [1,2,3,4,5,6,7];

        HashSet<int> h=new HashSet<int>();

        for (int i=0; i < num.Length; i++)
        {
            var seenBefore=num[i];
            if (h.Contains(seenBefore))
            {
                return true;
            }
            else
            {
                h.Add(num[i]);
            }

        }
        return false;
    }
    

}