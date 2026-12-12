namespace AlgebrengineLib.Trigonometry;

using ICTAEN_Generic = IConstrainedTrigonometricAngleElement<IUnconstrainedTrigonometricAngleElement, IUnconstrainedTrigonometricAngleElement, IUnconstrainedTrigonometricScalarElement>;

public class TrigonometricAngleElementNode : ConstrainedBaseElement<ICTAEN_Generic>
{
	public TrigonometricAngleElementNode(IConstrainedOutputOperator<IConstrainedOutputBase<IUnconstrainedTrigonometricAngleElement>> op) : base(op)
    {
        
    }
	public TrigonometricAngleElementNode(IUnconstrainedTrigonometricAngleElement i) : base(i)
	{
	}
	public TrigonometricAngleElementNode(ICTAEN_Generic i) : base(i)
	{
		
	}
	public TrigonometricAngleElementNode(string vN, string vD) : base(vN, vD)
	{
		
	}
	
	public TrigonometricAngleElementNode()
	{
		
	}
}

//DO NOT DERIVE FROM THIS INTERFACE UNLESS ABSOLUTELY NECESSARY
public interface IUnconstrainedTrigonometricAngleElement : IElementImplementer
{
	
}

//There are certian things that can be used in trigonometric functions that aren't scalars, and don't give out scalars
//(mostly via taylor expansion, as it seems) - why a specific scalar output is needed


//TODO: MODERNIZE THIS ELEMENT DEFINITION AND ADD EQUALITY OPERATORS (also be sure to check for multiples of pi in them!)
public interface IConstrainedTrigonometricAngleElement<in InElement, out OutAngleElement, out OutScalarElement> : IUnconstrainedTrigonometricAngleElement where InElement : IUnconstrainedTrigonometricAngleElement where OutAngleElement : IUnconstrainedTrigonometricAngleElement where OutScalarElement : IUnconstrainedTrigonometricScalarElement
{
	//Angle needs to be able to add to and multiply with a different trigscalar node
	public OutAngleElement Add(InElement otherNode);
	public OutAngleElement Add(TrigAngle otherNode);
	public OutAngleElement Add(TrigScalar otherNode);
	public OutAngleElement Multiply(InElement otherNode);
	//dont require angle multiplication
	public OutAngleElement Multiply(TrigScalar otherNode);
	public void Negate();

	//will always return a trigscalar
	public OutScalarElement Sin();
	public OutScalarElement Cos();
	public OutScalarElement Tan();
	public OutScalarElement Sinh();
	public OutScalarElement Cosh();
	public OutScalarElement Tanh();
}

public interface ITrigonometricAngleElementOperators<TSelf>
    : IUnconstrainedTrigonometricAngleElement
    where TSelf : ITrigonometricAngleElementOperators<TSelf>
{
    static abstract bool operator ==(TSelf left, TSelf right);
    static abstract bool operator !=(TSelf left, TSelf right);
    static abstract bool operator ==(TSelf left, TrigAngle right);
    static abstract bool operator !=(TSelf left, TrigAngle right);
}

public interface ITrigonometricAngleImplementer<TSelf> : IConstrainedTrigonometricAngleElement<TSelf, TSelf, TrigScalar>, ITrigonometricAngleElementOperators<TSelf> where TSelf : ITrigonometricAngleImplementer<TSelf>
{
	
}

// Node for the input to trigonometric functions - can be, but not 
public class TrigAngle : TreeNode, ITrigonometricAngleImplementer<TrigAngle>
{
	private double angle = float.NaN;
	public double Angle {get
		{
			return isPiMultiple ? piMultiple * MathF.PI : angle;
		} private set
		{
			angle = value;
		}
	}
	public bool isPiMultiple = false;
	public double piMultiple {get; private set;} = 0;
	public TrigAngle(double val) : base(val) {
		Angle = val;
	}
	public TrigAngle(bool iPM, double mult)
	{
		// iPM should always be positive, just used to differentiate the constructors 
		// (although this should probably be done better at some point)
		isPiMultiple = iPM;
		piMultiple = mult;
	}
	
	public TrigAngle(IConstrainedOutputOperator<TrigAngle> O) : base(O, false) {}

	public TrigAngle(string vN, string vD) : base(vN, vD) {}

	public TrigAngle() : base()
	{
		Angle = 0;
	}
	public TrigAngle Add(TrigAngle otherNode)
	{
		if (this.isPiMultiple && otherNode.isPiMultiple)
		{
			return new(true, this.piMultiple + otherNode.piMultiple);
		}
		return new(this.Angle + otherNode.Angle);
	}
	public TrigAngle Multiply(TrigAngle otherNode)
	{
		//Don't check for pi multiple. It would be pi^2, which basically never shows up
		return new(this.Angle * otherNode.Angle);
	}

    public TrigAngle Add(TrigScalar otherNode)
    {
        return new(this.Angle + otherNode.ScalarVal);
    }

    public TrigAngle Multiply(TrigScalar otherNode)
    {
        return new(this.Angle * otherNode.ScalarVal);
    }
	public void Negate()
	{
		if (isPiMultiple)
		{
			this.piMultiple *= -1;
		} else
		{
			this.Angle *= -1;
		}
	}

	public TrigScalar Sin()
	{
		return new(Math.Sin(Angle));
	}
	public TrigScalar Cos()
	{
		return new(Math.Cos(Angle));
	}
	public TrigScalar Tan()
	{
		return new(Math.Tan(Angle));
	}
	public TrigScalar Sinh()
	{
		return new(Math.Sinh(Angle));
	}
	public TrigScalar Cosh()
	{
		return new(Math.Cosh(Angle));
	}
	public TrigScalar Tanh()
	{
		return new(Math.Tanh(Angle));
	}

	public static bool operator ==(TrigAngle left, TrigAngle right)
	{
		if (ReferenceEquals(left, right))
		{
			return true;
		}
		if (left is null || right is null)
		{
			return false;
		}
		if (left.isPiMultiple && right.isPiMultiple)
		{
			return	left.piMultiple == right.piMultiple;
		}
		if (!left.isPiMultiple && !right.isPiMultiple)
		{
			return left.angle == right.angle;
		}
		return false;
	}
	public static bool operator !=(TrigAngle left, TrigAngle right)
	{
		return !(left == right);
	}

	public override bool Equals(object? obj)
	{
		return obj switch
		{
			TrigAngle tAngle => this == tAngle,
			_ => false,
		};
	}
	public override int GetHashCode()
	{
		if (isPiMultiple)
		{
			return HashCode.Combine(piMultiple);
		}
		return Angle.GetHashCode();
	}
}