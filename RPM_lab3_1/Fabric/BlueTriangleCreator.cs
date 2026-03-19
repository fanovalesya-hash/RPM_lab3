using RPM_lab3_1.Figure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;

namespace RPM_lab3_1.Fabric
{
    public class BlueTriangleCreator : TriangleCreator
    {
        public override Triangle CreateTriangle() => new Triangle { Color = Colors.Blue };
    }
}
