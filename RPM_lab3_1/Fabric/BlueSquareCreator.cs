using RPM_lab3_1.Figure;
using System;
using System.Windows.Media;

namespace RPM_lab3_1.Fabric
{
    public class BlueSquareCreator : SquareCreator
    {
        public override Square CreateSquare() => new Square { Color = Colors.Blue };
    }
}
