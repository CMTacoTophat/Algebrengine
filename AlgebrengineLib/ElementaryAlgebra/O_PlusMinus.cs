namespace AlgebrengineLib.ElementaryAlgebra;

//Future TO-DO: Develop this further when equations are properly implemented
public class O_PlusMinus : OperatorBase<AlgebraElementNode, TreeNode, AlgebraElementNode>
{
    public bool flipped = false; //for keeping track of which is +- and which is -+ in an equation with multiple of them
    public override bool Commutative {get {return false;}}
    public override Type[] Associatives {get {return [];}}
    public override string TextRep {get {return " +- ";}}
    //NOTE: keep constructors like this, even if only one argument is used. It helps when creating instances
    //non-strongly typed (like with Activator)
    public O_PlusMinus(TreeNode sn1, IUnconstrainedAlgebraElement sn2, bool f = false) : base(sn1, new AlgebraElementNode(sn2))
    {
        flipped = f;
    }

    public O_PlusMinus(TreeNode sn1, AlgebraElementNode sn2, bool f = false) : base(sn1, sn2)
	{
		flipped = f;
	}

    protected override PropertyBase<AlgebraElementNode> simplificationProperty {get {return new P_Reflexive<AlgebraElementNode>();}}
}