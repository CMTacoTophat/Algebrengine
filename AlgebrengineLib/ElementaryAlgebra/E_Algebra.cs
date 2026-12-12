namespace AlgebrengineLib.ElementaryAlgebra;

using ICAE_Generic = IConstrainedAlgebraElement<IUnconstrainedAlgebraElement, IUnconstrainedAlgebraElement>;

public class AlgebraElementNode : ConstrainedBaseElement<ICAE_Generic>
{
	public AlgebraElementNode(IConstrainedOutputOperator<IConstrainedOutputBase<IUnconstrainedAlgebraElement>> op) : base(op)
    {
        
    }
	public AlgebraElementNode(IUnconstrainedAlgebraElement i) : base(i)
	{
	}
	public AlgebraElementNode(ICAE_Generic i) : base(i)
	{
		
	}
	public AlgebraElementNode(string vN, string vD) : base(vN, vD)
	{
		
	}
	public AlgebraElementNode()
	{
		
	}
}

//DO NOT DERIVE FROM THIS INTERFACE UNLESS ABSOLUTELY NECESSARY
public interface IUnconstrainedAlgebraElement : IElementImplementer
{
	
}

public interface IConstrainedAlgebraElement<in InElement, out OutElement> : IUnconstrainedAlgebraElement where InElement : IUnconstrainedAlgebraElement where OutElement : IUnconstrainedAlgebraElement
{
	public OutElement Add(InElement otherNode);
	public OutElement Add(Number otherNode);
	public OutElement Multiply(InElement otherNode);
	public OutElement Multiply(Number otherNode);
    public OutElement Power(InElement otherNode);
    public OutElement Power(Number otherNode);
	public void Negate();
	public void Invert();
	//NOTE: Not possible for all implementers - in that case, return NaN
	public double GetNumericValue();
}

//Interface to allow for equality checking with algebra elements, and to assist when checking
//for certain properties (like x/x = 1)
public interface IAlgebraElementOperators<TSelf>
    : IUnconstrainedAlgebraElement
    where TSelf : IAlgebraElementOperators<TSelf>
{
    static abstract bool operator ==(TSelf left, TSelf right);
    static abstract bool operator !=(TSelf left, TSelf right);
    static abstract bool operator ==(TSelf left, Number right);
    static abstract bool operator !=(TSelf left, Number right);
}

public interface IAlgebraImplementer<TSelf> : IConstrainedAlgebraElement<TSelf, TSelf>, IAlgebraElementOperators<TSelf> where TSelf : IAlgebraImplementer<TSelf>
{
	
}

public partial class Number : TreeNode, IAlgebraImplementer<Number>
{
	private double numberVal = float.NaN;
	public double NumberVal
	{
		get {
			if (specialValue == SpecialValue.None) {
				return numberVal;
			} else
			{ //In this case, just return a numerical value for literal computation
				return GetNumericalSpecialValue(specialValue);
			}
			
		}
		private set {numberVal = value;}
	}
	public enum SpecialValue
	{
		None, //if it doesn't have a special value (i. e., use the number val)
		Pi,
		E,
		GoldenRatio, 
		Gamma, //Euler's (other) constant

	}

	public static double GetNumericalSpecialValue(SpecialValue s)
	{
        return s switch
        {
            SpecialValue.Pi => MathF.PI,
            SpecialValue.E => MathF.E,
            SpecialValue.GoldenRatio => (double)((1 + MathF.Sqrt(5)) / 2),
            SpecialValue.Gamma => 0.57721566490153286,//possible to-do: find some library for this
            _ => 0,
        };
    }

	public SpecialValue specialValue {get; private set;} = SpecialValue.None;
	public bool hasSpecialValue {get {return specialValue != SpecialValue.None;}}
	public bool specialNegated = false;
	public bool specialInverted = false;

	public Number(double val) : base(val) {
		NumberVal = val;
	}
	public Number(SpecialValue sv) : base()
	{
		specialValue = sv;
	}
	
	public Number(IConstrainedOutputOperator<Number> O) : base(O, false) {}

	public Number(string vN, string vD) : base(vN, vD) {}

	public Number() : base()
	{
		NumberVal = 0;
	}

	public static AlgebraElementNode Rational(double num, double den)
	{
		Number Numerator = new(num);
		Number Denominator = new(den);
		AlgebraElementNode Quot = new(new O_Division(Numerator, Denominator));
		return Quot;
	}

	public Number Add(Number otherNode)
	{
		return new(this.NumberVal + otherNode.NumberVal);
	}
	public Number Multiply(Number otherNode)
	{
		return new(this.NumberVal * otherNode.NumberVal);
	}
    public Number Power(Number otherNode)
    {
        return new(Math.Pow(this.NumberVal, otherNode.NumberVal));
    }

	public void Negate()
	{
		if (hasSpecialValue)
		{
			this.specialNegated = !this.specialNegated;
		} else
		{
			this.NumberVal *= -1;
		}
		
	}
	public void Invert()
	{
		if (hasSpecialValue)
		{
			this.specialInverted = !this.specialInverted;
		} else
		{
			this.NumberVal = 1/this.NumberVal;
		}
	}
	public double GetNumericValue()
	{
		return this.NumberVal;
	}


	public static bool operator ==(Number left, Number right)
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
			return left.NumberVal == right.NumberVal;
		}
		return false;
	}
	public static bool operator !=(Number left, Number right)
	{
		return !(left == right);
	}

	public override bool Equals(object? obj)
	{
		return obj switch
		{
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
		return NumberVal.GetHashCode();
	}
}