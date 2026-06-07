public class StackTest
{
    public bool BracketTest(string s)
    {
        Stack<char> stack= new Stack<char>();
        for (int i=0; i < s.Length; i++)
        {
            var currentChar= s[i];
            if (currentChar == '(' || currentChar== '{' || currentChar == '[')
                stack.Push(currentChar);
            else
            {
                if (stack.Count == 0)
                    return false;
                var lastOpened=stack.Pop();

                if (currentChar == ')' && lastOpened != '(')
                    return false;
                if (currentChar == '}' && lastOpened != '{')
                    return false;
                if (currentChar == ']' && lastOpened != '[')
                    return false;
            };            

        }
        return stack.Count==0;
    }
}