using AlgebrengineLib.ElementaryAlgebra;

namespace AlgebrengineLib.Trigonometry.P_Identities;

/*
	1. sin(-theta) = -sin(theta)
	2. cos(-theta) = cos(theta)
	3. tan(-theta) = -tan(theta)
	4. cot(-theta) = -cot(theta)
	5. csc(-theta) = -csc(theta)
	6. sec(-theta) = sec(theta) 
*/

public class P_EvenOdd_Sin : PropertyBase<AlgebraElementNode>
{
	protected override AlgebraElementNode InputBaseTopo
	{
		get {
            //sin(-theta) = -sin(theta)
			TrigonometricAngleElementNode T = new("prop_evod_1_theta", "theta");
            TrigonometricAngleElementNode Negator = new(new TrigAngle(-1));
            TrigonometricAngleElementNode Arg = new(new O_AngleMultiplication(T, Negator));
        
            AlgebraElementNode SinFunc = new(new O_Sin(new(), Arg));
            return SinFunc;
		}
	}
	
	protected override AlgebraElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_evod_1_theta", "theta");
            TrigonometricScalarElementNode SinFunc = new(new O_Sin(new(), T));
            TrigonometricScalarElementNode Negator = new(new TrigScalar(-1));
            
            AlgebraElementNode NegSin = new(new O_Multiplication(Negator.node!, SinFunc.node!));
            return NegSin;
		}
	}
}

public class P_EvenOdd_Cos : PropertyBase<AlgebraElementNode>
{
	protected override AlgebraElementNode InputBaseTopo
	{
		get {
            //cos(-theta) = cos(theta)
			TrigonometricAngleElementNode T = new("prop_evod_2_theta", "theta");
            TrigonometricAngleElementNode Negator = new(new TrigAngle(-1));
            TrigonometricAngleElementNode Arg = new(new O_AngleMultiplication(T, Negator));
        
            AlgebraElementNode CosFunc = new(new O_Cos(new(), Arg));
            return CosFunc;
		}
	}
	
	protected override AlgebraElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_evod_2_theta", "theta");
            AlgebraElementNode PosCos = new(new O_Cos(new(), T));
            return PosCos;
		}
	}
}

public class P_EvenOdd_Tan : PropertyBase<AlgebraElementNode>
{
	protected override AlgebraElementNode InputBaseTopo
	{
		get {
            //tan(-theta) = -tan(theta)
			TrigonometricAngleElementNode T = new("prop_evod_3_theta", "theta");
            TrigonometricAngleElementNode Negator = new(new TrigAngle(-1));
            TrigonometricAngleElementNode Arg = new(new O_AngleMultiplication(T, Negator));
        
            AlgebraElementNode TanFunc = new(new O_Tan(new(), Arg));
            return TanFunc;
		}
	}
	
	protected override AlgebraElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_evod_3_theta", "theta");
            TrigonometricScalarElementNode TanFunc = new(new O_Tan(new(), T));
            TrigonometricScalarElementNode Negator = new(new TrigScalar(-1));
            
            AlgebraElementNode NegTan = new(new O_Multiplication(Negator.node!, TanFunc.node!));
            return NegTan;
		}
	}
}

public class P_EvenOdd_Cot : PropertyBase<AlgebraElementNode>
{
	protected override AlgebraElementNode InputBaseTopo
	{
		get {
            //cot(-theta) = -cot(theta)
			TrigonometricAngleElementNode T = new("prop_evod_4_theta", "theta");
            TrigonometricAngleElementNode Negator = new(new TrigAngle(-1));
            TrigonometricAngleElementNode Arg = new(new O_AngleMultiplication(T, Negator));
        
            AlgebraElementNode CotFunc = new(new O_Cot(new(), Arg));
            return CotFunc;
		}
	}
	
	protected override AlgebraElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_evod_4_theta", "theta");
            TrigonometricScalarElementNode CotFunc = new(new O_Cot(new(), T));
            TrigonometricScalarElementNode Negator = new(new TrigScalar(-1));
            
            AlgebraElementNode NegSin = new(new O_Multiplication(Negator.node!, CotFunc.node!));
            return NegSin;
		}
	}
}

public class P_EvenOdd_Csc : PropertyBase<AlgebraElementNode>
{
	protected override AlgebraElementNode InputBaseTopo
	{
		get {
            //csc(-theta) = -csc(theta)
			TrigonometricAngleElementNode T = new("prop_evod_5_theta", "theta");
            TrigonometricAngleElementNode Negator = new(new TrigAngle(-1));
            TrigonometricAngleElementNode Arg = new(new O_AngleMultiplication(T, Negator));
        
            AlgebraElementNode CscFunc = new(new O_Csc(new(), Arg));
            return CscFunc;
		}
	}
	
	protected override AlgebraElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_evod_5_theta", "theta");
            TrigonometricScalarElementNode CscFunc = new(new O_Csc(new(), T));
            TrigonometricScalarElementNode Negator = new(new TrigScalar(-1));
            
            AlgebraElementNode NegCsc = new(new O_Multiplication(Negator.node!, CscFunc.node!));
            return NegCsc;
		}
	}
}

public class P_EvenOdd_Sec : PropertyBase<AlgebraElementNode>
{
	protected override AlgebraElementNode InputBaseTopo
	{
		get {
            //sec(-theta) = sec(theta)
			TrigonometricAngleElementNode T = new("prop_evod_6_theta", "theta");
            TrigonometricAngleElementNode Negator = new(new TrigAngle(-1));
            TrigonometricAngleElementNode Arg = new(new O_AngleMultiplication(T, Negator));
        
            AlgebraElementNode SecFunc = new(new O_Sec(new(), Arg));
            return SecFunc;
		}
	}
	
	protected override AlgebraElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_evod_6_theta", "theta");
            AlgebraElementNode PosSec = new(new O_Sec(new(), T));
            return PosSec;
		}
	}
}