namespace AlgebrengineLib.Complex;
using AlgebrengineLib.ElementaryAlgebra;

using ICCEN_Generic = IConstrainedComplexElement<IUnconstrainedComplexElement, IUnconstrainedComplexElement>;

public class ComplexElementNode : ConstrainedBaseElement<ICCEN_Generic>
{
	public ComplexElementNode(IConstrainedOutputOperator<IConstrainedOutputBase<IUnconstrainedComplexElement>> op) : base(op)
    {
        
    }
	public ComplexElementNode(IUnconstrainedComplexElement i) : base(i)
	{
	}
	public ComplexElementNode(ICCEN_Generic i) : base(i)
	{
		
	}
	public ComplexElementNode(string vN, string vD) : base(vN, vD)
	{
		
	}
	
	public ComplexElementNode()
	{
		
	}
}

//DO NOT DERIVE FROM THIS INTERFACE UNLESS ABSOLUTELY NECESSARY
public interface IUnconstrainedComplexElement : IElementImplementer, IUnconstrainedAlgebraElement
{
	
}

public interface IConstrainedComplexElement<in InElement, out OutElement> : IUnconstrainedComplexElement, IConstrainedAlgebraElement<InElement, OutElement> where InElement : IUnconstrainedComplexElement, IUnconstrainedAlgebraElement where OutElement : IUnconstrainedComplexElement, IUnconstrainedAlgebraElement
{
	
}

public interface IComplexElementOperators<TSelf>
    : IUnconstrainedComplexElement, IAlgebraElementOperators<TSelf>
    where TSelf : IComplexElementOperators<TSelf>
{
    static abstract bool operator ==(TSelf left, TSelf right);
    static abstract bool operator !=(TSelf left, TSelf right);
    static abstract bool operator ==(TSelf left, Real right);
    static abstract bool operator !=(TSelf left, Real right);
}

public interface IComplexImplementer<TSelf> : IConstrainedComplexElement<TSelf, TSelf>, IComplexElementOperators<TSelf> where TSelf : IComplexImplementer<TSelf>
{
	
}


public class Real : TreeNode, IComplexImplementer<Real>
{
	private double realVal = double.NaN;
	public double RealVal
	{
		get
		{
			if (specialValue == Number.SpecialValue.None)
			{
				return realVal;
			}
			return Number.GetNumericalSpecialValue(specialValue);
		}
		private set { realVal = value; }
	}

	public Number.SpecialValue specialValue {get; private set;} = Number.SpecialValue.None;
	public bool hasSpecialValue {get {return specialValue != Number.SpecialValue.None;}}
	public bool specialNegated = false;
	public bool specialInverted = false;

	public Real(double val) : base(val) {
		RealVal = val;
	}

	public Real(Number.SpecialValue sv) : base()
	{
		specialValue = sv;
	}
	
	public Real(IConstrainedOutputOperator<Real> O) : base(O, false) {}

	public Real(string vN, string vD) : base(vN, vD) {}

	public Real() : base()
	{
		RealVal = 0;
	}
	public Real Add(Real otherNode)
	{
		return new(this.RealVal + otherNode.RealVal);
	}
	public Real Add(Number otherNode)
	{
		return new(this.RealVal + otherNode.NumberVal);
	}
	public Real Multiply(Real otherNode)
	{
		return new(this.RealVal * otherNode.RealVal);
	}
	public Real Multiply(Number otherNode)
	{
		return new(this.RealVal * otherNode.NumberVal);
	}

	public Real Power(Real otherNode)
	{
		return new(Math.Pow(this.RealVal, otherNode.RealVal));
	}
	public Real Power(Number otherNode)
	{
		return new(Math.Pow(this.RealVal, otherNode.NumberVal));
	}


	public void Negate()
	{
		if (hasSpecialValue)
		{
			this.specialNegated = !this.specialNegated;
		}
		else
		{
			this.RealVal *= -1;
		}
	}
	public void Invert()
	{
		if (hasSpecialValue)
		{
			this.specialInverted = !this.specialInverted;
		}
		else
		{
			this.RealVal = 1/this.RealVal;
		}
	}
	public double GetNumericValue()
	{
		return this.RealVal;
	}

	public static bool operator ==(Real left, Real right)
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
			return left.RealVal == right.RealVal;
		}
		return false;
	}
	public static bool operator ==(Real left, Number right)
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
			return left.RealVal == right.NumberVal;
		}
		return false;
	}
	public static bool operator !=(Real left, Real right)
	{
		return !(left == right);
	}
	public static bool operator !=(Real left, Number right)
	{
		return !(left == right);
	}

	public override bool Equals(object? obj)
	{
		return obj switch
		{
			Real real => this == real,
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
		return RealVal.GetHashCode();
	}
}