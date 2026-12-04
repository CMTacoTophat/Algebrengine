namespace AlgebrengineLib;

// every namespace branch has its own "element", an interface with the required ways that two nodes can be simplified.
// for example, linear algebra needs a simplest, minimum element where two of them can be combined into one by adding or multiplying.
// if some future class or add-on wants to create their own node (type of mathematical object) to work with this namespace, 
// such as complex numbers (which can be added and multiplied), they only need to inherit the interface and fill out the methods,
// such that the behavior for "addition" (by each component) and "multiplication" (FOIL) is defined for them.

//this is the interface to be inherited by any elements DEFINED FOR THE NAMESPACE
//See the linear algebra, complex number, and basics libraries for examples

//TODO: Add support for generating a copy, and then carrying over the node
public abstract class UnconstrainedBaseElement : TreeNode
{
    public UnconstrainedBaseElement(string vN, string vD) : base(vN, vD)
    {
        
    }
    public UnconstrainedBaseElement(IConstrainedOutputOperator<IUnconstrainedOutputBase> op)
    {
        
    }
    public UnconstrainedBaseElement()
    {
        
    }
    public virtual bool IsCompatibleNode(IElementImplementer e)
	{
		return false;
	}
}

public interface IUnconstrainedOutputBase
{
    
}

public interface IConstrainedOutputBase<out NType> : IUnconstrainedOutputBase where NType : IElementImplementer
{
    NType GetNode();
}

public abstract class ConstrainedBaseElement<ImpType> : UnconstrainedBaseElement, IConstrainedOutputBase<ImpType> where ImpType : IElementImplementer
{
    public ImpType? node;
    public override bool IsCompatibleNode(IElementImplementer e)
	{
		return e is ImpType;
	}

    public ImpType GetNode()
    {
        return node!;
    }
    public ConstrainedBaseElement(IConstrainedOutputOperator<IConstrainedOutputBase<IElementImplementer>> op) : base(op)
    {
        ConstrainedOutputOperator = (IConstrainedOutputOperator<TreeNode>)op; //TODO: Handle better
        if (op is OperatorBase o)
        {
            Operator = o;
            SubNode1 = o.GetGenericSubNode1();
            SubNode2 = o.GetGenericSubNode2();
            if (node is TreeNode t)
            {
                t.Operator = o;
                t.ConstrainedOutputOperator = (IConstrainedOutputOperator<TreeNode>)op; //TODO: Handle better
                t.SubNode1 = o.GetGenericSubNode1();
                t.SubNode2 = o.GetGenericSubNode2();
            }
        } else
        {
            Operator = new INVALID_OPERATOR("Constrained Base Element operator argument does not derive from OperatorBase", false);
        }
    }

    public ConstrainedBaseElement(IElementImplementer i)
	{
		if (i is TreeNode && i is ImpType n)
		{
			//TODO: Figure out what to REALLY do here
            node = n;
		} else
		{
			// Figure out
		}
        
	}
    public ConstrainedBaseElement(string vN, string vD) : base(vN, vD)
    {
        this.MakeVariable(vN, vD);
        //this.ReplaceAsVariable();
    }
    
    public ConstrainedBaseElement()
    {
        
    }
}
//this is the interface to be inherited by the interface for elements MADE AFTER, OUTSIDE OF THE NAMESPACE
public interface IElementImplementer
{
    
}