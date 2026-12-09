namespace AlgebrengineLib.ElementaryAlgebra;
public class O_Addition : OperatorBase<AlgebraElementNode, AlgebraElementNode, AlgebraElementNode>
{
	public O_Addition(IUnconstrainedAlgebraElement sn1, IUnconstrainedAlgebraElement sn2) : base(new AlgebraElementNode(sn1), new AlgebraElementNode(sn2))
	{
		
	}
	public O_Addition(AlgebraElementNode sn1, AlgebraElementNode sn2) : base(sn1, sn2) {}
    public O_Addition(AlgebraElementNode sn1, Number sn2) : base(sn1, new(sn2)) {}
    public O_Addition(Number sn1, AlgebraElementNode sn2) : base(new(sn1), sn2) {}
	public O_Addition(Number sn1, Number sn2) : base(new(sn1), new(sn2)) {}


    public override bool Commutative {get {return true;}}
    public override Type[] Associatives {get {return [typeof(O_Addition)];}}
    public override string TextRep {get {return " + ";}}

	protected override PropertyBase<AlgebraElementNode> simplificationProperty {get
		{
			return new P_Simplify_Addition();
		}
	} 
}

public class O_Multiplication : OperatorBase<AlgebraElementNode, AlgebraElementNode, AlgebraElementNode>
{
    public override bool Commutative {get {return true;}}
    public override Type[] Associatives {get {return [typeof(O_Multiplication)];}}
    public override string TextRep {get {return " x ";}}
    public O_Multiplication(IUnconstrainedAlgebraElement sn1, IUnconstrainedAlgebraElement sn2) : base(new AlgebraElementNode(sn1), new AlgebraElementNode(sn2))
    {
        
    }

    public O_Multiplication(AlgebraElementNode sn1, AlgebraElementNode sn2) : base(sn1, sn2) {}
    public O_Multiplication(AlgebraElementNode sn1, Number sn2) : base(sn1, new(sn2)) {}
    public O_Multiplication(Number sn1, AlgebraElementNode sn2) : base(new(sn1), sn2) {}
	public O_Multiplication(Number sn1, Number sn2) : base(new(sn1), new(sn2)) {}

    protected override PropertyBase<AlgebraElementNode> simplificationProperty {get {return new P_Simplify_Multiplication();}}
}

public class O_Power : OperatorBase<AlgebraElementNode, AlgebraElementNode, AlgebraElementNode>
{
    public override bool Commutative {get {return true;}}
    public override Type[] Associatives {get {return [];}}
    public override string TextRep {get {return " ^ ";}}
    public O_Power(IUnconstrainedAlgebraElement sn1, IUnconstrainedAlgebraElement sn2) : base(new AlgebraElementNode(sn1), new AlgebraElementNode(sn2))
    {
        
    }

    public O_Power(AlgebraElementNode sn1, AlgebraElementNode sn2) : base(sn1, sn2) {}
    public O_Power(AlgebraElementNode sn1, Number sn2) : base(sn1, new(sn2)) {}
    public O_Power(Number sn1, AlgebraElementNode sn2) : base(new(sn1), sn2) {}
	public O_Power(Number sn1, Number sn2) : base(new(sn1), new(sn2)) {}

    protected override PropertyBase<AlgebraElementNode> simplificationProperty {get {return new P_Simplify_Exponentiation();}}
}



//These functionally do the same as combinations of the above, it just helps when writing properties to have them

public class O_Subtraction : OperatorBase<AlgebraElementNode, AlgebraElementNode, AlgebraElementNode>
{
    public override bool Commutative {get {return false;}}
    public override Type[] Associatives {get {return [];}}
    public override string TextRep {get {return " - ";}}
    public O_Subtraction(IUnconstrainedAlgebraElement sn1, IUnconstrainedAlgebraElement sn2) : base(new AlgebraElementNode(sn1), new AlgebraElementNode(sn2))
    {
        
    }

    public O_Subtraction(AlgebraElementNode sn1, AlgebraElementNode sn2) : base(sn1, sn2) {}
    public O_Subtraction(AlgebraElementNode sn1, Number sn2) : base(sn1, new(sn2)) {}
    public O_Subtraction(Number sn1, AlgebraElementNode sn2) : base(new(sn1), sn2) {}
	public O_Subtraction(Number sn1, Number sn2) : base(new(sn1), new(sn2)) {}

    protected override PropertyBase<AlgebraElementNode> simplificationProperty {get {return new P_Simplify_Subtraction();}}
}

public class O_Division : OperatorBase<AlgebraElementNode, AlgebraElementNode, AlgebraElementNode>
{
    public override bool Commutative {get {return false;}}
    public override Type[] Associatives {get {return [];}}
    public override string TextRep {get {return " / ";}}
    public O_Division(IUnconstrainedAlgebraElement sn1, IUnconstrainedAlgebraElement sn2) : base(new AlgebraElementNode(sn1), new AlgebraElementNode(sn2))
    {
        
    }

    public O_Division(AlgebraElementNode sn1, AlgebraElementNode sn2) : base(sn1, sn2) {}
    public O_Division(AlgebraElementNode sn1, Number sn2) : base(sn1, new(sn2)) {}
    public O_Division(Number sn1, AlgebraElementNode sn2) : base(new(sn1), sn2) {}
	public O_Division(Number sn1, Number sn2) : base(new(sn1), new(sn2)) {}

    protected override PropertyBase<AlgebraElementNode> simplificationProperty {get {return new P_Simplify_Division();}}
}

public class O_Root : OperatorBase<AlgebraElementNode, AlgebraElementNode, AlgebraElementNode>
{
    public override bool Commutative {get {return false;}}
    public override Type[] Associatives {get {return [];}}
    public override string TextRep {get {return " rt ";}} //TODO: Get better symbol

    //NOTE: FIRST ARGUMENT IS THE INVERSE POWER
    //ex. new O_Root(2, 16) corresponds to sqrt(16) = 4
    public O_Root(IUnconstrainedAlgebraElement sn1, IUnconstrainedAlgebraElement sn2) : base(new AlgebraElementNode(sn1), new AlgebraElementNode(sn2))
    {
        
    }

    public O_Root(AlgebraElementNode sn1, AlgebraElementNode sn2) : base(sn1, sn2) {}
    public O_Root(AlgebraElementNode sn1, Number sn2) : base(sn1, new(sn2)) {}
    public O_Root(Number sn1, AlgebraElementNode sn2) : base(new(sn1), sn2) {}
	public O_Root(Number sn1, Number sn2) : base(new(sn1), new(sn2)) {}

    protected override PropertyBase<AlgebraElementNode> simplificationProperty {get {return new P_Simplify_Root();}}
}