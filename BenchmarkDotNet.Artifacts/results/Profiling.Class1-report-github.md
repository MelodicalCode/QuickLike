```

BenchmarkDotNet v0.15.8, Linux Fedora Linux 44 (KDE Plasma Desktop Edition)
Intel Core Ultra 5 135U 0.40GHz, 1 CPU, 14 logical and 12 physical cores
.NET SDK 10.0.109
  [Host]     : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.9 (10.0.9, 10.0.926.27113), X64 RyuJIT x86-64-v3


```
| Method                          | Equal | Mean      | Error     | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|-------------------------------- |------ |----------:|----------:|----------:|------:|--------:|----------:|------------:|
| DotNet_Equals_Ordinal           | False |  2.128 ns | 0.0055 ns | 0.0043 ns |  1.00 |    0.00 |         - |          NA |
| QuickLike_IsEqualTo             | False |  3.881 ns | 0.0764 ns | 0.0638 ns |  1.82 |    0.03 |         - |          NA |
| DotNet_Equals_OrdinalIgnoreCase | False |  6.091 ns | 0.0178 ns | 0.0148 ns |  2.86 |    0.01 |         - |          NA |
| QuickLike_IsEqualTo_IgnoreCase  | False | 35.633 ns | 0.7241 ns | 0.6773 ns | 16.75 |    0.31 |         - |          NA |
|                                 |       |           |           |           |       |         |           |             |
| DotNet_Equals_Ordinal           | True  |  2.137 ns | 0.0048 ns | 0.0042 ns |  1.00 |    0.00 |         - |          NA |
| QuickLike_IsEqualTo             | True  |  4.052 ns | 0.0180 ns | 0.0169 ns |  1.90 |    0.01 |         - |          NA |
| DotNet_Equals_OrdinalIgnoreCase | True  |  5.316 ns | 0.0094 ns | 0.0079 ns |  2.49 |    0.01 |         - |          NA |
| QuickLike_IsEqualTo_IgnoreCase  | True  | 34.702 ns | 0.3979 ns | 0.3722 ns | 16.24 |    0.17 |         - |          NA |
