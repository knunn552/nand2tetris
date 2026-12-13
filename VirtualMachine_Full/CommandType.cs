using System;
using System.Collections.Generic;
using System.Text;

namespace VirtualMachine_Full
{
    public enum CommandType
    {
        C_ARITHMETIC,
        C_PUSH,
        C_POP,
        C_LABEL,   // Used in Chapter 8
        C_GOTO,    // Used in Chapter 8
        C_IF,      // Used in Chapter 8
        C_FUNCTION,// Used in Chapter 8
        C_RETURN,  // Used in Chapter 8
        C_CALL     // Used in Chapter 8
    }
}
