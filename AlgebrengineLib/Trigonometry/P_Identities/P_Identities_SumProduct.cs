using AlgebrengineLib.ElementaryAlgebra;

namespace AlgebrengineLib.Trigonometry.P_Identities;

/*
    Sum to Product Formulae
    1.      sin(x) + sin(y) = 2sin((x + y)/2)cos((x - y)/2)
    2.      sin(x) - sin(y) = 2sin((x - y)/2)cos((x + y)/2)
    3.      cos(x) + cos(y) = 2cos((x + y)/2)cos((x - y)/2)
    4.      cos(x) - cos(y) = -2sin((x + y)/2)cos((x - y)/2)
*/

//TODO: Finish Trig Identities

public class P_SumProduct_SinSum : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //sin(x) + sin(y) = 2sin((x + y)/2)cos((x - y)/2)
            TrigonometricAngleElementNode T1 = new("prop_sumprod_1_theta_1", "theta");
            TrigonometricAngleElementNode T2 = new("prop_sumprod_1_theta_2", "theta");

            AlgebraElementNode SinFunc1 = new(new O_Sin(new(), T1));
            AlgebraElementNode SinFunc2 = new(new O_Sin(new(), T2));

            AlgebraElementNode SinSum = new(new O_Addition(SinFunc1, SinFunc2));
            return SinSum;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T1 = new("prop_sumprod_1_theta_1", "theta");
            TrigonometricAngleElementNode T2 = new("prop_sumprod_1_theta_2", "theta");

            TrigonometricAngleElementNode TSum = new(new O_AngleAddition(T1, T2));
            TrigonometricAngleElementNode TDiff = new(new O_AngleSubtraction(T1, T2));

            TrigonometricAngleElementNode Half1 = new(new TrigAngle(1/2));
            TrigonometricAngleElementNode Half2 = new(new TrigAngle(1/2));

            TrigonometricAngleElementNode SinArg = new(new O_AngleMultiplication(Half1, TSum));
            TrigonometricAngleElementNode CosArg = new(new O_AngleMultiplication(Half2, TDiff));

            AlgebraElementNode SinFunc = new(new O_Sin(new(), SinArg));
            AlgebraElementNode CosFunc = new(new O_Cos(new(), CosArg));

            AlgebraElementNode Doubler = new(new Number(2));
            AlgebraElementNode FuncProd = new(new O_Multiplication(SinFunc, CosFunc));

            AlgebraElementNode Prod = new(new O_Multiplication(Doubler, FuncProd));
            return Prod;
        }
    }
}



public class P_SumProduct_SumDif : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //sin(x) - sin(y) = 2sin((x - y)/2)cos((x + y)/2)
            TrigonometricAngleElementNode T1 = new("prop_sumprod_2_theta_1", "theta");
            TrigonometricAngleElementNode T2 = new("prop_sumprod_2_theta_2", "theta");

            AlgebraElementNode SinFunc1 = new(new O_Sin(new(), T1));
            AlgebraElementNode SinFunc2 = new(new O_Sin(new(), T2));

            AlgebraElementNode SinDiff = new(new O_Subtraction(SinFunc1, SinFunc2));
            return SinDiff;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T1 = new("prop_sumprod_2_theta_1", "theta");
            TrigonometricAngleElementNode T2 = new("prop_sumprod_2_theta_2", "theta");

            TrigonometricAngleElementNode TSum = new(new O_AngleAddition(T1, T2));
            TrigonometricAngleElementNode TDiff = new(new O_AngleSubtraction(T1, T2));

            TrigonometricAngleElementNode Half1 = new(new TrigAngle(1/2));
            TrigonometricAngleElementNode Half2 = new(new TrigAngle(1/2));

            TrigonometricAngleElementNode SinArg = new(new O_AngleMultiplication(Half1, TDiff));
            TrigonometricAngleElementNode CosArg = new(new O_AngleMultiplication(Half2, TSum));

            AlgebraElementNode SinFunc = new(new O_Sin(new(), SinArg));
            AlgebraElementNode CosFunc = new(new O_Cos(new(), CosArg));

            AlgebraElementNode Doubler = new(new Number(2));
            AlgebraElementNode FuncProd = new(new O_Multiplication(SinFunc, CosFunc));

            AlgebraElementNode Prod = new(new O_Multiplication(Doubler, FuncProd));
            return Prod;
        }
    }
}

//========================================================================================================
//========================================================================================================
//========================================================================================================


public class P_SumProduct_CosSum : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //cos(x) + cos(y) = 2cos((x + y)/2)cos((x - y)/2)
            TrigonometricAngleElementNode T1 = new("prop_sumprod_3_theta_1", "theta");
            TrigonometricAngleElementNode T2 = new("prop_sumprod_3_theta_2", "theta");

            AlgebraElementNode CosFunc1 = new(new O_Cos(new(), T1));
            AlgebraElementNode CosFunc2 = new(new O_Cos(new(), T2));

            AlgebraElementNode CosSum = new(new O_Addition(CosFunc1, CosFunc2));
            return CosSum;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T1 = new("prop_sumprod_3_theta_1", "theta");
            TrigonometricAngleElementNode T2 = new("prop_sumprod_3_theta_2", "theta");

            TrigonometricAngleElementNode TSum = new(new O_AngleAddition(T1, T2));
            TrigonometricAngleElementNode TDiff = new(new O_AngleSubtraction(T1, T2));

            TrigonometricAngleElementNode Half1 = new(new TrigAngle(1/2));
            TrigonometricAngleElementNode Half2 = new(new TrigAngle(1/2));

            TrigonometricAngleElementNode CosArg1 = new(new O_AngleMultiplication(Half1, TSum));
            TrigonometricAngleElementNode CosArg2 = new(new O_AngleMultiplication(Half2, TDiff));

            AlgebraElementNode CosFunc1 = new(new O_Sin(new(), CosArg1));
            AlgebraElementNode CosFunc2 = new(new O_Cos(new(), CosArg2));

            AlgebraElementNode Doubler = new(new Number(2));
            AlgebraElementNode FuncProd = new(new O_Multiplication(CosFunc1, CosFunc2));

            AlgebraElementNode Prod = new(new O_Multiplication(Doubler, FuncProd));
            return Prod;
        }
    }
}



public class P_SumProduct_CosDif : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //cos(x) - cos(y) = -2sin((x + y)/2)cos((x - y)/2)
            TrigonometricAngleElementNode T1 = new("prop_sumprod_4_theta_1", "theta");
            TrigonometricAngleElementNode T2 = new("prop_sumprod_4_theta_2", "theta");

            AlgebraElementNode SinFunc1 = new(new O_Sin(new(), T1));
            AlgebraElementNode SinFunc2 = new(new O_Sin(new(), T2));

            AlgebraElementNode SinSum = new(new O_Subtraction(SinFunc1, SinFunc2));
            return SinSum;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T1 = new("prop_sumprod_4_theta_1", "theta");
            TrigonometricAngleElementNode T2 = new("prop_sumprod_4_theta_2", "theta");

            TrigonometricAngleElementNode TSum = new(new O_AngleAddition(T1, T2));
            TrigonometricAngleElementNode TDiff = new(new O_AngleSubtraction(T1, T2));

            TrigonometricAngleElementNode Half1 = new(new TrigAngle(1/2));
            TrigonometricAngleElementNode Half2 = new(new TrigAngle(1/2));

            TrigonometricAngleElementNode SinArg = new(new O_AngleMultiplication(Half1, TSum));
            TrigonometricAngleElementNode CosArg = new(new O_AngleMultiplication(Half2, TDiff));

            AlgebraElementNode SinFunc = new(new O_Sin(new(), SinArg));
            AlgebraElementNode CosFunc = new(new O_Cos(new(), CosArg));

            AlgebraElementNode Doubler = new(new Number(2));
            AlgebraElementNode FuncProd = new(new O_Multiplication(SinFunc, CosFunc));

            AlgebraElementNode Prod = new(new O_Multiplication(Doubler, FuncProd));
            return Prod;
        }
    }
}