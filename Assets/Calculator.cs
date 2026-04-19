using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Calculator : MonoBehaviour
{
    public Text resultText;

    private string expression = "0";

    public float num1 = 0f;
    public float num2 = 0f;
    public string operation;

    // ================= OPERATOR =================
    public void Addition()
    {
        if (IsLastCharOperator()) return;

        operation = "+";
        expression += "+";
        resultText.text = expression;
    }

    public void Subtraction()
    {
        if (IsLastCharOperator()) return;

        operation = "-";
        expression += "-";
        resultText.text = expression;
    }

    public void Division()
    {
        if (IsLastCharOperator()) return;

        operation = "/";
        expression += "/";
        resultText.text = expression;
    }

    public void Multiply()
    {
        if (IsLastCharOperator()) return;

        operation = "*";
        expression += "*";
        resultText.text = expression;
    }

    // ================= NUMBERS =================
    public void btn0() { AddNumber("0"); }
    public void btn1() { AddNumber("1"); }
    public void btn2() { AddNumber("2"); }
    public void btn3() { AddNumber("3"); }
    public void btn4() { AddNumber("4"); }
    public void btn5() { AddNumber("5"); }
    public void btn6() { AddNumber("6"); }
    public void btn7() { AddNumber("7"); }
    public void btn8() { AddNumber("8"); }
    public void btn9() { AddNumber("9"); }

    void AddNumber(string num)
    {
        if (expression == "0")
            expression = num;
        else
            expression += num;

        resultText.text = expression;
    }

    // ================= EQUAL =================
    public void Equal()
    {
        try
        {
            float result = EvaluateExpression(expression);
            expression = result.ToString();
            resultText.text = expression;
        }
        catch
        {
            resultText.text = "Error";
            expression = "0";
        }
    }

    // ================= CLEAR =================
    public void Clear()
    {
        expression = "0";
        resultText.text = expression;
    }

    public void Dot()
    {
        string lastNumber = GetLastNumber();

        if (lastNumber.Contains(".")) return;

        expression += ".";
        resultText.text = expression;
    }

    // ================= DMAS LOGIC =================
    float EvaluateExpression(string expr)
    {
        List<string> tokens = Seprator(expr);

        // Step 1: * and /
        for (int i = 0; i < tokens.Count; i++)
        {
            if (tokens[i] == "*" || tokens[i] == "/")
            {
                float left = float.Parse(tokens[i - 1]);
                float right = float.Parse(tokens[i + 1]);

                float result = tokens[i] == "*" ? left * right : left / right;

                tokens[i - 1] = result.ToString();
                tokens.RemoveAt(i);
                tokens.RemoveAt(i);
                i--;
            }
        }

        // Step 2: + and -
        float finalResult = float.Parse(tokens[0]);

        for (int i = 1; i < tokens.Count; i += 2)
        {
            string op = tokens[i];
            float next = float.Parse(tokens[i + 1]);

            if (op == "+")
                finalResult += next;
            else if (op == "-")
                finalResult -= next;
        }

        return finalResult;
    }

    List<string> Seprator(string expr)
    {
        List<string> tokens = new List<string>();
        string number = "";

        foreach (char c in expr)
        {
            if (char.IsDigit(c) || c == '.')
            {
                number += c;
            }
            else
            {
                if (number != "")
                {
                    tokens.Add(number);
                    number = "";
                }
                tokens.Add(c.ToString());
            }
        }

        if (number != "")
            tokens.Add(number);

        return tokens;
    }

    // ================= HELPERS =================
    bool IsLastCharOperator()
    {
        if (expression.Length == 0) return false;

        char last = expression[expression.Length - 1];
        return last == '+' || last == '-' || last == '*' || last == '/';
    }

    string GetLastNumber()
    {
        int index = expression.LastIndexOfAny(new char[] { '+', '-', '*', '/' });

        if (index == -1)
            return expression;

        return expression.Substring(index + 1);
    }
}