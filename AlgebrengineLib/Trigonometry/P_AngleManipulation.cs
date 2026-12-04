namespace AlgebrengineLib.Trigonometry;

public class P_Simplify_AngleAddition : PropertyBase<TrigonometricAngleElementNode>
{
    protected override TrigonometricAngleElementNode InputBaseTopo {get
        {
            //A + B = C
            TrigonometricAngleElementNode A = new("prop_simplify_addition_number_a", "a");
			TrigonometricAngleElementNode B = new("prop_simplify_addition_number_b", "b");

            TrigonometricAngleElementNode ABSum = new(new O_AngleAddition(A, B));
            return ABSum;
        }
    }

    protected override TrigonometricAngleElementNode OutputBaseTopo {get
        {
            //A + B = C
			TrigonometricAngleElementNode A = new("prop_simplify_addition_number_a", "a");
			TrigonometricAngleElementNode B = new("prop_simplify_addition_number_b", "b");
			
            TrigonometricAngleElementNode C;
            C = new(A.node!.Add(B.node!));
			return C;
        }
    }
}

public class P_Simplify_AngleMultiplication : PropertyBase<TrigonometricAngleElementNode>
{
    protected override TrigonometricAngleElementNode InputBaseTopo {get
        {
            //A * B = C
            TrigonometricAngleElementNode A = new("prop_simplify_multiplication_number_a", "a");
			TrigonometricAngleElementNode B = new("prop_simplify_multiplication_number_b", "b");

            TrigonometricAngleElementNode ABSum = new(new O_AngleMultiplication(A, B));
            return ABSum;
        }
    }

    protected override TrigonometricAngleElementNode OutputBaseTopo {get
        {
            //A * B = C
			TrigonometricAngleElementNode A = new("prop_simplify_multiplication_number_a", "a");
			TrigonometricAngleElementNode B = new("prop_simplify_multiplication_number_b", "b");
			
			TrigonometricAngleElementNode C = new(A.node!.Multiply(B.node!));
			return C;
        }
    }
}

public class P_Simplify_AngleSubtraction : PropertyBase<TrigonometricAngleElementNode>
{
    protected override TrigonometricAngleElementNode InputBaseTopo {get
        {
            //A - B = C
            TrigonometricAngleElementNode A = new("prop_simplify_subtraction_a", "a");
			TrigonometricAngleElementNode B = new("prop_simplify_subtraction_b", "b");

            TrigonometricAngleElementNode ABDiff = new(new O_AngleSubtraction(A, B));
            return ABDiff;
        }
    }

    protected override TrigonometricAngleElementNode OutputBaseTopo {get
        {
            //A - B = C
			TrigonometricAngleElementNode A = new("prop_simplify_exponentiation_a", "a");
			TrigonometricAngleElementNode B = new("prop_simplify_exponentiation_b", "b");
			
            B.node!.Negate();

			TrigonometricAngleElementNode C = new(A.node!.Add(B.node!));
			return C;
        }
    }
}