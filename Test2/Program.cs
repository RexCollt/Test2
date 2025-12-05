// See https://aka.ms/new-console-template for more information
bool isCloseBracket(char c)
{
    if (c == ']' || c == ')' || c == '}')
        return true;
    return false;
}

bool isOpenBracket(char c)
{
    if (c == '[' || c == '(' || c == '{')
        return true;
    return false;
}

bool isBracketClosed(List<char> brackets, int pointer)
{
    char c = brackets[pointer];
    if (isOpenBracket(c))
    {
        if (pointer < brackets.Count - 1)
        {
            if (getCorrespondingBracket(c) == brackets[pointer + 1])
            {
                brackets.RemoveAt(pointer);
                brackets.RemoveAt(pointer);
                return true;
            }
            else
            {
                return isBracketClosed(brackets, pointer + 1);
            }
        }
    }
    return false;
}

char getCorrespondingBracket(char c)
{
    if (isCloseBracket(c))
    {
        if (c == ']')
            return '[';
        else if (c == ')')
            return '(';
        else
            return '{';
    }
    else
    {
        if (c == '[')
            return ']';
        else if (c == '(')
            return ')';
        else
            return '}';
    }
}


string inputString = Console.ReadLine();
List<char> brackets = new();
bool isCorrect = true;
foreach (char c in inputString)
{
    if (isCloseBracket(c) || isOpenBracket(c))
        brackets.Add(c);
}
while (brackets.Count > 0 && isCorrect)
{
    isCorrect = isBracketClosed(brackets, 0);
}
Console.WriteLine(isCorrect);