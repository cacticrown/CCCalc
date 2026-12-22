using System;
using NCalc;

namespace CCCalc;

public static class ExpressionEvaluator
{
    public static bool TryEvaluate(string expression, out double result)
    {
        result = double.NaN;

        if (string.IsNullOrWhiteSpace(expression))
        {
            return false;
        }

        try
        {
            Expression parsedExpression = new Expression(expression, ExpressionOptions.IgnoreCaseAtBuiltInFunctions);

            result = Convert.ToDouble(parsedExpression.Evaluate());

            return double.IsFinite(result);
        }
        catch (Exception)
        {
            result = double.NaN;
            return false;
        }
    }
}