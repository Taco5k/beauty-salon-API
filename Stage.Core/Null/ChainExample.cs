using System.Reflection;

namespace Stage.Core.Null;

public abstract class ChainExample
{
    public int _x { get; set; }
    public int _y { get; set; }

    public ChainExample(int x) : this(x, 0)
    {
    }

    public ChainExample(int x, int y)
    {
        _x = x;
        _y = y;
    }
}