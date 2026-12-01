using AlgebrengineLib.ElementaryAlgebra;

namespace AlgebrengineLib.Trigonometry.P_Identities;

/*
    Pythagorean Identities
    1.      sin^2 + cos^2 = 1
    2.      tan^2 + 1 = sec^2
    3.      1 + cot^2 = csc^2
*/

public class P_Pythagorean_SC : PropertyBase<AlgebraElementNode>
{
	protected override AlgebraElementNode InputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_pythagorean_1_theta", "theta");
            TrigonometricScalarElementNode SinNode = new(new O_Sin(new(), T));
            TrigonometricScalarElementNode CosNode = new(new O_Cos(new(), T));

            AlgebraElementNode Sin2Node = new(new O_Power(SinNode.node!, new Number(2)));
            AlgebraElementNode Cos2Node = new(new O_Power(CosNode.node!, new Number(2)));

            AlgebraElementNode SinCosSum = new(new O_Addition(Sin2Node, Cos2Node));
            return SinCosSum;
		}
	}
	
	protected override AlgebraElementNode OutputBaseTopo
	{
		get {
			return new AlgebraElementNode(new Number(1));
		}
	}
}

public class P_Pythagorean_TS : PropertyBase<AlgebraElementNode>
{
	protected override AlgebraElementNode InputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_pythagorean_2_theta", "theta");
            //tan^2 + 1 = sec^2
            TrigonometricScalarElementNode TanNode = new(new O_Tan(new(), T));
            AlgebraElementNode Tan2Node = new(new O_Power(TanNode.node!, new Number(2)));
            AlgebraElementNode UnityNode = new(new Number(1));

            AlgebraElementNode TanUnitySum = new(new O_Addition(Tan2Node, UnityNode));
            return TanUnitySum;
		}
	}
	
	protected override AlgebraElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_pythagorean_2_theta", "theta");
            TrigonometricScalarElementNode SecNode = new(new O_Sec(new(), T));
            AlgebraElementNode Sec2Node = new(new O_Power(SecNode.node!, new Number(2)));

            return Sec2Node;
		}
	}
}

public class P_Pythagorean_CC : PropertyBase<AlgebraElementNode>
{
	protected override AlgebraElementNode InputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_pythagorean_3_theta", "theta");
            //cot^2 + 1 = csc^2
            TrigonometricScalarElementNode CotNode = new(new O_Cot(new(), T));
            AlgebraElementNode Cot2Node = new(new O_Power(CotNode.node!, new Number(2)));
            AlgebraElementNode UnityNode = new(new Number(1));

            AlgebraElementNode TanUnitySum = new(new O_Addition(Cot2Node, UnityNode));
            return TanUnitySum;
		}
	}
	
	protected override AlgebraElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_pythagorean_3_theta", "theta");
            TrigonometricScalarElementNode CscNode = new(new O_Csc(new(), T));
            AlgebraElementNode Sec2Node = new(new O_Power(CscNode.node!, new Number(2)));

            return Sec2Node;
		}
	}
}