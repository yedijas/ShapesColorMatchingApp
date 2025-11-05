using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MatchingApp
{
    /// <summary>
    /// Class to crate a list of points for a polygon with a given number of sides within a container of given width and height.
    /// </summary>
    internal class PolygonPointsMaker
    {
        public int NumberOfSides { get; set; }
        public int ContainerWidth { get; set; }
        public int ContainerHeight { get; set; }
        public List<Point> PolygonPoints { get; set; }
        public PolygonPointsMaker(int numberOfSides, int containerWidth, int containerHeight)
        {
            NumberOfSides = numberOfSides;
            ContainerWidth = containerWidth;
            ContainerHeight = containerHeight;
            CalculatePolygonPoints();
        }
        public void SetupPointParameters(int numberOfSides, int containerWidth, int containerHeight)
        {
            NumberOfSides = numberOfSides;
            ContainerWidth = containerWidth;
            ContainerHeight = containerHeight;
            CalculatePolygonPoints();
        }
        public void CalculatePolygonPoints()
        {
            List<Point> points = new List<Point>();
            float centerX = ContainerWidth / 2f;
            float centerY = ContainerHeight / 2f;
            float radius = Math.Min(ContainerWidth, ContainerHeight) / 2f * 0.8f; // 80% of half the smaller dimension
            for (int i = 0; i < NumberOfSides; i++)
            {
                float angle = 2 * (float)Math.PI / NumberOfSides * i - (float)Math.PI / 2; // Start from the top
                float x = centerX + radius * (float)Math.Cos(angle);
                float y = centerY + radius * (float)Math.Sin(angle);
                points.Add(new Point((int)x, (int)y));
            }
            PolygonPoints =  points;
        }
    }
}
