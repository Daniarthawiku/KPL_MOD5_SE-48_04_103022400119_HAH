using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

public class PemrosesData
{
    public T DapatkanNilaiTerbesar<T>(T a, T b, T c)
    {
        Console.WriteLine($"Nilai 1: {a}");
        Console.WriteLine($"Nilai 2: {b}");
        Console.WriteLine($"Nilai 3: {c}");
        
        dynamic arr = a;
        if (c > arr)
        {
            arr = c;
        } 
        if (b > arr)
        {
            arr = b;
        } 
        if (a > arr){
            arr = a;
        }
        Console.WriteLine($"Nilai terbesar " + arr);
        return arr;
    }
    static void Main(string[] args)
    {
        PemrosesData data = new PemrosesData();
        long max = data.DapatkanNilaiTerbesar(10, 24, 19);
    }
}
