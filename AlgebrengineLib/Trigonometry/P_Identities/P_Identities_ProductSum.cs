using AlgebrengineLib.ElementaryAlgebra;

namespace AlgebrengineLib.Trigonometry.P_Identities;

/*
    Product to Sum Formulae
    1.      cos(x)cos(y) = 1/2(cos(x - y) + cos(x + y))
    2.      sin(x)cos(y) = 1/2(sin(x + y) + sin(x - y))
    3.      sin(x)sin(y) = 1/2(cos(x - y) - cos(x + y))
    4.      cos(x)sin(y) = 1/2(sin(x + y) - sin(x - y))
*/

public class P_ProdSum_CC : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            // cos(x)cos(y) = 1/2(cos(x - y) + cos(x + y))
            TrigonometricAngleElementNode T1 = new("prop_prodsum_1_theta_1", "θ");
            TrigonometricAngleElementNode T2 = new("prop_prodsum_1_theta_2", "phi");

            AlgebraElementNode CosFunc1 = new(new O_Cos(new(), T1));
            AlgebraElementNode CosFunc2 = new(new O_Cos(new(), T2));

            AlgebraElementNode CosProd = new(new O_Multiplication(CosFunc1, CosFunc2));
            return CosProd;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            //reminder: each tree node must be a unique object!
            TrigonometricAngleElementNode T1_1 = new("prop_prodsum_1_theta_1", "θ"); //first x
            TrigonometricAngleElementNode T1_2 = new("prop_prodsum_1_theta_1", "θ"); //second x
            TrigonometricAngleElementNode T2_1 = new("prop_prodsum_1_theta_2", "phi"); //first y
            TrigonometricAngleElementNode T2_2 = new("prop_prodsum_1_theta_2", "phi"); //second y

            TrigonometricAngleElementNode CosArg1 = new(new O_AngleSubtraction(T1_1, T2_1));
            TrigonometricAngleElementNode CosArg2 = new(new O_AngleAddition(T1_2, T2_2));

            AlgebraElementNode CosFunc1 = new(new O_Cos(new(), CosArg1));
            AlgebraElementNode CosFunc2 = new(new O_Cos(new(), CosArg2));

            AlgebraElementNode CosSum = new(new O_Addition(CosFunc1, CosFunc2));

            AlgebraElementNode Halver = Number.Rational(1, 2);
            AlgebraElementNode Prod = new(new O_Multiplication(Halver, CosSum));

            return Prod;
        }
    }
}

public class P_ProdSum_SC : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            // sin(x)cos(y) = 1/2(sin(x + y) + sin(x - y))
            TrigonometricAngleElementNode T1 = new("prop_prodsum_2_theta_1", "θ");
            TrigonometricAngleElementNode T2 = new("prop_prodsum_2_theta_2", "phi");

            AlgebraElementNode CosFunc = new(new O_Cos(new(), T1));
            AlgebraElementNode SinFunc = new(new O_Cos(new(), T2));

            AlgebraElementNode FuncProd = new(new O_Multiplication(CosFunc, SinFunc));
            return FuncProd;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T1_1 = new("prop_prodsum_2_theta_1", "θ"); //first x
            TrigonometricAngleElementNode T1_2 = new("prop_prodsum_2_theta_1", "θ"); //second x
            TrigonometricAngleElementNode T2_1 = new("prop_prodsum_2_theta_2", "phi"); //first y
            TrigonometricAngleElementNode T2_2 = new("prop_prodsum_2_theta_2", "phi"); //second y

            TrigonometricAngleElementNode SinArg1 = new(new O_AngleAddition(T1_1, T2_1));
            TrigonometricAngleElementNode SinArg2 = new(new O_AngleSubtraction(T1_2, T2_2));

            AlgebraElementNode SinFunc1 = new(new O_Sin(new(), SinArg1));
            AlgebraElementNode SinFunc2 = new(new O_Sin(new(), SinArg2));

            AlgebraElementNode SinSum = new(new O_Addition(SinFunc1, SinFunc2));

            AlgebraElementNode Halver = Number.Rational(1, 2);
            AlgebraElementNode Prod = new(new O_Multiplication(Halver, SinSum));

            return Prod;
        }
    }
}




public class P_ProdSum_SS : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            // sin(x)sin(y) = 1/2(cos(x - y) - cos(x + y))
            TrigonometricAngleElementNode T1 = new("prop_prodsum_3_theta_1", "θ");
            TrigonometricAngleElementNode T2 = new("prop_prodsum_3_theta_2", "phi");

            AlgebraElementNode SinFunc1 = new(new O_Sin(new(), T1));
            AlgebraElementNode SinFunc2 = new(new O_Sin(new(), T2));

            AlgebraElementNode SinProd = new(new O_Multiplication(SinFunc1, SinFunc2));
            return SinProd;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            //reminder: each tree node must be a unique object!
            TrigonometricAngleElementNode T1_1 = new("prop_prodsum_3_theta_1", "θ"); //first x
            TrigonometricAngleElementNode T1_2 = new("prop_prodsum_3_theta_1", "θ"); //second x
            TrigonometricAngleElementNode T2_1 = new("prop_prodsum_3_theta_2", "phi"); //first y
            TrigonometricAngleElementNode T2_2 = new("prop_prodsum_3_theta_2", "phi"); //second y

            TrigonometricAngleElementNode CosArg1 = new(new O_AngleSubtraction(T1_1, T2_1));
            TrigonometricAngleElementNode CosArg2 = new(new O_AngleAddition(T1_2, T2_2));

            AlgebraElementNode CosFunc1 = new(new O_Cos(new(), CosArg1));
            AlgebraElementNode CosFunc2 = new(new O_Cos(new(), CosArg2));

            AlgebraElementNode CosDiff = new(new O_Subtraction(CosFunc1, CosFunc2));

            AlgebraElementNode Halver = Number.Rational(1, 2);
            AlgebraElementNode Prod = new(new O_Multiplication(Halver, CosDiff));

            return Prod;
        }
    }
}

public class P_ProdSum_CS : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            // cos(x)sin(y) = 1/2(sin(x + y) - sin(x - y))
            TrigonometricAngleElementNode T1 = new("prop_prodsum_4_theta_1", "θ");
            TrigonometricAngleElementNode T2 = new("prop_prodsum_4_theta_2", "phi");

            AlgebraElementNode CosFunc1 = new(new O_Cos(new(), T1));
            AlgebraElementNode CosFunc2 = new(new O_Cos(new(), T2));

            AlgebraElementNode CosProd = new(new O_Multiplication(CosFunc1, CosFunc2));
            return CosProd;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T1_1 = new("prop_prodsum_4_theta_1", "θ"); //first x
            TrigonometricAngleElementNode T1_2 = new("prop_prodsum_4_theta_1", "θ"); //second x
            TrigonometricAngleElementNode T2_1 = new("prop_prodsum_4_theta_2", "phi"); //first y
            TrigonometricAngleElementNode T2_2 = new("prop_prodsum_4_theta_2", "phi"); //second y

            TrigonometricAngleElementNode SinArg1 = new(new O_AngleAddition(T1_1, T2_1));
            TrigonometricAngleElementNode SinArg2 = new(new O_AngleSubtraction(T1_2, T2_2));

            AlgebraElementNode SinFunc1 = new(new O_Sin(new(), SinArg1));
            AlgebraElementNode SinFunc2 = new(new O_Sin(new(), SinArg2));

            AlgebraElementNode SinDiff = new(new O_Subtraction(SinFunc1, SinFunc2));

            AlgebraElementNode Halver = Number.Rational(1, 2);
            AlgebraElementNode Prod = new(new O_Multiplication(Halver, SinDiff));

            return Prod;
        }
    }
}