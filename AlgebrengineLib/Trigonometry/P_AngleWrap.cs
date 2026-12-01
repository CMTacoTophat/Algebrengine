namespace AlgebrengineLib.Trigonometry;

//TODO: Implement for a generic addition term above 2*pi, taking the modulo as needed
public class P_AngleWrap : PropertyBase<TrigonometricAngleElementNode>
{
    public override bool CanBeApplied(TrigonometricAngleElementNode t)
    {
        //only apply if within a trig function
        var op = t.Parent.Operator;
        return op is O_Sin || op is O_Cos || op is O_Tan || op is O_Csc || op is O_Sec || op is O_Cot;
    }
    protected override TrigonometricAngleElementNode InputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T = new("prop_angwrap_theta", "theta");
            TrigonometricAngleElementNode Offset = new(new TrigAngle(2 * Math.PI)); //TODO: Check this better (see other to-do)
            TrigonometricAngleElementNode Arg = new(new O_AngleAddition(T, Offset));
            return Arg;
        }
    }

    protected override TrigonometricAngleElementNode OutputBaseTopo
    {
        get
        {
            return new("prop_angwrap_theta", "theta");
        }
    }
}