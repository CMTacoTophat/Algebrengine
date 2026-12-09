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

public class P_DoubleAngle_S1 : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //sin(2x) = 2sin(x)cos(x)
            TrigonometricAngleElementNode T = new("prop_da_sin_1_theta", "θ");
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
            TrigonometricAngleElementNode T = new("prop_da_sin_1_theta", "θ");

            AlgebraElementNode SinFunc = new(new O_Sin(new(), T));
            AlgebraElementNode CosFunc = new(new O_Cos(new(), T));

            AlgebraElementNode FuncProd = new(new O_Multiplication(SinFunc, CosFunc));
            Number Doubler = new(2);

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
            //sin(2x) = 2tan(x)/(1 + tan^2(x))
            TrigonometricAngleElementNode T = new("prop_da_sin_2_theta", "θ");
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
            TrigonometricAngleElementNode T1 = new("prop_da_sin_2_theta", "θ");
            TrigonometricAngleElementNode T2 = new("prop_da_sin_2_theta", "θ");

            AlgebraElementNode TanFunc1 = new(new O_Tan(new(), T1));
            AlgebraElementNode TanFunc2 = new(new O_Tan(new(), T2));
            Number Square = new(2);
            AlgebraElementNode TanSquare = new(new O_Power(TanFunc2, Square));

            Number One = new(1);
            AlgebraElementNode Denom = new(new O_Addition(One, TanSquare));

            AlgebraElementNode Quot = new(new O_Division(TanFunc1, Denom));

            Number Doubler = new(2);
            AlgebraElementNode Prod = new(new O_Multiplication(Doubler, Quot));

            return Prod;
        }
    }
}

public class P_DoubleAngle_T1 : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //tan(2x) = 2tan(x)/(1 - tan^2(x))
            TrigonometricAngleElementNode T = new("prop_da_tan_1_theta", "θ");
            TrigonometricAngleElementNode Doubler = new(new TrigAngle(2));

            TrigonometricAngleElementNode TanArg = new(new O_AngleMultiplication(Doubler, T));
            AlgebraElementNode TanFunc = new(new O_Tan(new(), TanArg));
            return TanFunc;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T1 = new("prop_da_tan_1_theta", "θ");
            TrigonometricAngleElementNode T2 = new("prop_da_tan_1_theta", "θ");

            AlgebraElementNode TanFunc1 = new(new O_Tan(new(), T1));
            AlgebraElementNode TanFunc2 = new(new O_Tan(new(), T2));
            Number Square = new(2);
            AlgebraElementNode TanSquare = new(new O_Power(TanFunc2, Square));

            Number Doubler = new(2);
            AlgebraElementNode Numer = new(new O_Multiplication(Doubler, TanFunc1));

            Number One = new(1);
            AlgebraElementNode Denom = new(new O_Subtraction(One, TanSquare));

            return new(new O_Division(Numer, Denom));
        }
    }
}

public class P_DoubleAngle_C1 : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //cos(2x) = cos^2(x) - sin^2(x)
            TrigonometricAngleElementNode T = new("prop_da_cos_1_theta", "θ");
            TrigonometricAngleElementNode Doubler = new(new TrigAngle(2));

            TrigonometricAngleElementNode CosArg = new(new O_AngleMultiplication(Doubler, T));
            return new(new O_Cos(new(), CosArg));
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T1 = new("prop_da_cos_1_theta", "θ");
            TrigonometricAngleElementNode T2 = new("prop_da_cos_1_theta", "θ");

            AlgebraElementNode CosFunc = new(new O_Cos(new(), T1));
            AlgebraElementNode SinFunc = new(new O_Sin(new(), T2));
            Number Square1 = new(2);
            Number Square2 = new(2);
            AlgebraElementNode CosSquare = new(new O_Power(CosFunc, Square1));
            AlgebraElementNode SinSquare = new(new O_Power(SinFunc, Square2));

            return new(new O_Subtraction(CosSquare, SinSquare));
        }
    }
}

public class P_DoubleAngle_C2 : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //cos(2x) = 2cos^2(x) - 1
            TrigonometricAngleElementNode T = new("prop_da_cos_2_theta", "θ");
            TrigonometricAngleElementNode Doubler = new(new TrigAngle(2));

            TrigonometricAngleElementNode CosArg = new(new O_AngleMultiplication(Doubler, T));
            return new(new O_Cos(new(), CosArg));
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T = new("prop_da_cos_2_theta", "θ");

            AlgebraElementNode CosFunc = new(new O_Cos(new(), T));
            Number Square = new(2);
            AlgebraElementNode CosSquare = new(new O_Power(CosFunc, Square));
            Number Doubler = new(2);
            AlgebraElementNode DoubledCosSquare = new(new O_Multiplication(Doubler, CosSquare));
            Number One = new(1);

            return new(new O_Subtraction(DoubledCosSquare, One));
        }
    }
}

public class P_DoubleAngle_C3 : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //(1 - tan^2(x))/(1 + tan^2(x))
            TrigonometricAngleElementNode T = new("prop_da_cos_3_theta", "θ");
            TrigonometricAngleElementNode Doubler = new(new TrigAngle(2));

            TrigonometricAngleElementNode CosArg = new(new O_AngleMultiplication(Doubler, T));
            return new(new O_Cos(new(), CosArg));
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T1 = new("prop_da_cos_3_theta", "θ");
            TrigonometricAngleElementNode T2 = new("prop_da_cos_3_theta", "θ");

            AlgebraElementNode TanFunc1 = new(new O_Tan(new(), T1));
            AlgebraElementNode TanFunc2 = new(new O_Tan(new(), T2));
            Number Square1 = new(2);
            Number Square2 = new(2);
            AlgebraElementNode TanSquare1 = new(new O_Power(TanFunc1, Square1));
            AlgebraElementNode TanSquare2 = new(new O_Power(TanFunc2, Square2));

            Number One1 = new(1);
            AlgebraElementNode Numer = new(new O_Subtraction(One1, TanSquare1));
            Number One2 = new(1);
            AlgebraElementNode Denom = new(new O_Addition(One2, TanSquare2));

            return new(new O_Division(Numer, Denom));
        }
    }
}


