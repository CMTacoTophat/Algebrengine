namespace AlgebrengineLib.ElementaryAlgebra;

public class P_Simplify_Addition : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo {get
        {
            //A + B = C
            AlgebraElementNode A = new("prop_simplify_addition_a", "a");
			AlgebraElementNode B = new("prop_simplify_addition_b", "b");

            AlgebraElementNode ABSum = new(new O_Addition(A, B));
            return ABSum;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo {get
        {
            //A + B = C
			AlgebraElementNode A = new("prop_simplify_addition_a", "a");
			AlgebraElementNode B = new("prop_simplify_addition_b", "b");
			
            AlgebraElementNode C;
            C = new(A.node!.Add(B.node!));
			return C;
        }
    }
}

public class P_Simplify_Multiplication : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo {get
        {
            //A * B = C
            AlgebraElementNode A = new("prop_simplify_multiplication_a", "a");
			AlgebraElementNode B = new("prop_simplify_multiplication_b", "b");

            AlgebraElementNode ABSum = new(new O_Multiplication(A, B));
            return ABSum;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo {get
        {
            //A * B = C
			AlgebraElementNode A = new("prop_simplify_multiplication_a", "a");
			AlgebraElementNode B = new("prop_simplify_multiplication_b", "b");
			
			AlgebraElementNode C = new(A.node!.Multiply(B.node!));
			return C;
        }
    }
}

public class P_Simplify_Exponentiation : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo {get
        {
            //A ^ B = C
            AlgebraElementNode A = new("prop_simplify_exponentiation_a", "a");
			AlgebraElementNode B = new("prop_simplify_exponentiation_b", "b");

            AlgebraElementNode ABSum = new(new O_Power(A, B));
            return ABSum;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo {get
        {
            //A ^ B = C
			AlgebraElementNode A = new("prop_simplify_exponentiation_a", "a");
			AlgebraElementNode B = new("prop_simplify_exponentiation_b", "b");
			
			AlgebraElementNode C = new(A.node!.Power(B.node!));
			return C;
        }
    }
}




public class P_Simplify_Subtraction : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo {get
        {
            //A - B = C
            AlgebraElementNode A = new("prop_simplify_subtraction_a", "a");
			AlgebraElementNode B = new("prop_simplify_subtraction_b", "b");

            AlgebraElementNode ABDiff = new(new O_Subtraction(A, B));
            return ABDiff;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo {get
        {
            //A - B = C
			AlgebraElementNode A = new("prop_simplify_exponentiation_a", "a");
			AlgebraElementNode B = new("prop_simplify_exponentiation_b", "b");
			
            B.node!.Negate();

			AlgebraElementNode C = new(A.node!.Add(B.node!));
			return C;
        }
    }
}

public class P_Simplify_Division : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo {get
        {
            //A / B = C
            AlgebraElementNode A = new("prop_simplify_multiplication_a", "a");
			AlgebraElementNode B = new("prop_simplify_multiplication_b", "b");

            AlgebraElementNode ABProd = new(new O_Multiplication(A, B));
            return ABProd;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo {get
        {
            //A / B = C
			AlgebraElementNode A = new("prop_simplify_multiplication_a", "a");
			AlgebraElementNode B = new("prop_simplify_multiplication_b", "b");
			
            if (B.node is Number n && n.NumberVal == 0)
            {
                return TreeNode.INVALID_ELEMENT<AlgebraElementNode>("divided by 0", true);
            }

            B.node!.Invert();

			AlgebraElementNode C = new(A.node!.Multiply(B.node!));
			return C;
        }
    }
}

public class P_Simplify_Root : PropertyBase<AlgebraElementNode>
{
    protected override AlgebraElementNode InputBaseTopo {get
        {
            //A root of B = C
            AlgebraElementNode A = new("prop_simplify_root_a", "a");
			AlgebraElementNode B = new("prop_simplify_root_b", "b");

            AlgebraElementNode ABSum = new(new O_Multiplication(A, B));
            return ABSum;
        }
    }

    protected override AlgebraElementNode OutputBaseTopo {get
        {
            //A root of B = C
			AlgebraElementNode A = new("prop_simplify_root_a", "a");
			AlgebraElementNode B = new("prop_simplify_root_b", "b");

            A.node!.Negate();

			AlgebraElementNode C = new(B.node!.Power(A.node!));
			return C;
        }
    }
}