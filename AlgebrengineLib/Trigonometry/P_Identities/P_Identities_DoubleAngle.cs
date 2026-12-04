using AlgebrengineLib.ElementaryAlgebra;

namespace AlgebrengineLib.Trigonometry.P_Identities;

/*
    Double Angle Formulae
    1.      sin(2x) = 2sin(x)cos(x)
    2.      sin(2x) = 2tan(x)/(1 + tan^2(x))
    3.      tan(2x) = 2tan(x)/(1 - tan^2(x))
    4.      cos(2x) = cos^2(x) - sin^2(x)
    5.      cos(2x) = 2cos^2(x) - 1
    6.      cos(2x) = (1 - tan^2(x))/(1 + tan^2(x))
*/

//TODO: Implement Trig Identities

public class P_DoubleAngle_S1 : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //sin(2x) = 2sin(x)cos(x)
            TrigonometricAngleElementNode T = new("prop_da_sin_1_theta", "theta");
            TrigonometricAngleElementNode Doubler = new(new TrigAngle(2));

            TrigonometricAngleElementNode SinArg = new(new O_AngleMultiplication(Doubler, T));
            AlgebraElementNode SinFunc = new(new O_Sin(new(), SinArg));
            return SinFunc;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T = new("prop_da_sin_1_theta", "theta");

            AlgebraElementNode SinFunc = new(new O_Sin(new(), T));
            AlgebraElementNode CosFunc = new(new O_Cos(new(), T));

            AlgebraElementNode FuncProd = new(new O_Multiplication(SinFunc, CosFunc));
            AlgebraElementNode Doubler = new(new Number(2));

            AlgebraElementNode Prod = new(new O_Multiplication(Doubler, FuncProd));
            return Prod;
        }
    }
}



public class P_DoubleAngle_S2 : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //2tan(x)/(1 + tan^2(x))
            TrigonometricAngleElementNode T = new("prop_da_sin_2_theta", "theta");
            TrigonometricAngleElementNode Doubler = new(new TrigAngle(2));

            TrigonometricAngleElementNode SinArg = new(new O_AngleMultiplication(Doubler, T));
            AlgebraElementNode SinFunc = new(new O_Sin(new(), SinArg));
            return SinFunc;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            //Reminder: cannot re-use nodes!
            TrigonometricAngleElementNode T1 = new("prop_da_sin_2_theta", "theta");
            TrigonometricAngleElementNode T2 = new("prop_da_sin_2_theta", "theta");

            AlgebraElementNode TanFunc1 = new(new O_Tan(new(), T1));
            AlgebraElementNode TanFunc2 = new(new O_Tan(new(), T2));
            AlgebraElementNode Square = new(new Number(2));
            AlgebraElementNode TanSquare = new(new O_Power(TanFunc2, Square));

            AlgebraElementNode One = new(new Number(1));
            AlgebraElementNode Denom = new(new O_Addition(One, TanSquare));

            AlgebraElementNode Quot = new(new O_Division(TanFunc1, Denom));

            AlgebraElementNode Doubler = new(new Number(2));
            AlgebraElementNode Prod = new(new O_Multiplication(Doubler, Quot));

            return Prod;
        }
    }
}

