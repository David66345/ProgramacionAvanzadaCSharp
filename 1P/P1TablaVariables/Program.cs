using static System.Console;

static void DibujarMargen(){
    for (int i=0; i<=73; i++)
    {
        Write("-");
    }
    Write("\n");
}

DibujarMargen();
WriteLine($"{"Type",-8}{"Byte(s) of memory",-10}{"Min",18}{"Max",31}");
DibujarMargen();
WriteLine($"{"sbyte",-8}{sizeof(sbyte),-5}{sbyte.MinValue,30}{sbyte.MaxValue,31}");
WriteLine($"{"byte",-8}{sizeof(byte),-5}{byte.MinValue,30}{byte.MaxValue,31}");
WriteLine($"{"short",-8}{sizeof(short),-5}{short.MinValue,30}{short.MaxValue,31}");
WriteLine($"{"ushort",-8}{sizeof(ushort),-5}{ushort.MinValue,30}{ushort.MaxValue,31}");
WriteLine($"{"int",-8}{sizeof(int),-5}{int.MinValue,30}{int.MaxValue,31}");
WriteLine($"{"uint",-8}{sizeof(uint),-5}{uint.MinValue,30}{uint.MaxValue,31}");
WriteLine($"{"long",-8}{sizeof(long),-5}{long.MinValue,30}{long.MaxValue,31}");
WriteLine($"{"ulong",-8}{sizeof(ulong),-5}{ulong.MinValue,30}{ulong.MaxValue,31}");
WriteLine($"{"float",-8}{sizeof(float),-5}{float.MinValue,30}{float.MaxValue,31}");
WriteLine($"{"double",-8}{sizeof(double),-5}{double.MinValue,30}{double.MaxValue,31}");
WriteLine($"{"decimal",-8}{sizeof(decimal),-5}{decimal.MinValue,30}{decimal.MaxValue,31}");
DibujarMargen();