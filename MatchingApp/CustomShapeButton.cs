using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MatchingApp
{
    /// <summary>
    /// special class to handle the drawing of custom shapes
    /// </summary>
    internal class CustomShapeButton : Button
    {
        // holds the details of the custom shape button in separate class to keep things organized
        public CustomShapeButtonDetails Details { get; set; }
        // index to easily identify the button
        public int Index { get; set; }

        public CustomShapeButton(int numberOfSides, Color fillColor, Color borderColor, int index)
        {
            Details = new CustomShapeButtonDetails(numberOfSides, fillColor, borderColor);
            Index = index;
        }

        public Action<PaintEventArgs> DoPaint { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (DoPaint != null) { DoPaint(e); }
        }
    }

    /// <summary>
    /// special class to hold ONLY the details of the custom shape button
    /// </summary>
    internal class CustomShapeButtonDetails
    {
        public CustomShapeButtonDetails(int numberOfSides, Color fillColor, Color borderColor)
        {
            NumberOfSides = numberOfSides;
            FillColors = fillColor;
            BorderColors = borderColor;
        }

        public int NumberOfSides { get; set; }
        public Color FillColors { get; set; }
        public Color BorderColors { get; set; }
    }
}
