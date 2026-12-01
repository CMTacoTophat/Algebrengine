using AlgebrengineLib.ElementaryAlgebra;

namespace AlgebrengineLib.Trigonometry.P_Identities;

/*
	Half Angle Formulae
    1.      sin(x/2) = +-sqrt((1 - cos(x)) / 2) <
    2.      cos(x/2) = +-sqrt((1 + cos(x)) / 2) <
    3.      tan(x/2) = +-sqrt((1 - cos(x)) / (1 + cos(x))) <
    4.      tan(x/2) = sin(x)/(1 + cos(x)) <
    5.      tan(x/2) = (1 - cos(x))/sin(x) <

*/

public class P_HalfAngle_Sin : PropertyBase<AlgebraElementNode>
{
	protected override AlgebraElementNode InputBaseTopo
	{
		get {
            //sin(x/2) = +-sqrt((1 - cos(x)) / 2)
			TrigonometricAngleElementNode T = new("prop_ha_sin_theta", "theta");
			TrigonometricAngleElementNode Half = new(new TrigAngle(1/2));
			TrigonometricAngleElementNode Arg = new(new O_AngleMultiplication(Half, T));

			AlgebraElementNode SinFunc = new(new O_Sin(new(), Arg));
			return SinFunc;
		}
	}
	
	protected override AlgebraElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_ha_sin_theta", "theta");
			AlgebraElementNode CosFunc = new(new O_Cos(new(), T));

			AlgebraElementNode UnityNode = new(new Number(1));
			AlgebraElementNode Numer = new(new O_Subtraction(UnityNode, CosFunc));

			AlgebraElementNode Denom = new(new Number(2));
			AlgebraElementNode Radicand = new(new O_Division(Numer, Denom));

			AlgebraElementNode Square = new(new Number(2));
			AlgebraElementNode Sqrt = new(new O_Root(Square, Radicand));

			AlgebraElementNode End = new(new O_PlusMinus(new(), Sqrt));
			return End;
		}
	}
}

public class P_HalfAngle_Cos : PropertyBase<AlgebraElementNode>
{
	protected override AlgebraElementNode InputBaseTopo
	{
		get {
            //sin(x/2) = +-sqrt((1 - cos(x)) / 2)
			TrigonometricAngleElementNode T = new("prop_ha_cos_theta", "theta");
			TrigonometricAngleElementNode Half = new(new TrigAngle(1/2));
			TrigonometricAngleElementNode Arg = new(new O_AngleMultiplication(Half, T));

			AlgebraElementNode CosFunc = new(new O_Cos(new(), Arg));
			return CosFunc;
		}
	}
	
	protected override AlgebraElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_ha_cos_theta", "theta");
			AlgebraElementNode CosFunc = new(new O_Cos(new(), T));

			AlgebraElementNode UnityNode = new(new Number(1));
			AlgebraElementNode Numer = new(new O_Addition(UnityNode, CosFunc));

			AlgebraElementNode Denom = new(new Number(2));
			AlgebraElementNode Radicand = new(new O_Division(Numer, Denom));

			AlgebraElementNode Square = new(new Number(2));
			AlgebraElementNode Sqrt = new(new O_Root(Square, Radicand));

			AlgebraElementNode End = new(new O_PlusMinus(new(), Sqrt));
			return End;
		}
	}
}

public class P_HalfAngle_Tan_1 : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
	{
		get {
            //tan(x/2) = +-sqrt((1 - cos(x)) / (1 + cos(x)))
			TrigonometricAngleElementNode T = new("prop_ha_tan_1_theta", "theta");
			TrigonometricAngleElementNode Half = new(new TrigAngle(1/2));
			TrigonometricAngleElementNode Arg = new(new O_AngleMultiplication(Half, T));

			AlgebraElementNode TanFunc = new(new O_Tan(new(), Arg));
			return TanFunc;
		}
	}

    protected override AlgebraElementNode OutputBaseTopo
	{
		get
		{
			//NOTE: separate objects must be used so they can keep track of separate parents/children and such.
			TrigonometricAngleElementNode T1 = new("prop_ha_tan_1_theta", "theta");
			TrigonometricAngleElementNode T2 = new("prop_ha_tan_1_theta", "theta");

			AlgebraElementNode CosFunc1 = new(new O_Cos(new(), T1));

			AlgebraElementNode UnityNode1 = new(new Number(1));
			AlgebraElementNode Numer = new(new O_Subtraction(UnityNode1, CosFunc1));

			AlgebraElementNode CosFunc2 = new(new O_Cos(new(), T2));

			AlgebraElementNode UnityNode2 = new(new Number(1));
			AlgebraElementNode Denom = new(new O_Addition(UnityNode2, CosFunc2));

			AlgebraElementNode Radicand = new(new O_Division(Numer, Denom));
			AlgebraElementNode Square = new(new Number(2));
			AlgebraElementNode Sqrt = new(new O_Root(Square, Radicand));

			AlgebraElementNode End = new(new O_PlusMinus(new(), Sqrt));
			return End;
		}
	}
}

public class P_HalfAngle_Tan_2 : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
	{
		get {
            //tan(x/2) = sin(x)/(1 + cos(x))
			TrigonometricAngleElementNode T = new("prop_ha_tan_2_theta", "theta");
			TrigonometricAngleElementNode Half = new(new TrigAngle(1/2));
			TrigonometricAngleElementNode Arg = new(new O_AngleMultiplication(Half, T));

			AlgebraElementNode TanFunc = new(new O_Tan(new(), Arg));
			return TanFunc;
		}
	}

    protected override AlgebraElementNode OutputBaseTopo
	{
		get
		{
			TrigonometricAngleElementNode T1 = new("prop_ha_tan_2_theta", "theta");
			TrigonometricAngleElementNode T2 = new("prop_ha_tan_2_theta", "theta");

			AlgebraElementNode Numer = new(new O_Sin(new(), T1));

			AlgebraElementNode UnityNode = new(new Number(1));
			AlgebraElementNode Denom = new(new O_Addition(UnityNode, new(new O_Cos(new(), T2))));

			AlgebraElementNode Quotient = new(new O_Division(Numer, Denom));
			return Quotient;
		}
	}
}

public class P_HalfAngle_Tan_3 : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
	{
		get {
            //tan(x/2) = (1 - cos(x))/sin(x)
			TrigonometricAngleElementNode T = new("prop_ha_tan_3_theta", "theta");
			TrigonometricAngleElementNode Half = new(new TrigAngle(1/2));
			TrigonometricAngleElementNode Arg = new(new O_AngleMultiplication(Half, T));

			AlgebraElementNode TanFunc = new(new O_Tan(new(), Arg));
			return TanFunc;
		}
	}

    protected override AlgebraElementNode OutputBaseTopo
	{
		get
		{
			TrigonometricAngleElementNode T1 = new("prop_ha_tan_3_theta", "theta");
			TrigonometricAngleElementNode T2 = new("prop_ha_tan_3_theta", "theta");

			AlgebraElementNode UnityNode = new(new Number(1));
			AlgebraElementNode Numer = new(new O_Subtraction(UnityNode, new(new O_Cos(new(), T1))));

			AlgebraElementNode Denom = new(new O_Sin(new(), T2));

			AlgebraElementNode Quotient = new(new O_Division(Numer, Denom));
			return Quotient;
		}
	}
}