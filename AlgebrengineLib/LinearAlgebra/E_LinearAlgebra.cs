using System.Numerics;
using AlgebrengineLib.ElementaryAlgebra;

namespace AlgebrengineLib.LinearAlgebra;




/*
EXAMPLE CREATION OF AN ALGEBRA ELEMENT (not real term):

Here, the linear algebra library defines its own interface to interact with
any newly-created nodes that wish to take part in said algebra. It does this by making an
unconstrained interface, merely to check if an node is valid for linear algebra (as
all nodes MUST inherit from the constrained version, which is more difficult to check), and
an unconstrained interface, which actually specifies the behavior

*/

/*
	TODO:
	
	A. 	Find a better place to put this to-do
	B. 	Make MANY of the classes partial, so modders can extend them to use their own node interfaces, such that
		connction would be seamless


*/
using ICLAE_Generic = IConstrainedLinearAlgebraElement<IUnconstrainedLinearAlgebraElement, IUnconstrainedLinearAlgebraElement>;
public class LinearAlgebraElementNode : ConstrainedBaseElement<ICLAE_Generic>//, IConstrainedLinearAlgebraElement<LinearAlgebraElementNode>
{
	public LinearAlgebraElementNode(IConstrainedOutputOperator<IConstrainedOutputBase<IUnconstrainedLinearAlgebraElement>> op) : base(op)
    {
        
    }
	public LinearAlgebraElementNode(IUnconstrainedLinearAlgebraElement i) : base(i)
	{
	}
	public LinearAlgebraElementNode(ICLAE_Generic i) : base(i)
	{
		
	}
	public LinearAlgebraElementNode(string vN, string vD) : base(vN, vD)
	{
		
	}
	
	public LinearAlgebraElementNode()
	{
		
	}
}

//DO NOT DERIVE FROM THIS INTERFACE UNLESS ABSOLUTELY NECESSARY
public interface IUnconstrainedLinearAlgebraElement : IElementImplementer, IUnconstrainedAlgebraElement
{
	
}

public interface IConstrainedLinearAlgebraElement<in InElement, out OutElement> : IUnconstrainedLinearAlgebraElement, IConstrainedAlgebraElement<InElement, OutElement> where InElement : IUnconstrainedLinearAlgebraElement, IUnconstrainedAlgebraElement where OutElement : IUnconstrainedLinearAlgebraElement, IUnconstrainedAlgebraElement
{
	
}

public interface ILinearAlgebraElementOperators<TSelf>
    : IUnconstrainedLinearAlgebraElement, IAlgebraElementOperators<TSelf>
    where TSelf : ILinearAlgebraElementOperators<TSelf>
{
    static abstract bool operator ==(TSelf left, TSelf right);
    static abstract bool operator !=(TSelf left, TSelf right);
    static abstract bool operator ==(TSelf left, Scalar right);
    static abstract bool operator !=(TSelf left, Scalar right);
}

public interface ILinearAlgebraImplementer<TSelf> : IConstrainedLinearAlgebraElement<TSelf, TSelf>, ILinearAlgebraElementOperators<TSelf> where TSelf : ILinearAlgebraImplementer<TSelf>
{
	
}


public partial class Scalar : TreeNode, ILinearAlgebraImplementer<Scalar>
{
	private double scalarVal = double.NaN;
	public double ScalarVal
	{
		get
		{
			if (specialValue == Number.SpecialValue.None)
			{
				return scalarVal;
			}
			return Number.GetNumericalSpecialValue(specialValue);
		}
		private set { scalarVal = value; }
	}

	public enum SpecialValue
	{
		None,
		Pi,
		E,
		GoldenRatio,
		Gamma,
	}

	public Number.SpecialValue specialValue {get; private set;} = Number.SpecialValue.None;
	public bool hasSpecialValue {get {return specialValue != Number.SpecialValue.None;}}
	public bool specialNegated = false;
	public bool specialInverted = false;

	public Scalar(double val) : base(val) {
		ScalarVal = val;
	}

	public Scalar(Number.SpecialValue sv) : base()
	{
		specialValue = sv;
	}
	
	public Scalar(IConstrainedOutputOperator<LinearAlgebraElementNode> O) : base(O, false) {}

	public Scalar(string vN, string vD) : base(vN, vD) {}

	public Scalar() : base()
	{
		ScalarVal = 0;
	}
	public Scalar Add(Scalar otherNode)
	{
		return new(this.ScalarVal + otherNode.ScalarVal);
	}
	public Scalar Add(Number otherNode)
	{
		return new(this.ScalarVal + otherNode.NumberVal);
	}
	public Scalar Multiply(Scalar otherNode)
	{
		return new(this.ScalarVal * otherNode.ScalarVal);
	}
	public Scalar Multiply(Number otherNode)
	{
		return new(this.ScalarVal * otherNode.NumberVal);
	}

	public Scalar Power(Scalar otherNode)
	{
		return new(Math.Pow(this.ScalarVal,otherNode.ScalarVal));
	}
	public Scalar Power(Number otherNode)
	{
		return new(Math.Pow(this.ScalarVal, otherNode.NumberVal));
	}


	public void Negate()
	{
		if (hasSpecialValue)
		{
			this.specialNegated = !this.specialNegated;
		}
		else
		{
			this.ScalarVal *= -1;
		}
	}
	public void Invert()
	{
		if (hasSpecialValue)
		{
			this.specialInverted = !this.specialNegated;
		}
		else
		{
			this.ScalarVal = 1/this.ScalarVal;
		}
	}
	public double GetNumericValue()
	{
		return this.ScalarVal;
	}

	public static bool operator ==(Scalar left, Scalar right)
	{
		if (ReferenceEquals(left, right))
		{
			return true;
		}
		if (left is null || right is null)
		{
			return false;
		}
		if (left.hasSpecialValue && right.hasSpecialValue)
		{
			return	left.specialValue == right.specialValue &&
					left.specialNegated == right.specialNegated &&
					left.specialInverted == right.specialInverted;
		}
		if (!left.hasSpecialValue && !right.hasSpecialValue)
		{
			return left.ScalarVal == right.ScalarVal;
		}
		return false;
	}
	public static bool operator ==(Scalar left, Number right)
	{
		if (left is null || right is null)
		{
			return false;
		}
		if (left.hasSpecialValue && right.hasSpecialValue)
		{
			return	left.specialValue == right.specialValue &&
					left.specialNegated == right.specialNegated &&
					left.specialInverted == right.specialInverted;
		}
		if (!left.hasSpecialValue && !right.hasSpecialValue)
		{
			return left.ScalarVal == right.NumberVal;
		}
		return false;
	}
	public static bool operator !=(Scalar left, Scalar right)
	{
		return !(left == right);
	}
	public static bool operator !=(Scalar left, Number right)
	{
		return !(left == right);
	}

	public override bool Equals(object? obj)
	{
		return obj switch
		{
			Scalar scalar => this == scalar,
			Number number => this == number,
			_ => false,
		};
	}
	public override int GetHashCode()
	{
		if (hasSpecialValue)
		{
			return HashCode.Combine(specialValue, specialNegated, specialInverted);
		}
		return ScalarVal.GetHashCode();
	}
}