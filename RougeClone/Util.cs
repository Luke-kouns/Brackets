using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Utility
{
    internal class Util
    {
        /// <param name="num1">The first number</param>
        /// <param name="num2">The second number</param>
        /// <param name="input">The number to check</param>
        /// <param name="inclusive">Include numbers on the border? EX: 4-6, 4 -> true</param>
        /// <returns>True if the input is within the bounds of the two numbers</returns>
        public static bool WithinBounds(double num1, double num2, double input, bool inclusive = true)
        {
            if (inclusive)
            {
                if (input >= Math.Min(num1, num2) && input <= Math.Max(num1, num2)) { return true; }
            }
            else
            {
                if (input > Math.Min(num1, num2) && input < Math.Max(num1, num2)) { return true; }
            }
            return false;
        }

        /// <summary>
        /// A function that creates a list of number in increasing order
        /// </summary>
        /// <param name="max">The maximum number in the list (inclusive)</param>
        /// <param name="min">The minimum number in the list (inclusive)</param>
        /// <returns>A list of sequential integers starting from min and ending at max</returns>
        public static List<int> GenerateSequentialList(int max, int min = 0)
        {
            List<int> result = [];

            for (int i = 0; i <= max; i++)
            {
                result.Add(i);
            }

            return result;
        }

        /// <param name="max">The max amount of the range</param>
        /// <param name="input">The number to be confined</param>
        /// <returns>The input number wrapped so it is within the range given inclusivly (ex: 30 confied within 0 - 20 is 10</returns>
        public static float Confine(float max, float input)
        {
            while (input < 0 || input > max)
            {
                if (input < 0) { input += max; }
                if (input > max) { input -= max; }
            }

            return input;
        }

        public static float ConfineArray(float max, float input)
        {
            float output = input;
            while (output < 0 || output > max)
            {
                if (output < 0) { output += (max + 1); }
                if (output > max) { output -= (max + 1); }
            }

            return output;
        }

        /// <summary>
        /// Reads the next input key and returns it if it is an int
        /// </summary>
        /// <returns>The soonest typed int (or exception)</returns>
        public static int ReadConsoleKeyInt()
        {
            while (true)
            {
                string input = Console.ReadKey().KeyChar.ToString();

                try
                {
                    return int.Parse(input);
                }
                catch
                {
                    continue;
                }
            }
        }
    }

    /// <summary>
    /// A structure for representing rectangles for rooms.
    /// </summary>
    public struct Rect(Vector2 top_left, int width, int height)
    {
        public int width = width;
        public int height = height;

        public Vector2 top_left = top_left;
        public Vector2 bottom_right = top_left + new Vector2(width - 1, height - 1); // Minus one because the first point is included in the width/height. (weird side effect of the square based coords)

        /// <summary>
        /// Moves the location of the rectangle based on the change vector 
        /// </summary>
        public void MoveRect(Vector2 change_vector)
        {
            top_left += change_vector;
            bottom_right += change_vector;
        }

        /// <param name="input"></param>
        /// <returns>True if a point is within a rectangle (Inclusive)</returns>
        public readonly bool IsIntersecting(Vector2 input)
        {
            return Util.WithinBounds(top_left.X, bottom_right.X, input.X) && Util.WithinBounds(top_left.Y, bottom_right.Y, input.Y);
        }

        /* Saving this in case I come back to it 

        /// <param name="caller">The rectangle calling the function, checks if it is within input</param>
        /// <param name="input">The rectangle to check against</param>
        /// <returns>True is the caller rectangle is within or intersects the input rectangle</returns>
        static bool IsWithin(Rect caller, Rect input)
        {
            // counters tracking the number of variables that are within the larger rect
            int withinX = 0;
            int withinY = 0;

            withinX += Util.WithinBounds(caller.top_left.X, caller.bottom_right.X, input.top_left.X) ? 1 : 0;
            withinX += Util.WithinBounds(caller.top_left.X, caller.bottom_right.X, input.bottom_right.X) ? 1 : 0;
            withinY += Util.WithinBounds(caller.top_left.Y, caller.bottom_right.Y, input.top_left.Y) ? 1 : 0;
            withinY += Util.WithinBounds(caller.top_left.Y, caller.bottom_right.Y, input.bottom_right.Y) ? 1 : 0;

            // if at least one x and one y are within the larger rectangle, return true.
            return (withinY > 0 && withinX > 0);
        }
        */

        /// <param name="input">The rectangle to check if the caller rectangle is enclosed by</param>
        /// <param name="inclusive">Include intersections on the border ex: if they both a side at x = 5, it is intersecting there, true by default</param>
        /// <returns>True if the caller rectangle is completely enclosded by the input</returns>
        public readonly bool IsEnclosed(Rect input, bool inclusive = true)
        {
            if (Util.WithinBounds(input.top_left.X, input.bottom_right.X, top_left.X, inclusive) &&
            Util.WithinBounds(input.top_left.X, input.bottom_right.X, bottom_right.X, inclusive) &&
            Util.WithinBounds(input.top_left.Y, input.bottom_right.Y, top_left.Y, inclusive) &&
            Util.WithinBounds(input.top_left.Y, input.bottom_right.Y, bottom_right.Y, inclusive))
            {
                return true;
            }
            return false;
        }

        /// <param name="input">The rectangle to check if the caller rectangle is within or intersecting</param>
        /// <param name="inclusive">Include intersections on the border ex: if they both a side at x = 5, it is intersecting there, true by default</param>
        /// <returns>True if the caller rectangle is within or intersecting the input</returns>
        public readonly bool IsWithin(Rect input, bool inclusive = true)
        {
            // counters tracking the number of variables that are within the larger rect
            int withinX = 0;
            int withinY = 0;

            withinX += Util.WithinBounds(input.top_left.X, input.bottom_right.X, top_left.X, inclusive) ? 1 : 0;
            withinX += Util.WithinBounds(input.top_left.X, input.bottom_right.X, bottom_right.X, inclusive) ? 1 : 0;
            withinY += Util.WithinBounds(input.top_left.Y, input.bottom_right.Y, top_left.Y, inclusive) ? 1 : 0;
            withinY += Util.WithinBounds(input.top_left.Y, input.bottom_right.Y, bottom_right.Y, inclusive) ? 1 : 0;

            // if at least one x and one y are within the larger rectangle, return true.
            return (withinY > 0 && withinX > 0);
        }

        /// <summary>
        /// Checks if an input rectangle intersects or is enveloped by the caller rectangle, 
        /// or if the caller rectangle intersects or is enveloped by the input rectangle.
        /// </summary>
        /// <param name="input">The rectangle that is not the rectangle calling the function</param>
        /// <returns>True if the two rectangles intersect in any way (completely within or intersecting)</returns>
        public readonly bool IsIntersecting(Rect input, bool inclusive = true)
        {
            // Is intersecting needs to check both directions at the same time, to do this we will have
            // two sets of within X and within Y, and combine them at the end

            // counters tracking the number of variables that are within the "larger" rect
            int withinX_one = 0;
            int withinY_one = 0;

            withinX_one += Util.WithinBounds(input.top_left.X, input.bottom_right.X, top_left.X, inclusive) ? 1 : 0;
            withinX_one += Util.WithinBounds(input.top_left.X, input.bottom_right.X, bottom_right.X, inclusive) ? 1 : 0;
            withinY_one += Util.WithinBounds(input.top_left.Y, input.bottom_right.Y, top_left.Y, inclusive) ? 1 : 0;
            withinY_one += Util.WithinBounds(input.top_left.Y, input.bottom_right.Y, bottom_right.Y, inclusive) ? 1 : 0;

            // Does this again but switches the rectangles

            int withinX_two = 0;
            int withinY_two = 0;

            withinX_two += Util.WithinBounds(top_left.X, bottom_right.X, input.top_left.X, inclusive) ? 1 : 0;
            withinX_two += Util.WithinBounds(top_left.X, bottom_right.X, input.bottom_right.X, inclusive) ? 1 : 0;
            withinY_two += Util.WithinBounds(top_left.Y, bottom_right.Y, input.top_left.Y, inclusive) ? 1 : 0;
            withinY_two += Util.WithinBounds(top_left.Y, bottom_right.Y, input.bottom_right.Y, inclusive) ? 1 : 0;

            // If at least one of the X's and one of the Y's is greater than 0, then return true.
            return (withinX_one > 0 || withinX_two > 0) && (withinY_one > 0 || withinY_two > 0);
        }
    }
}
