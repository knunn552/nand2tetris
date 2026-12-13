using VirtualMachine_Full;

// This Full implementation of the virtual machine will be different then the previous one in that this one will have to take many .vm files and bundle all into one assembly file.

//string inputFile = @"C:\Files\nand2tetris\nand2tetris\projects\7\StackArithmetic\SimpleAdd\SimpleAdd.vm";
//string inputFile = @"C:\Files\nand2tetris\nand2tetris\projects\7\StackArithmetic\StackTest\StackTest.vm";
//string inputFile = @"C:\Files\nand2tetris\nand2tetris\projects\8\ProgramFlow\BasicLoop\BasicLoop.vm";
//string inputFile = @"C:\Files\nand2tetris\nand2tetris\projects\8\ProgramFlow\FibonacciSeries\FibonacciSeries.vm";
//string inputFile = @"C:\Files\nand2tetris\nand2tetris\projects\8\FunctionCalls\SimpleFunction\SimpleFunction.vm";
//string inputFile = @"C:\Files\nand2tetris\nand2tetris\projects\8\FunctionCalls\SimpleFunction\SimpleFunction.vm";

//string outputFile = @"C:\Files\nand2tetris\nand2tetris\projects\7\StackArithmetic\SimpleAdd\SimpleAdd.asm";
//string outputFile = @"C:\Files\nand2tetris\nand2tetris\projects\7\StackArithmetic\StackTest\StackTest.asm";
//string outputFile = @"C:\Files\nand2tetris\nand2tetris\projects\8\ProgramFlow\BasicLoop\BasicLoop.asm";
//string outputFile = @"C:\Files\nand2tetris\nand2tetris\projects\8\ProgramFlow\FibonacciSeries\FibonacciSeries.asm";
//string outputFile = @"C:\Files\nand2tetris\nand2tetris\projects\8\FunctionCalls\SimpleFunction\SimpleFunction.asm";
//string outputFile = @"C:\Files\nand2tetris\nand2tetris\projects\8\FunctionCalls\SimpleFunction\SimpleFunction.asm";

// string fileName = Path.GetFileNameWithoutExtension(inputFile); // Returns "BasicTest"


// So now we can still have a single output file, but the fileName from which we're reading from will be different. 

using VirtualMachine_Full;

//string inputPath = @"C:\Files\nand2tetris\nand2tetris\projects\8\FunctionCalls\FibonacciElement";
string inputPath = @"C:\Files\nand2tetris\nand2tetris\projects\8\FunctionCalls\StaticsTest";

bool isDirectory = Directory.Exists(inputPath);
string[] vmFiles = isDirectory
    ? Directory.GetFiles(inputPath, "*.vm")
    : new[] { inputPath };

string outputFile = isDirectory
    ? Path.Combine(inputPath, $"{Path.GetFileName(inputPath)}.asm")
    : Path.ChangeExtension(inputPath, ".asm");

CodeWriter writer = new CodeWriter(outputFile, string.Empty);

if (isDirectory)
{
    writer.WriteInit();
}

foreach (string file in vmFiles)
{
    string fileName = Path.GetFileNameWithoutExtension(file);
    writer.SetFileName(fileName);

    Parser parser = new Parser(file);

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
        else if (type == CommandType.C_LABEL)
        {
            writer.WriteLabel(parser.Arg1());
        }
        else if (type == CommandType.C_IF)
        {
            writer.WriteIf(parser.Arg1());
        }
        else if (type == CommandType.C_GOTO)
        {
            writer.WriteGoto(parser.Arg1());
        }
        else if (type == CommandType.C_FUNCTION)
        {
            writer.WriteFunction(parser.Arg1(), parser.Arg2());
        }
        else if (type == CommandType.C_RETURN)
        {
            writer.WriteReturn();
        }
        else if (type == CommandType.C_CALL)
        {
            writer.WriteCall(parser.Arg1(), parser.Arg2());
        }
    }
}

writer.Close();
Console.WriteLine("Done! Your ASM file is ready.");
