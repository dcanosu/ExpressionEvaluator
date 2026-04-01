namespace ExpressionEvaluator.Core;

public class Evaluator
{
    public static double Evaluate(string infix)
    {
        var postfix = InfixToPostfix(infix);
        return EvaluatePostfix(postfix);
    }

    private static string InfixToPostfix(string infix)
    {
        var postfix = string.Empty;
        var stack = new Stack<char>();
        foreach (var item in infix)
        {
            if (IsOperator(item))
            {
                if (stack.Count == 0)
                {
                    stack.Push(item);
                }
                else
                {   
                    if (item == ')')
                    {
                        do
                        {
                            postfix += stack.Pop();
                        } while (stack.Peek() != '(');
                        stack.Pop(); // Remove the '(' from the stack
                    }
                    else
                    {
                        if (PriorityInfix(item) > PriorityStack(stack.Peek()))
                        {
                            stack.Push(item);
                        }
                        else
                        {
                            postfix += stack.Pop();
                            stack.Push(item);
                        }
                    }
                }
            }
            else
            {
                postfix += item;
            }
        }
        while (stack.Count > 0)
        {
            postfix += stack.Pop();
        }
        return postfix;
    }



    private static int PriorityStack(char item) => item switch
    {
            '^' => 3,
            '*' => 2,
            '/' => 2,
            '+' => 1,
            '-' => 1,
            '(' => 0,
            _ => throw new Exception("Invalid operator"),
    };

    // private static int PriorityInfix(char item)
    // {
    //     switch (item)
    //     {
    //         case '^': return 4;
    //         case '*': return 2;
    //         case '/': return 2;
    //         case '+': return 1;
    //         case '-': return 1;
    //         case '(': return 5;
    //         default: throw new Exception("Invalid operator");
    //     }
    //      return item switch
    // }

        private static int PriorityInfix(char item) => item switch
    {
            '^' => 4,
            '*' => 2,
            '/' => 2,
            '+' => 1,
            '-' => 1,
            '(' => 5,
            _ => throw new Exception("Invalid operator"),
    };
    

    // private static bool IsOperator(char item)
    // {
    //     if (item == '+' || item == '-' || item == '*' || item == '/' || item == '^' || item == '(' || item == ')')
    //     {
    //         return true;
    //     }
    //     return false;
    // }
    private static bool IsOperator(char itme) => "+-*/^()".Contains(itme);

    private static double EvaluatePostfix(string postfix)
    {
        var stack = new Stack<double>();
        foreach (char item in postfix)
        {
            if (IsOperator(item))
            {
                var Op2 = stack.Pop();
                var Op1 = stack.Pop();
                stack.Push(item switch
                {
                    '+' => Op1 + Op2,
                    '-' => Op1 - Op2,
                    '*' => Op1 * Op2,
                    '/' => Op1 / Op2,
                    '^' => Math.Pow(Op1, Op2),
                    _ => throw new Exception("Invalid operator"),
                });
            }
            else
            {
                stack.Push(double.Parse(item.ToString()));
            }
        }
        return stack.Pop();
    }
}
