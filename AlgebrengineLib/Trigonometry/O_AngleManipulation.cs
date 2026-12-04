namespace AlgebrengineLib.Trigonometry;

//Trigonometric elements have their own addition and multiplication, as they cannot derive from elementary algebra, which requires division
public class O_AngleAddition : OperatorBase<TrigonometricAngleElementNode, TrigonometricAngleElementNode, TrigonometricAngleElementNode>
{
	public O_AngleAddition(IUnconstrainedTrigonometricAngleElement sn1, IUnconstrainedTrigonometricAngleElement sn2) : base(new TrigonometricAngleElementNode(sn1), new TrigonometricAngleElementNode(sn2))
	{
		
	}
	public O_AngleAddition(TrigonometricAngleElementNode sn1, TrigonometricAngleElementNode sn2) : base(sn1, sn2)
	{
		
	}
	public O_AngleAddition(TrigAngle sn1, TrigAngle sn2) : base(new(sn1), new(sn2))
	{
		
	}
    public override bool Commutative {get {return true;}}
    public override Type[] Associatives {get {return [typeof(O_AngleAddition)];}}
    public override string TextRep {get {return " + ";}}

	protected override PropertyBase<TrigonometricAngleElementNode> simplificationProperty {get
		{
			return new P_Simplify_AngleAddition();
		}
	} 
}

public class O_AngleMultiplication : OperatorBase<TrigonometricAngleElementNode, TrigonometricAngleElementNode, TrigonometricAngleElementNode>
{
    public override bool Commutative {get {return true;}}
    public override Type[] Associatives {get {return [typeof(O_AngleMultiplication)];}}
    public override string TextRep {get {return " x ";}}
    public O_AngleMultiplication(IUnconstrainedTrigonometricAngleElement sn1, IUnconstrainedTrigonometricAngleElement sn2) : base(new TrigonometricAngleElementNode(sn1), new TrigonometricAngleElementNode(sn2))
    {
        
    }

    public O_AngleMultiplication(TrigonometricAngleElementNode sn1, TrigonometricAngleElementNode sn2) : base(sn1, sn2)
	{
		
	}

    protected override PropertyBase<TrigonometricAngleElementNode> simplificationProperty {get {return new P_Simplify_AngleMultiplication();}}
}

//TODO: Add subtraction and division operators for trig angles
public class O_AngleSubtraction : OperatorBase<TrigonometricAngleElementNode, TrigonometricAngleElementNode, TrigonometricAngleElementNode>
{
	public O_AngleSubtraction(IUnconstrainedTrigonometricAngleElement sn1, IUnconstrainedTrigonometricAngleElement sn2) : base(new TrigonometricAngleElementNode(sn1), new TrigonometricAngleElementNode(sn2))
	{
		
	}
	public O_AngleSubtraction(TrigonometricAngleElementNode sn1, TrigonometricAngleElementNode sn2) : base(sn1, sn2)
	{
		
	}
	public O_AngleSubtraction(TrigAngle sn1, TrigAngle sn2) : base(new(sn1), new(sn2))
	{
		
	}
    public override bool Commutative {get {return false;}}
    public override Type[] Associatives {get {return [];}}
    public override string TextRep {get {return " - ";}}

	protected override PropertyBase<TrigonometricAngleElementNode> simplificationProperty {get
		{
			return new P_Simplify_AngleSubtraction();
		}
	} 
}