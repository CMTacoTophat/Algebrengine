namespace AlgebrengineLib.Trigonometry.P_Identities;

/*
    Co-Function Identities
    1.      cos(pi/2 - x) = sin(x) <
    2.      sin(pi/2 - x) = cos(x) <
    3.      cot(pi/2 - x) = tan(x) <
    4.      tan(pi/2 - x) = cot(x) <
    5.      sec(pi/2 - x) = csc(x) <
    6.      csc(pi/2 - x) = sec(x) <
*/

public class P_Cofunction_CS : PropertyBase<TrigonometricScalarElementNode>
{
	protected override TrigonometricScalarElementNode InputBaseTopo
	{
		get {
            //cos(pi/2 - theta) = sin(theta)
			TrigonometricAngleElementNode T = new("prop_cofunc_1_theta", "θ");
            TrigonometricAngleElementNode PiOverTwo = new(new TrigAngle(true, 1.0/2)); 
            TrigonometricAngleElementNode Arg = new(new O_AngleSubtraction(PiOverTwo, T));
        
            TrigonometricScalarElementNode CosFunc = new(new O_Cos(new(), Arg));
            return CosFunc;
		}
	}
	
	protected override TrigonometricScalarElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_cofunc_1_theta", "θ");
            TrigonometricScalarElementNode SinFunc = new(new O_Sin(new(), T));
            return SinFunc;
		}
	}
}

public class P_Cofunction_SC : PropertyBase<TrigonometricScalarElementNode>
{
	protected override TrigonometricScalarElementNode InputBaseTopo
	{
		get {
            //sin(pi/2 - theta) = cos(theta)
			TrigonometricAngleElementNode T = new("prop_cofunc_2_theta", "θ");
            TrigonometricAngleElementNode PiOverTwo = new(new TrigAngle(true, 1.0/2));
            TrigonometricAngleElementNode Arg = new(new O_AngleSubtraction(PiOverTwo, T));
        
            TrigonometricScalarElementNode SinFunc = new(new O_Sin(new(), Arg));
            return SinFunc;
		}
	}
	
	protected override TrigonometricScalarElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_cofunc_2_theta", "θ");
            TrigonometricScalarElementNode CosFunc = new(new O_Cos(new(), T));
            return CosFunc;
		}
	}
}

public class P_Cofunction_TC : PropertyBase<TrigonometricScalarElementNode>
{
	protected override TrigonometricScalarElementNode InputBaseTopo
	{
		get {
            //tan(pi/2 - theta) = cot(theta)
			TrigonometricAngleElementNode T = new("prop_cofunc_3_theta", "θ");
            TrigonometricAngleElementNode PiOverTwo = new(new TrigAngle(true, 1.0/2)); 
            TrigonometricAngleElementNode Arg = new(new O_AngleSubtraction(PiOverTwo, T));
        
            TrigonometricScalarElementNode TanFunc = new(new O_Tan(new(), Arg));
            return TanFunc;
		}
	}
	
	protected override TrigonometricScalarElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_cofunc_3_theta", "θ");
            TrigonometricScalarElementNode CotFunc = new(new O_Cot(new(), T));
            return CotFunc;
		}
	}
}

public class P_Cofunction_CT : PropertyBase<TrigonometricScalarElementNode>
{
	protected override TrigonometricScalarElementNode InputBaseTopo
	{
		get {
            //cot(pi/2 - theta) = tan(theta)
			TrigonometricAngleElementNode T = new("prop_cofunc_4_theta", "θ");
            TrigonometricAngleElementNode PiOverTwo = new(new TrigAngle(true, 1.0/2));
            TrigonometricAngleElementNode Arg = new(new O_AngleSubtraction(PiOverTwo, T));
        
            TrigonometricScalarElementNode CotFunc = new(new O_Cot(new(), Arg));
            return CotFunc;
		}
	}
	
	protected override TrigonometricScalarElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_cofunc_4_theta", "θ");
            TrigonometricScalarElementNode TanFunc = new(new O_Tan(new(), T));
            return TanFunc;
		}
	}
}

public class P_Cofunction_SK : PropertyBase<TrigonometricScalarElementNode>
{
	protected override TrigonometricScalarElementNode InputBaseTopo
	{
		get {
            //sec(pi/2 - theta) = csc(theta)
			TrigonometricAngleElementNode T = new("prop_cofunc_5_theta", "θ");
            TrigonometricAngleElementNode PiOverTwo = new(new TrigAngle(true, 1.0/2)); 
            TrigonometricAngleElementNode Arg = new(new O_AngleSubtraction(PiOverTwo, T));
        
            TrigonometricScalarElementNode SecFunc = new(new O_Sec(new(), Arg));
            return SecFunc;
		}
	}
	
	protected override TrigonometricScalarElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_cofunc_5_theta", "θ");
            TrigonometricScalarElementNode CscFunc = new(new O_Csc(new(), T));
            return CscFunc;
		}
	}
}

public class P_Cofunction_KS : PropertyBase<TrigonometricScalarElementNode>
{
	protected override TrigonometricScalarElementNode InputBaseTopo
	{
		get {
            //csc(pi/2 - theta) = sec(theta)
			TrigonometricAngleElementNode T = new("prop_cofunc_6_theta", "θ");
            TrigonometricAngleElementNode PiOverTwo = new(new TrigAngle(true, 1.0/2)); 
            TrigonometricAngleElementNode Arg = new(new O_AngleSubtraction(PiOverTwo, T));
        
            TrigonometricScalarElementNode CscFunc = new(new O_Csc(new(), Arg));
            return CscFunc;
		}
	}
	
	protected override TrigonometricScalarElementNode OutputBaseTopo
	{
		get {
			TrigonometricAngleElementNode T = new("prop_cofunc_6_theta", "θ");
            TrigonometricScalarElementNode SecFunc = new(new O_Sec(new(), T));
            return SecFunc;
		}
	}
}