using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using BenchmarkDotNet.Running;
using QuickLike.Extensions;

namespace Profiling;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class Class1
{
    public int Length { get; set; } = 64;

    [Params(true, false)]
    public bool Equal { get; set; }

    private string _left = string.Empty;
    private string _right = string.Empty;

    [GlobalSetup]
    public void GlobalSetup()
    {
        _left = BuildInput(Length);

        if (Equal)
        {
            _right = new string(_left);
            return;
        }

        var chars = _left.ToCharArray();
        chars[^1] = chars[^1] == 'z' ? 'y' : 'z';
        _right = new string(chars);
    }

    [Benchmark(Baseline = true)]
    public bool DotNet_Equals_Ordinal()
        => string.Equals(_left, _right, StringComparison.Ordinal);

    [Benchmark]
    public bool DotNet_Equals_OrdinalIgnoreCase()
        => string.Equals(_left, _right, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool QuickLike_IsEqualTo()
        => _left.IsEqualToCaseSensitive(_right);

    [Benchmark]
    public bool QuickLike_IsEqualTo_IgnoreCase()
        => _left.IsEqualToCaseInsensitive(_right);

    private static string BuildInput(int length)
    {
        var chars = new char[length];
        for (int i = 0; i < length; i++)
        {
            chars[i] = (char)('a' + (i % 26));
        }

        return new string(chars);
    }
}

public static class Program
{
    public static void Main(string[] args)
    {
        BenchmarkRunner.Run<Class1>();
    }
}
