using System.Collections.Generic;
using System.Net;
using System.Text;

namespace VirtualMachine_Full
{
    internal class CodeWriter
    {
        // Note: all commands have 1 of 3 patterns: command, command arg, command arg1 arg2
        // Writer
        private StreamWriter _writer;
        private int _labelCounter;
        private string _fileName;
        //private int _staticVariableCount; // This isn't needed or wanted. The index is how we we keep track of static variables.
        // If we used this one and incremented it's value everytime, the locations of the pushes and pops would be untraceable.

        // Construnctor
        public CodeWriter(string outputFile, string fileName = "")
        {
            _writer = new StreamWriter(outputFile);
            _fileName = fileName;
        }


        // Add a method that allows us to dynamically update the file from which .vm is being read while the output file stays consistent.
        public void SetFileName(string fileName)
        {
            _fileName = fileName;
        }

        // Close Writer
        public void Close()
        {
            _writer.Close();
        }


        // WriteArithmetic - this writes the assembly needed to perform any arithmetic operation
        // All logic within WriteArithmetic, after implementation, stays the same. The stack itself won't need to be updated but where were pushing and pulling values from (segments) will be.
        // // So, the below WritePushPop is the only thing that really needs an update for stage 2 of this chapter. 
        public void WriteArithmetic(string command)
        {
            if (command == "add")
            {
                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M");
                _writer.WriteLine("@SP");
                _writer.WriteLine("A=M-1");
                _writer.WriteLine("M=D+M");
            }
            else if (command == "sub")
            {
                // Had AI do this as a understand the pattern
                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M");

                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M-D");

                _writer.WriteLine("@SP");
                _writer.WriteLine("A=M");
                _writer.WriteLine("M=D");
                _writer.WriteLine("@SP");
                _writer.WriteLine("M=M+1");
            }
            else if (command == "neg")
            {
                // Had AI do this as a understand the pattern
                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M");
                _writer.WriteLine("@SP");
                _writer.WriteLine("A=M");
                _writer.WriteLine("M=-D");
                _writer.WriteLine("@SP");
                _writer.WriteLine("M=M+1");
            }

            else if (command == "eq")
            {
                // So at this point the value are already pushed on the stack, we don't need to worry about that because the WritePushPop method already handles that.
                // So, we'll get the @SP and compare that two topmost values
                _writer.WriteLine("@SP");
                // _writer.WriteLine("A=M"); // Load M into A so we can get the actual value where the stack pointer is
                // The above was actually wrong. Why? I think because A = M would be silly. Why overwrite the A value? We need to decrement the incoming M value. Wait, no we don't, not yet.
                // I think D=M would be better because M is the value at the address at the top of the stack pointer.
                //_writer.WriteLine("D=M"); // D=M is still wrong
                // Both of the above are wrong but A=M was the closest to being right. The reason it's wrong is because the stack has a 1-address layer of padding. 
                // So, it would be more appropriate to write:
                // _writer.WriteLine("A=M-1"); // Actually, this is wrong too because both A and M need to be updated with the address where our number lives
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M"); // Set D to the value so we can get ready to make a C instruction to compare two numbers

                // Now we need to go get the other value sitting below what's currently sitting in A while also updating the pointing in M
                // So, just like above, we'll do
                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");

                // Now that M is going to have our actual value, we'll can to an equality check against what's already sitting in D.
                // I'm thinking a simple substraction between D and M and output that as M going to RAM and elsewhere
                //_writer.WriteLine("M = M - D"); M-D is the correct formula but storing it back into M is a trap. My next guess would be to store in D
                _writer.WriteLine("D=M-D");

                // At this point, D just has the subtraction result of M-D, but we need to do something with that. 
                // I need to use dummy addresses to understand what's going on. 
                // So, we probably to something based on the condition, which is always going ot be a jump.
                //_writer.WriteLine("D;JEQ");
                // Before the writer.WriteLine(D:JEQ), we actually need to update the A register because a jump instruction always jumps to whatever is in the A register
                _writer.WriteLine($"@EQ_TRUE_{_labelCounter}"); // Not sure where _labelCounter is coming from, but this will be where the jump happens if the two values are equal
                // Then, if D doesn't equal 0, we know they aren't equal, so we don't jump but continue on with some other assembly code
                _writer.WriteLine("D;JEQ"); // Eq is always a conditional, so we'll always either jump somewhere else or continue with the current execution branch


                // I'm assuming that we'll need another jump if they aren't equal. Yes, this is true.
                // It's also important to note that in the hack architecture, true is represented with -1 and false is 0

                // write the false path now
                _writer.WriteLine($"D=0"); // Set D to 0 to denote that it's false
                _writer.WriteLine($"EQ_FALSE_{_labelCounter}");
                _writer.WriteLine("D;JEQ");

                // Set up the jump destination for when the subtraction result is 0;
                _writer.WriteLine($"(EQ_TRUE_{_labelCounter})");
                // Since D is 0, we know we have to set it to -1 to denote that the two values were equal
                _writer.WriteLine("D=-1");
                _writer.WriteLine($"(EQ_FALSE_{_labelCounter})"); // This says "EQ_FALSE" but it should really be "EQ_END" for better readability of what's going on

                // At this point we can set the true/false value where the current stack pointer sits and increment the stack pointer to get ready for the next operation
                _writer.WriteLine("@SP");
                _writer.WriteLine("A=M");
                _writer.WriteLine("M=D");
                _writer.WriteLine("@SP");
                _writer.WriteLine("M=M+1");

                _labelCounter++;
            }
            else if (command == "lt")
            {
                // At this point, the stack is directly above the two values that we're potentially concerned about. In this example, it 892 in the 15001 position and 891 in the 15002 position
                // My guess is that were seeing if the first pushed value is less than the second pushed value?

                // So we'll need to pretty much the same thing is eq but the jump will be different depending on the result
                // Get the first number that we'll be comparing the "less than" against
                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M");

                // Get the second number that, if less than, we'll return true result
                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M-D");

                // Now, if D is less than 0, than means we return true
                _writer.WriteLine($"@LT_TRUE_{_labelCounter}");
                _writer.WriteLine("D;JLT");


                _writer.WriteLine("D=0");
                _writer.WriteLine($"@LT_END_{_labelCounter}");
                _writer.WriteLine("0;JMP");

                _writer.WriteLine($"(LT_TRUE_{_labelCounter})");
                _writer.WriteLine("D=-1");

                // At this point we can set the true/false value where the current stack pointer sits and increment the stack pointer to get ready for the next operation
                _writer.WriteLine($"(LT_END_{_labelCounter})");
                _writer.WriteLine("@SP");
                _writer.WriteLine("A=M");
                _writer.WriteLine("M=D");
                _writer.WriteLine("@SP");
                _writer.WriteLine("M=M+1");

                _labelCounter++;
            }
            else if (command == "gt")
            {
                // Had AI write the below assembly for me as I understand the pattern from both eq and ls, which is essentially the same.
                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M");

                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M-D");

                _writer.WriteLine($"@GT_TRUE_{_labelCounter}");
                _writer.WriteLine("D;JGT");

                _writer.WriteLine("D=0");
                _writer.WriteLine($"@GT_END_{_labelCounter}");
                _writer.WriteLine("0;JMP");

                _writer.WriteLine($"(GT_TRUE_{_labelCounter})");
                _writer.WriteLine("D=-1");

                _writer.WriteLine($"(GT_END_{_labelCounter})");
                _writer.WriteLine("@SP");
                _writer.WriteLine("A=M");
                _writer.WriteLine("M=D");
                _writer.WriteLine("@SP");
                _writer.WriteLine("M=M+1");

                _labelCounter++;
            }

            else if (command == "and")
            {
                // So we likely have the same popping pattern as the conditionals (eq, gt, lt), and there should actually be no jumping logic at all, making this implementation very easy
                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M");

                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M&D");

                // Then we just write D directly to the currently memory address pointer for the stack and increment the stack
                _writer.WriteLine("@SP");
                _writer.WriteLine("A=M");
                _writer.WriteLine("M=D");
                _writer.WriteLine("@SP");
                _writer.WriteLine("M=M+1");
            }   
            else if (command == "or")
            {
                // Had AI write this or as it is basically the same as the and
                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M");

                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M|D");

                _writer.WriteLine("@SP");
                _writer.WriteLine("A=M");
                _writer.WriteLine("M=D");
                _writer.WriteLine("@SP");
                _writer.WriteLine("M=M+1");
            }

            else if (command == "not")
            {
                _writer.WriteLine("@SP");
                _writer.WriteLine("AM=M-1");
                _writer.WriteLine("D=M");
                _writer.WriteLine("@SP");
                _writer.WriteLine("A=M");
                _writer.WriteLine("M=!D");
                _writer.WriteLine("@SP");
                _writer.WriteLine("M=M+1");
            }
        }



        // Write Push Pop - this writes the assembly to keep track of a stack pointer and pushes and pops values in and out of memory
        public void WritePushPop(CommandType type, string segment, int index)
        {
            if (type == CommandType.C_PUSH)
            {
                if (segment == "constant")
                {
                    _writer.WriteLine($"@{index}");
                    _writer.WriteLine("D=A");

                    // Push D onto the stack and increment SP
                    _writer.WriteLine("@SP");
                    _writer.WriteLine("A=M");
                    _writer.WriteLine("M=D");
                    _writer.WriteLine("@SP");
                    _writer.WriteLine("M=M+1");
                }
                else if (segment == "local" || segment == "argument" || segment == "this" || segment == "that")
                {
                    // See in this block, index holds true to it's name. In the above constant block, it's a little confusing and might be better named as "value". Oh, well. 
                    string baseSymbol = segment switch
                    {
                        "local" => "LCL",
                        "argument" => "ARG",
                        "this" => "THIS",
                        "that" => "THAT",
                        _ => throw new ArgumentException($"Invalid segment: {segment}")
                    };

                    _writer.WriteLine($"@{baseSymbol}");
                    // Now I'm thinking we need to go get the value associated with the current index of the segment
                    // Then, we need to modify the pointer of the segment of interest after popping the value off
                    // The above statement isn't true. We don't modify the segment pointers - those stay anchored. 
                    // So, index was confusing to me. The reason it's confusing is because the symbol table to keep track or which index corresponds to each segment value happens in the compiler projects.
                    // For now, we'll treat the use of index as a black box. 

                    // So, let's go get the value at index n at the baseSymbol segment
                    //_writer.WriteLine($"A=M+{index}");
                    // The above will not work because the alu can only to math on registers or will constants -1,0, and 1. We can't load arbitrary numbers like those that come from the index value.

                    // Now we need to save the A regsiter + the index value into D so we can get the exact memory address we need to make a push
                    //_writer.WriteLine($"D=A + {index}");
                    // Wait, the above line won't work because A would still just be the memory address where the segement symbol lives, not the actual value.
                    _writer.WriteLine("D=M");
                    //_writer.WriteLine($"D= D + {index}");
                    // The above won't work because literal numbers besides 1's and 0's aren't allowed inside assembly instructions
                    // So, we'll have to put the value of index into A and then add A and D together back into D
                    _writer.WriteLine($"@{index}");
                    _writer.WriteLine("D=D+A");
                    _writer.WriteLine("A=D");
                    _writer.WriteLine("D=M");


                    // At this point, the logic for the above C_PUSH when the segement is a constant holds true for everything else. The only thing that changes is the initial A register value
                    _writer.WriteLine("@SP");
                    _writer.WriteLine("A=M");
                    _writer.WriteLine("M=D");
                    _writer.WriteLine("@SP");
                    _writer.WriteLine("M=M+1");


                }
                else if (segment == "temp" || segment == "pointer")
                {
                    // We know that temp and pointer have designated memory blocks. I guess the others do too, but these are in the first few memory address/registers available.
                    // The only difference in this conditional block is that we don't have to dereference the memory address for the segments.
                    // We already know where temp and pointers start, so we can add the index in C# and then just put that address directly into the A register.
                    int baseAddress = segment == "temp" ? 5 : 3;
                    string targetAddress = (baseAddress + index).ToString();

                    _writer.WriteLine($"@{targetAddress}");

                    // At this point we can just copy what we used in previous conditionals to put the value into the stack
                    //_writer.WriteLine("D=A");
                    // The above is not right because we have already dereferenced the memory address in C#, so we can pass M directly into D
                    _writer.WriteLine("D=M");

                    // Push D onto the stack and increment SP
                    _writer.WriteLine("@SP");
                    _writer.WriteLine("A=M");
                    _writer.WriteLine("M=D");
                    _writer.WriteLine("@SP");
                    _writer.WriteLine("M=M+1");


                }
                else if (segment == "static")
                {
                    // So, we know that our assembler that we built in chapter 6 will take care of unknown symbol labels.
                    // So, we don't have to have an index involved here. The assembler will take the symbol automatically
                    // However, we need to create a good naming convention for this symbol

                    string symbolName = $"@{_fileName.ToUpper()}_{index.ToString()}";
                    _writer.WriteLine(symbolName);
                    _writer.WriteLine("D=M"); // We don't have to deference in this case. The assembler knows exactly where the memory locations for these static variables are. 


                    // Push D onto the stack and increment SP
                    _writer.WriteLine("@SP");
                    _writer.WriteLine("A=M");
                    _writer.WriteLine("M=D");
                    _writer.WriteLine("@SP");
                    _writer.WriteLine("M=M+1");
                }
            }
            else if (type == CommandType.C_POP)
            {
                // I guessed that we'd still need a constant block here, but we actually don't.
                // However, this is impossible because constants have no memory addresses. - they are hardcoded into the assembly.


                // Now, we are basically doing the reverse of the push.
                // Instead of pulling out of the memory segments, we pull from the stack, add to the memory segment, and decrement the stack pointer. 

                if (segment == "local" || segment == "argument" || segment == "this" || segment == "that")
                {

                    string baseSymbol = segment switch
                    {
                        "local" => "LCL",
                        "argument" => "ARG",
                        "this" => "THIS",
                        "that" => "THAT",
                        _ => throw new ArgumentException($"Invalid segment: {segment}")
                    };

                    // At this point we have the value that we want to pop off the stack and put into the memory segement in the D register
                    // So now all we do is calculate the memory segment location where we'd like to write to
                    // So, this seems to be a little bit trickier than I expected due to a hardware bottleneck
                    // This is where we'll need to rely on the RAM addresses 13-15 whos purpose is a scratchpad for the VM translator.

                    // So, I'm thinking we can save the value of SP into R13

                    //_writer.WriteLine("@SP"); // This won't work because the top value of the SP is one address below where the SP address pointer is pointing
                    // Actually, it will work, we can just subtract 1 from the code below, so I'll read what I originally had.
                    _writer.WriteLine("@SP");
                    _writer.WriteLine("AM=M-1");
                    _writer.WriteLine("D=M");
                    // Save D into R13, so we'd have to go:
                    _writer.WriteLine("@R13"); // The assembly knows exactly where this is
                    _writer.WriteLine("M=D");


                    // Now we can go get the memory segment were interested in and overwrite the D value
                    _writer.WriteLine($"@{baseSymbol}");
                    _writer.WriteLine("D=M");
                    _writer.WriteLine($"@{index}");
                    _writer.WriteLine("D=D+A"); // D holds the value of the memory address of the segment we want to pop the stack value onto

                    _writer.WriteLine("@R14");
                    _writer.WriteLine("M=D"); // So R14 memory location is going to hold the address where we want to pop the value onto




                    // Now we go get R13 to put on the address that's currently sitting at D
                    _writer.WriteLine("@R13");
                    _writer.WriteLine("D=M"); // D now holds the stack value to be pushed into the segment

                    //_writer.WriteLine("@R14"); // This maps directly to a value, which in our case is the address

                    //_writer.WriteLine("M=D"); // We can now pass the stack value into the memory address for the segement

                    // The above two lines are technically wrong. We need an A=M between the two so we set a to the real memory address instead of the memory address that @R14 maps to.
                    _writer.WriteLine("@R14"); // This maps directly to a value, which in our case is the address
                    _writer.WriteLine("A=M");
                    _writer.WriteLine("M=D"); // We can now pass the stack value into the memory address for the segement


                    // Do we still need to decrement the stack pointer, I'm guessing we do.

                }
                else if (segment == "temp" || segment == "pointer")
                {
                    // Used AI to implement this as I already understand the pattern from the above pop conditional branch and from the push logic on the same segments
                    int baseAddress = (segment == "temp") ? 5 : 3;
                    int targetAddress = baseAddress + index;

                    // 1. Decrement SP and pop the top value from the stack into D
                    _writer.WriteLine("@SP");
                    _writer.WriteLine("AM=M-1");
                    _writer.WriteLine("D=M");

                    // 2. Point directly to the fixed RAM address and write D to it
                    _writer.WriteLine($"@{targetAddress}");
                    _writer.WriteLine("M=D");
                }

                else if (segment == "static")
                {
                    // AI-generated implementation following the established static naming and direct-pop pattern
                    _writer.WriteLine("@SP");
                    _writer.WriteLine("AM=M-1");
                    _writer.WriteLine("D=M");

                    string symbolName = $"@{_fileName.ToUpper()}_{index}";
                    _writer.WriteLine(symbolName);
                    _writer.WriteLine("M=D");
                }

            }
        }

        public void WriteInit()
        {
            // This method does something with bootstrap
            // The first vm function that should start executing is Sys.init
            // In Chapter 5 we build the hardware so that when the computer boots up, the first thing is runs is the instruction sitting at ROM[0].


            // We need the initialize the SP to 256
            // We need to call the Sys.init function which I guess is already defined by the OS in this architecture.

            // Set SP to 256
            _writer.WriteLine("@256");
            _writer.WriteLine("D=A");
            _writer.WriteLine("@SP");
            _writer.WriteLine("M=D");

            WriteCall("Sys.init", 0);
        }

        public void WriteLabel(string label)
        {
            _writer.WriteLine($"({label})");
        }


        public void WriteIf(string label)
        {
            // Important to note that "if goto" always run against 0
            // If equals 0
            // I feel like there needs to be some type of jump in the following assembly
            // _writer.WriteLine($"{label}");
            // The above line doesn't need to be there right now. Maybe later down in the assembly within this method.


            // So, we need to get the value off the stack to test it need to get the label address so we know where to go
            // This is because the value that influences are jumping/looping will literally be on top of the stack
            _writer.WriteLine("@SP");
            _writer.WriteLine("AM=M-1");
            _writer.WriteLine("D=M"); // The value that were comparing is now stored in D.

            // Now we need to see if that value equals 0 and then push either -1, true, or 0, false on top of the stack. Wait, maybe it doesn't even need to go back on the stack
            // _writer.WriteLine("@0"); // We'll just load a constant 0
            // Then we can subtract A from D and see what the result is
            //_writer.WriteLine("D=D-A");

            // The above lines @0 and D=D-A are unnessessary. Reason?
            // The lines are redundant because the calculation of whether of not the arithmetic and boolean expression on two values has already been pushed onto the stack before this write if method
            // The math is already done!

            _writer.WriteLine($"@{label}"); // The assembler resolves this to the appropriate ROM address
            // _writer.WriteLine("D;JGT"); // We jump back up to the start of the loop if D is greater than 0
            _writer.WriteLine("D;JNE"); 

            // When asking AI to review my code, I was worried that I would have to update various memory address, but that's not the case.
            // We just pop the topmost value off the stack and decide if we should jump or not, that's it. 
        }


        public void WriteGoto(string label)
        {
            // Important to note that if goto always run against 0
            // We are writing the assembly needed to go to a instruction memory location, that's it. The "if-goto" is handled by the WriteIf method
            // This WriteGoto method handles situations where we need to jump or go to unconditionally.

            _writer.WriteLine($"@{label}");
            _writer.WriteLine("0;JMP");
        }

        

        public void WriteCall(string functionName, int numberOfArgs)
        {
            // push return -address // (Using the label declared below)
            // Not really sure how this works but we'll write the code for it
            string returnLabel = $"{functionName}$ret.{_labelCounter++}";
            _writer.WriteLine($"@{returnLabel}");
            _writer.WriteLine("D=A");
            _writer.WriteLine("@SP");
            _writer.WriteLine("A=M");
            _writer.WriteLine("M=D");
            _writer.WriteLine("@SP");
            _writer.WriteLine("M=M+1");


            // push LCL // Save LCL of the calling function
            _writer.WriteLine("@LCL");
            _writer.WriteLine("D=M");
            _writer.WriteLine("@SP");
            _writer.WriteLine("A=M");
            _writer.WriteLine("M=D");
            _writer.WriteLine("@SP");
            _writer.WriteLine("M=M+1");

            // push ARG // Save ARG of the calling function
            _writer.WriteLine("@ARG");
            _writer.WriteLine("D=M");
            _writer.WriteLine("@SP");
            _writer.WriteLine("A=M");
            _writer.WriteLine("M=D");
            _writer.WriteLine("@SP");
            _writer.WriteLine("M=M+1");

            // push THIS // Save THIS of the calling function
            _writer.WriteLine("@THIS");
            _writer.WriteLine("D=M");
            _writer.WriteLine("@SP");
            _writer.WriteLine("A=M");
            _writer.WriteLine("M=D");
            _writer.WriteLine("@SP");
            _writer.WriteLine("M=M+1");



            // push THAT // Save THAT of the calling function
            _writer.WriteLine("@THAT");
            _writer.WriteLine("D=M");
            _writer.WriteLine("@SP");
            _writer.WriteLine("A=M");
            _writer.WriteLine("M=D");
            _writer.WriteLine("@SP");
            _writer.WriteLine("M=M+1");


            // ARG = SP - n - 5 // Reposition ARG (n is number of args.)
            _writer.WriteLine("@ARG");

            // The value of ARG at this point, M, needs to be stored somewhere. I'll put it in R13 general purpose register
            _writer.WriteLine("D=M");
            _writer.WriteLine("@R13");
            _writer.WriteLine("M=D");

            // Now I can make the SP - n - 5 calculation
            _writer.WriteLine("@SP");
            _writer.WriteLine("D=M");
            _writer.WriteLine($"@{numberOfArgs}");
            _writer.WriteLine("D=D-A");
            _writer.WriteLine("@5");
            _writer.WriteLine("D=D-A");

            // Now that we have the value that we want to save on ARG, we'll bring back ARG
            _writer.WriteLine("@ARG");
            _writer.WriteLine("M=D");


            // LCL = SP // Reposition LCL
            _writer.WriteLine("@SP");
            _writer.WriteLine("D=M");
            _writer.WriteLine("@LCL");
            _writer.WriteLine("M=D");



            // goto f // Transfer control
            // I'm assuming that this assembly will require the use of the "functionName" param
            _writer.WriteLine($"@{functionName}");
            _writer.WriteLine("0;JMP");


            // (return -address) // Declare a label for the return-address
            // So we are emitting a return label so we can return to the ROM instruction that the caller left off with.
            _writer.WriteLine($"({returnLabel})");
        }

        public void WriteReturn()
        {
            // First we need to pass the LCL memory address into the FRAME temporary variable
            // The purpose of this is basically to create a copy of LCL because LCL will get overwritten at the end of "WriteReturn's" implementation.
            // For that reason, we need a stable base where LCL was so we can rereference the caller's pointers (ARG, THIS, THAT, LCL)
            _writer.WriteLine("@LCL");
            //_writer.WriteLine("D=A");
            // The above code isn't right because LCL points to a memory address. We don't want the memory address where the pointer sits, we want the pointer itself.
            _writer.WriteLine("D=M");
            _writer.WriteLine("@R13");
            //_writer.WriteLine("A=M");
            // We don't need A=M because we don't want to store the value in the address that R13 currently points to. Instead, we want to store the LCL address directly inside of @R13.
            _writer.WriteLine("M=D");


            // Now we need to dereference FRAME - 5 and put that sum into a temporary variables called RET
            // We know FRAME currently sits at R13
            // We can probably just use the LCL value which already sits in D
            _writer.WriteLine("@5");
            _writer.WriteLine("D=D-A");
            _writer.WriteLine("A=D");
            _writer.WriteLine("D=M");
            _writer.WriteLine("@R14");
            _writer.WriteLine("M=D");

            // So now RET is stored in R14, which maps directly into R14
            // We need RET so we can write the assembly which tells the program which address to go back into
            // The RET value is the address of the function immediately following the called function that was called in the parent function.

            // Now were onto *ARG = pop(). 
            // I had this thought, but it's wrong: Ok, so it seems that ARG is being used not only for the callers arguments but also for the return values of the called function because conceptually those can be viewed as arguments even though they weren't technically passed in?
            // I'm really not sure what the purpose of *ARG = pop() is right now, but it seems to be to the ARG memory segement can hold the return value that we want to make available back up in the caller

            _writer.WriteLine("@SP");
            _writer.WriteLine("AM=M-1");
            _writer.WriteLine("D=M");
            // The dereferenced value at the stack pointer is now in D.
            // Let's go ahead and put that into the dereferenced ARG
            _writer.WriteLine("@ARG");
            _writer.WriteLine("A=M");
            _writer.WriteLine("M=D");


            // Now we need to reallocate the position of the SP
            // I'm not exactly sure why we do this, but I'm going to go ahead and code it just to get my hands dirty.
            _writer.WriteLine("@ARG");
            _writer.WriteLine("D=M+1");
            _writer.WriteLine("@SP");
            _writer.WriteLine("M=D");

            // Now we need to restore the various pointers that came from the caller including THIS, THAT, ARG, and LCL. 
            // We do this so the caller can have it's pointers back
            // The temp value of FRAME is currently sitting in R13, so we just need to dereference the value sitting there
            _writer.WriteLine("@R13");
            _writer.WriteLine("AM=M-1");
            _writer.WriteLine("D=M");
            _writer.WriteLine("@THAT");
            _writer.WriteLine("M=D");

            // Had AI write the rest of this for me as I understand the pattern from above: 
            _writer.WriteLine("@R13");
            _writer.WriteLine("AM=M-1");
            _writer.WriteLine("D=M");
            _writer.WriteLine("@THIS");
            _writer.WriteLine("M=D");

            _writer.WriteLine("@R13");
            _writer.WriteLine("AM=M-1");
            _writer.WriteLine("D=M");
            _writer.WriteLine("@ARG");
            _writer.WriteLine("M=D");

            _writer.WriteLine("@R13");
            _writer.WriteLine("AM=M-1");
            _writer.WriteLine("D=M");
            _writer.WriteLine("@LCL");
            _writer.WriteLine("M=D");

            _writer.WriteLine("@R14");
            _writer.WriteLine("A=M");
            _writer.WriteLine("0;JMP");


        }

        public void WriteFunction(string functionName, int numberOfLocals)
        {
            // So, we'll start here and write some assembly

            // First thing we need to do is get the SP and then put the functionName on to the stack.
            // Are this and that involved here? I don't think so or else they would've been in the .vm code

            //_writer.WriteLine("@SP");
            // The above line is not the very first line in this function


            // I don't think we need to go down one from the SP. I think we can write the function name directly where the stack currently is
            //_writer.WriteLine($"@{functionName}");
            // The above line is not the correct line. We don't need @ because we're not defining an address, but rather a label!
            //_writer.WriteLine($"{functionName.ToUpperInvariant()}");
            // Even still, the above line is incorrect because we need to declare labels with parenthesis AND labels do not have to be capitalized.
            _writer.WriteLine($"({functionName})");

            // I'm thinking the number value after the function name is for the arguments because pushing local 0 and local 1 is pushing the current local values that were from the calling method. 
            // Is the above statement correct? No. The number after the function name is for the local variables. 

            // Based on the book, all we have to do is write the function label, which we've already done, and create a for loop that initialized each local variable to 0

            // Put number of locals in A register so we can move it to D 
            _writer.WriteLine($"@{numberOfLocals}");
            _writer.WriteLine("D=A");

            // I didn't have the below code previously, but AI caught it and recommended it to me, which makes sense
            // We need to automatically jump to the end of the numberOfLocals is 0, otherwise without the below code it would run once and update things unnecessarily.
            _writer.WriteLine($"@{functionName}$END");
            _writer.WriteLine("D;JEQ");

            // Going to store the local count in R13
            _writer.WriteLine("@R13");
            _writer.WriteLine("M=D");

            // Now that we can keep track of the locals count, we can start pushing onto the stack.
            // We can define a loop label to jump back to for iteration purposes.
            //_writer.WriteLine("(LOOP)"); 
            // The above line isn't right. We need to pair the function name with the LOOP so the symbol key is unique across all programs.
            _writer.WriteLine($"({functionName}$LOOP)");

            // Now we'll start pushing the local variables onto the stack.
            // We can start using D again to put the value of 0, which will be the value of the function's local variables at the start. 
            _writer.WriteLine("@0");
            _writer.WriteLine("D=A");
            _writer.WriteLine("@SP"); // We can place values into SP right now and then increment SP value
            // I did not previously have the below line, but AI pointed out that I need it, which makes sense at the value at SP is just a pointer.
            _writer.WriteLine("A=M"); // Now the memory address for SP is dereferenced.
            _writer.WriteLine("M=D");

            // Now we can increment the stack pointer
            _writer.WriteLine("@SP");
            _writer.WriteLine("M=M+1"); // I don't think this is correct. I switched it from A=A+1 to what it is now. I think it's correct now. 

            // After incrementing the stack pointer we can reduce the counter in R13 and check if we've added all the locals to the stack by checking against whether the value is greater than 0.
            _writer.WriteLine("@R13");
            _writer.WriteLine("D=M");
            _writer.WriteLine("MD=D-1"); // We also need to update the value sitting in R13. Including the M in here will do this for us. 

            _writer.WriteLine($"@{functionName}$LOOP");
            _writer.WriteLine("D;JGT"); // Greater than 0 

            _writer.WriteLine($"({functionName}$END)");

            // If D isn't greater than 0, we proceed with the program flow.
            // I'm not sure how the functionName label we created will be used.

        }
    }
}
