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
    public static int Count { get; private set; }   // Read only variable
    public static bool ResetCounter;                // Flag to reset the counter


    [TamaTask]                      // attribute to indicate a task entry point
    static void MyMain() 
    {
        while (!Program.MyMain.StopRequested) 
        {
            Count = Count + 1;
            if (ResetCounter) {
                Count = 0;
                ResetCounter = false;
            }
            Thread.Yield();
        }
    }
}
