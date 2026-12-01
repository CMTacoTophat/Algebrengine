namespace AlgebrengineLib;

//Since trees are not constructed with properties, but they are things applied later, strict type forcing
//doesn't seem necessary for now. In the future, however, one would have to make an unconstrained base, and
//most likely constrained input/output interfaces, with one generic each, representing the root node for
//the input topology and output topology. The constrained class would then have to be modified to use these
//generics for the IBT and OBT, as well as during the Apply/DefaulyApply methods.

//TODO: ADD A GENERIC FOR THE TYPE OF THE PARENT-MOST NODE

//TODO: Add a way to combine multiple properties into a one-step process, both when programming and when running
public abstract class PropertyBase<T> where T : TreeNode, new()
{
	public bool enabled = true;
	protected abstract T InputBaseTopo { get; }
	protected abstract T OutputBaseTopo { get; }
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