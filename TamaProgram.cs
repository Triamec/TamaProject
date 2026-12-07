// The number of these two directives must match the device's Tama runtime version and Register Layout ID,
// respectively.
using Triamec.Tam.Runtime.V6;
using Triamec.Tam.Runtime.Layout20;

using static State;
using static Direction;

// Define constants for enhanced readability.
enum State {
    Pause,
    Flip
}

enum Direction {
    Positive,
    Negative,
}

// The class name (as well as the project name and the namespace) contributes to the file name of the produced Tama
// program. This file is located in the bin\Debug or bin\Release subfolders and will commonly be copied into the
// Tama directory of the default workspace, too.
[Tama]
partial class TamaProgram {
    const int F0 = 0;
    const int F1 = 1;

    // Static fields are zero-initialized when the Tama program is (re)loaded.

    static int _previousLimit = F0;
    public static int Limit { get; private set; } = F1;
    public static int Counter { get; private set; }
    public static State State { get; private set; }
    public static Direction Direction { get; set; }

    // Choose how to run the program. Additional tasks can be specified in this same program.
    /// <summary>
    /// Template sequence showing the picture of how a task is structured.
    /// </summary>
    [TamaTask(TaskScheduler.Isochronous)]
    static void Main() {
        while (!Program.Main.StopRequested) {
            State = Pause;

            for (Counter = 0; (Counter < Limit) && !Program.Main.StopRequested; Counter++) {

                // Take care with loops in the isochronous scheduler. Computing time is limited.
                // Yield postpones computation to the next cycle.
                Thread.Yield();
            }
            State = Flip;
            if (Direction == Positive) {
                (_previousLimit, Limit) = (Limit, Limit + _previousLimit);
            } else {
                (_previousLimit, Limit) = (Limit, Limit - _previousLimit);
            }
            Thread.Yield();
        }
    }
}
