using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter an expression: ");
        string input = Console.ReadLine();

        List<string> tokens = Tokenizer.Tokenize(input);

        List<string> postfix = InfixConverter.ToPostfix(tokens);

        Dictionary<string, object> vars = VariableReader.ReadVars(tokens);

        object result = Evaluator.Evaluate(postfix, vars);

        Console.WriteLine("Result is: " + result);

        Console.WriteLine("Postfix expression: " +string.Join(" ", postfix.Select(x => x.Replace("&", "and").Replace("|", "or")).ToList()));

    }
}

static class Tokenizer
{
    public static List<string> Tokenize(string expr)
    {
        expr = expr.Replace("and", "&").Replace("or", "|").Replace("not", "!").ToString();
        List<string> t = new List<string>();
        string cur = "";

        for (int i = 0; i < expr.Length; i++)
        {
            char c = expr[i];

            if (char.IsWhiteSpace(c))
                continue;

            if (c == '-' && (i == 0 || expr[i-1] =='(' || "+-*/^<>=!&|".Contains(expr[i-1])))
            {
                cur += c;
                continue;
            }
            
            if (char.IsLetterOrDigit(c))
            {
                cur += c;
                continue;
            }

            if (cur != "")
            {
                t.Add(cur);
                cur = "";
            }

            if (i < expr.Length -1)
            {
                string two = c.ToString() + expr[i + 1];
                if (two == "<=" || two == ">=" || two=="==" || two =="!=")
                {
                    t.Add(two);
                    i++;
                    continue;
                }
            }

            t.Add(c.ToString());
        }

        if (cur !="")
            t.Add(cur);

        return t;
    }
}

class InfixConverter
{
    static Dictionary<string, int> prec = new Dictionary<string, int>()
    {
        {"not", 4}, {"^", 4},
        {"*", 3}, {"/", 3},
        {"+", 2}, {"-", 2},
        {"<", 1}, {">", 1},
        {"<=", 1}, {">=", 1},
        {"==", 1}, {"!=", 1},
        {"and", 0}, {"or", 0}
    };

    public static List<string> ToPostfix(List<string> t)
    {
        List<string> output = new List<string>();
        Stack<string> ops = new Stack<string>();
        
        foreach (var x in t)
        {
            string newx = x;
            if (IsNum(newx) || IsBool(newx) || IsVar(newx))
            {
                output.Add(newx);
            }
            
            else if (newx =="(")
            {
                ops.Push(newx);
            }

            else if (newx==")")
            {
                while (ops.Peek() != "(")
                    output.Add(ops.Pop());
                ops.Pop();
            }

            else
            {
                while (ops.Count > 0 && ops.Peek() != "(" && prec.ContainsKey(newx) && prec[newx] <= prec.GetValueOrDefault(ops.Peek(), -1))
                {
                    output.Add(ops.Pop());
                }


                ops.Push(newx);
            }
        }

        while (ops.Count > 0)
            output.Add(ops.Pop());

        return output;
    }

    static bool IsNum(string s) => int.TryParse(s, out _);
    static bool IsBool(string s) => s == "true" || s== "false";
    static bool IsVar(string s) => char.IsLetter(s[0]);
}

class VariableReader
{
    public static Dictionary<string, object> ReadVars(List<string> tokens)
    {
        Dictionary<string, object> vars = new Dictionary<string, object>();

        foreach (var x in tokens)
        {
            if (IsVar(x) && !vars.ContainsKey(x) &&x != "and" &&  x != "or" && x != "not" && x != "&" && x != "|" && x != "!")
            {
                Console.Write($"Enter value for {x}: ");
                string val = Console.ReadLine();

                if (int.TryParse(val, out int n))
                    vars[x] = n;
                else
                    vars[x] = val.ToLower() == "true";
            }
        }

        return vars;
    }

    static bool IsVar(string s) => char.IsLetter(s[0]);
}

class Evaluator
{
    public static Object Evaluate(List<string> post, Dictionary<string, object> vars)
    {
        Stack<object> st = new Stack<object>();

        foreach (var x in post)
        {
            if (int.TryParse(x, out int n))
            {
                st.Push(n);
                continue;
            }

            if (x =="true" || x=="false")
            {
                st.Push(x == "true");
                continue;
            }

            if (vars.ContainsKey(x))
            {
                st.Push(vars[x]);
                continue;
            }

            if (x == "not")
            {
                bool a = Convert.ToBoolean(st.Pop());
                st.Push(!a); 
                continue;
            }


            object B = st.Pop();
            object A = null;
            if (st.Count > 0)
            {
                A = st.Pop();
            }

            st.Push(Apply(x, A, B));
        }

        return st.Pop();
    }

    static object Apply(string op, object A, object B)
    {
        int a = A is int ? (int)A : 0;
        int b = B is int ? (int)B : 0;

        switch (op)
        {
            case "+": return a + b;
            case"-": return a - b;
            case "*": return a * b;
            case "/": return a / b;
            case "^": return (int)Math.Pow(a, b);

            case "<": return a < b;
            case ">": return a > b;
            case "<=": return a <= b;
            case ">=": return a >= b;
            case "==": return A.Equals(B);
            case "!=": return !A.Equals(B);
            case "&": return Convert.ToBoolean(A) && Convert.ToBoolean(B);
            case "|": return Convert.ToBoolean(A) || Convert.ToBoolean(B);
            case "and": return Convert.ToBoolean(A) && Convert.ToBoolean(B);
            case "or":return Convert.ToBoolean(A) || Convert.ToBoolean(B);
            case "!":
                Console.WriteLine("not opertor");
                return !(Convert.ToBoolean(B));
                break;
        }

        throw new Exception("Unknokn Operator " + op);
    }
}