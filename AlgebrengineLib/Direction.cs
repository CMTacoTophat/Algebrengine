namespace AlgebrengineLib;

/*  
    This class is designed to help find a particular node in the tree, repeatedly, or search for a particular place in the tree

    KEY: 
        -1 means sub node 1, 
        0 means finished/at target (optional)
        1 means sub node 2

        all else should be disregarded

*/
public class Direction
{
    public Stack<sbyte> dirStack {get; private set;}

    public void Go(bool d)
    {
        dirStack.Push((sbyte)(d ? 1 : -1));
    }

    public void Go(int d)
    {
        if (d <= 1 && d >= -1)
        {
            dirStack.Push((sbyte)d);
        }
    }
    public void Go(char c)
    {
        c = char.ToUpper(c);

        switch (c)
        {
            case '<':
                dirStack.Push(-1);
                break;
            case 'O':
                dirStack.Push(0);
                break;
            case '>':
                dirStack.Push(1);
                break;
        }
    }

    public void GoBack()
    {
        dirStack.TryPop(out _);
    }

    //Start with no direction
    public Direction()
    {
        dirStack = new();
    }
    //Start from stack
    public Direction(Stack<sbyte> dir)
    {
        dirStack = dir;
    }

    //Start in one direction
    public Direction(bool d)
    {
        dirStack = new();
        Go(d);
    }
    public Direction(int d)
    {
        dirStack = new();
        Go(d);
    }
    public Direction(char d)
    {
        dirStack = new();
        Go(d);
    }

    //Start with an existing Direction object, and add on
    public Direction(Direction dir, bool d)
    {
        dirStack = dir.dirStack;
        Go(d);
    }

    public Direction(Direction dir, int d)
    {
        dirStack = dir.dirStack;
        Go(d);
    }

    public Direction(Direction dir, char d)
    {
        dirStack = dir.dirStack;
        Go(d);
    }

    //Choose between two child nodes on where to go
    public static TreeNode PickNext(TreeNode sn1, TreeNode sn2, sbyte d)
    {


        switch (d)
        {
            case -1:
                return sn1;
            case 1: 
                return sn2;
            case 0:
                return sn1.Parent; //NOTE: might be a bad choice
            default:
                return TreeNode.INVALID_ELEMENT("Direction object improperly constructed");
        }
    }
    public TreeNode PickNext(TreeNode sn1, TreeNode sn2, int depth)
    {
        return PickNext(sn1, sn2, dirStack.Reverse().ElementAt(depth));
    }


    //Serialize
    public override string ToString()
    {
        string line = "";
        foreach (sbyte s in dirStack.Reverse()) //so it goes from bottom to top
        {
            char c = 'X';
            switch (s)
            {
                case -1:
                    c = '<';
                    break;
                case 0:
                    c = 'O';
                    break;
                case 1:
                    c = '>';
                    break;
            }
            line += c;
            line += ' ';
        }
        return line;
    }

    //de-serialize
    public Direction(string s)
    {
        dirStack = new();
        GoFromString(s);
    }
    public void GoFromString(string s)
    {
        foreach (char c in s)
        {
            Go(c);
        }
    }

    public static implicit operator Direction(string s)
    {
        Direction d = new();
        d.GoFromString(s);
        return d;
    }
}