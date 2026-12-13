


using VirtualMachine;

//string inputFile = @"C:\Files\nand2tetris\nand2tetris\projects\7\StackArithmetic\SimpleAdd\SimpleAdd.vm";
//string inputFile = @"C:\Files\nand2tetris\nand2tetris\projects\7\StackArithmetic\StackTest\StackTest.vm";
string inputFile = @"C:\Files\nand2tetris\nand2tetris\projects\7\MemoryAccess\BasicTest\BasicTest.vm";

//string outputFile = @"C:\Files\nand2tetris\nand2tetris\projects\7\StackArithmetic\SimpleAdd\SimpleAdd.asm";
//string outputFile = @"C:\Files\nand2tetris\nand2tetris\projects\7\StackArithmetic\StackTest\StackTest.asm";
string outputFile = @"C:\Files\nand2tetris\nand2tetris\projects\7\MemoryAccess\BasicTest\BasicTest.asm";


string fileName = Path.GetFileNameWithoutExtension(inputFile); // Returns "BasicTest"
CodeWriter writer = new CodeWriter(outputFile, fileName);

Parser parser = new Parser(inputFile);

while (parser.HasMoreCommands())
{
    parser.Advance();
    CommandType type = parser.GetCommandType();
   
    if (type == CommandType.C_ARITHMETIC)
    {
        Console.WriteLine($"Arithmetic Command: {parser.Arg1()}");    
        writer.WriteArithmetic(parser.Arg1());
    }
    else if (type == CommandType.C_PUSH || type == CommandType.C_POP)
    {
        Console.WriteLine($"{type}: Segment = {parser.Arg1()}, Index = {parser.Arg2()}");
        writer.WritePushPop(type, parser.Arg1(), parser.Arg2());
    }
}

writer.Close();
Console.WriteLine("Done! Your ASM file is ready.");