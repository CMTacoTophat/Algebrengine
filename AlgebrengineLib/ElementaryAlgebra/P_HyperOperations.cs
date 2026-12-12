namespace AlgebrengineLib.ElementaryAlgebra;

//Exmaples of methods that need to override the typical topology:
//turning A + A + A ... into N*A and back

//TODO: Finish implementing
public class P_Add_to_Mult : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //(N)*A + A = (N + 1) * A
            AlgebraElementNode N = new("prop_atm_coef", "N");
            AlgebraElementNode A1 = new("prop_atm_var", "A");
            AlgebraElementNode A2 = new("prop_atm_var", "A");

            AlgebraElementNode Prod = new(new O_Multiplication(N, A1));
            AlgebraElementNode Sum = new(new O_Addition(Prod, A2));

            return Sum;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            AlgebraElementNode N = new("prop_atm_coef", "N");
            AlgebraElementNode A = new("prop_atm_var", "A");

            Number One = new(1);
            AlgebraElementNode Sum = new(new O_Addition(One, N));
            AlgebraElementNode Prod = new(new O_Multiplication(Sum, A));

            return Prod;
        }
    }

}

public class P_Mult_to_Add : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo
    {
        get
        {
            //N*A = (N - 1)*A + A
            AlgebraElementNode N = new("prop_mta_coef", "N");
            AlgebraElementNode A = new("prop_mta_var", "A");

            AlgebraElementNode Prod = new(new O_Multiplication(N, A));
            return Prod;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo
    {
        get
        {
            AlgebraElementNode N = new("prop_mta_coef", "N");
            AlgebraElementNode A1 = new("prop_mta_var", "A");
            AlgebraElementNode A2 = new("prop_mta_var", "A");

            Number One = new(1);
            AlgebraElementNode Diff = new(new O_Subtraction(N, One));

            AlgebraElementNode Prod = new(new O_Multiplication(Diff, A1));
            AlgebraElementNode Sum = new(new O_Addition(Prod, A2));

            return Sum;
        }
    }

    //TODO: Override CanBeApplied to make sure the coefficient can have one subtracted from it
}