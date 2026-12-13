using System;
using System.Collections.Generic;
using System.Text;

namespace VirtualMachine_Full
{
    public class Parser
    {
        private readonly string[] _lines;
        private int _currentLineIndex = 0;
        private string[] _currentCommandParts = Array.Empty<string>();

        public Parser(string filePath)
        {
            // Read lines, strip whitespace, remove comments, and ignore empty lines
            _lines = File.ReadLines(filePath)
                .Select(line => line.Split("//")[0].Trim()) // Remove comments and trim
                .Where(line => !string.IsNullOrWhiteSpace(line)) // Skip empty lines
                .ToArray();
        }

        public bool HasMoreCommands()
        {
            return _currentLineIndex < _lines.Length;
        }

        public void Advance()
        {

            // Split the command by whitespace to separate the parts
            _currentCommandParts = _lines[_currentLineIndex]
                .Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            _currentLineIndex++;
        }

        public CommandType GetCommandType()
        {
            string baseCommand = _currentCommandParts[0];

            // List of all arithmetic operations in Chapter 7
            string[] arithmeticCommands = { "add", "sub", "neg", "eq", "gt", "lt", "and", "or", "not" };

            if (arithmeticCommands.Contains(baseCommand))
                return CommandType.C_ARITHMETIC;

            return baseCommand switch
            {
                "push" => CommandType.C_PUSH,
                "pop" => CommandType.C_POP,
                "function" => CommandType.C_FUNCTION,
                "goto" => CommandType.C_GOTO,
                "return" => CommandType.C_RETURN,
                "label" => CommandType.C_LABEL,
                "call" => CommandType.C_CALL,
                "if-goto" => CommandType.C_IF,
                // We will add the Chapter 8 commands here later!
                _ => throw new InvalidOperationException($"Unknown command: {baseCommand}")
            };
        }

        public string Arg1()
        {
            // If it's arithmetic, the command itself (like "add") is treated as Arg1
            if (GetCommandType() == CommandType.C_ARITHMETIC)
            {
                return _currentCommandParts[0];
            }
            return _currentCommandParts[1];
        }

        public int Arg2()
        {
            // Only call this for Push, Pop, Function, or Call
            return int.Parse(_currentCommandParts[2]);
        }
    }
}
