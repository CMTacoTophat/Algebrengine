using AlgebrengineLib.ElementaryAlgebra;

namespace AlgebrengineLib.Trigonometry.P_Identities;

/*
    Sum to Product Formulae
    1.      sin(x) + sin(y) = 2sin((x + y)/2)cos((x - y)/2)
    2.      sin(x) - sin(y) = 2sin((x - y)/2)cos((x + y)/2)
    3.      cos(x) - cos(y) = -2sin((x + y)/2)cos((x - y)/2)
    4.      cos(x) + cos(y) = 2cos((x + y)/2)cos((x - y)/2)
*/

//TODO: Finish Trig Identities

public class P_SumProduct_SM : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            TrigonometricAngleElementNode T1 = new("prop_sumprod_1_theta_1", "theta");
            TrigonometricAngleElementNode T2 = new("prop_sumprod_1_theta_2", "theta");

            AlgebraElementNode SinFunc1 = new(new O_Sin(new(), T1));
            AlgebraElementNode SinFunc2 = new(new O_Sin(new(), T2));

            AlgebraElementNode SinSum = new(new O_Addition(SinFunc1, SinFunc2));
            return SinSum;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo => throw new NotImplementedException();
}