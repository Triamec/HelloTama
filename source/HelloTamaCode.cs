using Triamec.Tam.Runtime.Layout20; // used for register access
using Triamec.Tam.Runtime.V6;       // used for interpretation of Tama attributes

/*
 *  For debugging / maintenance purposes, you may want to include this source file into the generated Tama program as a
 *  minimal form of backup. This can be done by adding/changing the following line in the .csproj file of this project:
 *      <TamacIncludeIntellectualProperty>true</TamacIncludeIntellectualProperty>
 */

[Tama]                              // attribute to indicate the starting point for the Tama compiler
partial class HelloTama             // name of the tama program
{
    /// <summary>
    /// Example flag contributing to the global state of the program.
    /// </summary>
    public static bool Flag { private get; set; }

    /// <summary>
    /// The sole entry point of this program.
    /// </summary>
    /// <remarks>
    /// The name is not relevant to the Tama stack.
    /// </remarks>    
    [TamaTask]                      // attribute to indicate a task entry point
    static void MainIso() {
        Flag = !Flag;
    }
}
