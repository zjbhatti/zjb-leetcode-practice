//When we count the number of similar char, it is called freequence map
//So let write a program that will count the similar char in a string

public class Anagram
{
    public void TestDuplicateCount()    
    {
        string s="banana";
        //need to count the number of char
        Dictionary<char,int> d= new Dictionary<char, int>();

        for (int i=0; i < s.Length; i++)
        {
            var currentChar=s[i];
            if(d.ContainsKey(currentChar))
            {
                d[currentChar]++;
            }
            else
            {
                d[currentChar]=1;
            }
        }

        foreach(var item in d)
        {
            Console.WriteLine("{0} - {1}", (item.Key), (item.Value));            
        }
                
    }
    public bool TestAnagram()
    {
        //in Anagram we checked if both the string have same number of char , but different order
        string s= "listen";
        string t= "silent";
         
        Dictionary<char,int> d= new Dictionary<char, int>();

        if (s.Length != t.Length)
            return false;        
        
        for (int i=0; i < s.Length; i++)
        {
            char currentChar=s[i];

            if(d.ContainsKey(currentChar))
                d[currentChar]++;
            else
                d[currentChar] =1;                             
        }

        for (int i=0; i < t.Length; i++)
        {
            char currentChar=t[i];

            if(!d.ContainsKey(currentChar))
                return false;
            else
                d[currentChar]--;
            
            if(d[currentChar] < 0) // if the count goes below zero, it means t has more of that char than s
                return false;

        }
        return true;

    }
}