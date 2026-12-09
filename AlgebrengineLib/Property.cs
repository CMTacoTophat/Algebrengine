using System.Runtime.CompilerServices;

namespace AlgebrengineLib;

//Since trees are not constructed with properties, but they are things applied later, strict type forcing
//doesn't seem necessary for now. In the future, however, one would have to make an unconstrained base, and
//most likely constrained input/output interfaces, with one generic each, representing the root node for
//the input topology and output topology. The constrained class would then have to be modified to use these
//generics for the IBT and OBT, as well as during the Apply/DefaulyApply methods.

//TODO: Add a way to combine multiple properties into a one-step process, both when programming and when running
public abstract class PropertyBase<T> where T : TreeNode, new()
{
	public bool enabled = true;
	protected abstract T InputBaseTopo { get; }
	public virtual T GetInputBaseTopology() {return InputBaseTopo;}
	protected abstract T OutputBaseTopo { get; }
	public virtual T GetOutputBaseTopology() {return OutputBaseTopo;}
	public virtual T Apply(T t, out bool success) {return DefaultApply(t, out success);}
	public virtual bool CanBeApplied(T t) { return true; }
	
	//In case there isn't anything special the property needs to check/do during the application process
	protected T DefaultApply(T t, out bool success) {
		if (!CanBeApplied(t)) {success = false; return t;}

		success = false;
		T result;
		
		for (int i = 0; i < t.alternativeArrangements.Length; i++) {
			//don't need to make a copy of IBT - the variables name are used to modify the STORE
			if (TreeNode.CheckIfSimilar(InputBaseTopo, t.alternativeArrangements[i], true, true, true)) {
				success = true;
				break;
			}
		}

		if (!success)
		{
			return t; //unchanged
		}

		//DO generate a copy of OBT, so its variables aren't replaced during application
		result = (T)OutputBaseTopo.GenerateCopy(); 
		result.ReplaceAsVariable(true);
		return result;
	}
}


//=================================================================================================
//=================================================================================================
//=================================================================================================


/*
	This class is meant to compile properties into a sort of chain, such that, while running,
	users can simplify steps when problem solving to reduce tedium, or potentially discover an
	existing property on their own for educational purposes
*/

// FUTURE to-do: add the ability to compare stack properties to existing ones, and trigger something
// (the student(?) discovered something on their own!)
public class StackProperty<T> : PropertyBase<T> where T : TreeNode, new()
{
	protected T? StartingTopo; //if necessary
	protected Stack<PropertyBase<T>> Properties = new();
	protected Stack<Direction> ApplySpots = new();
	protected Stack<T> FullTrees = new();

    protected override T InputBaseTopo
	{
		get {return Properties.Last().GetInputBaseTopology();}
	}

    protected override T OutputBaseTopo 
	{
		get {return Properties.Peek().GetOutputBaseTopology();}
	}

	public void AddProperty(PropertyBase<T> prop, Direction appSpot, out bool success)
	{
		/*

		EXPLANATION: a copy is made of the last full tree. Then, it check if the property can be applied where it says it can.
		If so, replace the copy with the new property applied, which makes it the new full tree, before pushing this new property
		and the application spot.

		*/
		T copy = (T)FullTrees.Peek().GenerateCopy();

		if (TreeNode.CheckIfSimilar(copy.GetNodeFromDirection(appSpot), prop.GetInputBaseTopology(), true, true, true))
		{
			ApplySpots.Push(appSpot);
			copy.ReplaceAsVariable(true);
			FullTrees.Push(copy);
			Properties.Push(prop);

			success = true;
		}
		success = false;
	}

	public StackProperty(PropertyBase<T> startProp, T startTopo, Direction appSpot)
	{
		StartingTopo = startTopo;
		AddProperty(startProp, appSpot, out _); //TODO: Handle better
	}
}