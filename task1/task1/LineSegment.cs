using System;

namespace task1
{
    public class LineSegment
    {
        private double _x;
        private double _y;

        public LineSegment()
        {
            _x = 0;
            _y = 0;
        }

        public LineSegment(double x, double y)
        {
            if (x > y)
            {
                throw new ArgumentException("Начало отрезка не может быть больше конца.");
            }
            this._x = x;
            this._y = y;
        }

        public double X
        {
            get
            {
                return this._x;
            }
            set
            {
                if (value > _y)
                {
                    throw new ArgumentOutOfRangeException("Начало отрезка не может быть больше конца.");
                }
                this._x = value;
            }
        }

        public double Y
        {
            get
            {
                return this._y;
            }
            set
            {
                if (value < _x)
                {
                    throw new ArgumentOutOfRangeException("Конец отрезка не может быть меньше начала.");
                }
                this._y = value;
            }
        }

        public bool Contains(double number)
        {
            return number >= _x && number <= _y;
        }

        public static double operator !(LineSegment AB)
        {
            return AB._y - AB._x;
        }

        public static LineSegment operator ++(LineSegment AB)
        {
            return new LineSegment(AB._x + 1, AB._y + 1);
        }

        public static explicit operator int(LineSegment AB)
        {
            return (int)AB._x;
        }

        public static implicit operator double(LineSegment AB)
        {
            return AB._y;
        }

        public static LineSegment operator +(LineSegment AB, int d)
        {
            return new LineSegment(AB._x + d, AB._y + d);
        }
        public static LineSegment operator +(int d, LineSegment AB)
        {
            return AB + d;
        }

        public static bool operator <(LineSegment AB, int number)
        {
            return AB.Contains(number);
        }

        public static bool operator >(LineSegment AB, int number)
        {
            return !(AB < number);
        }

        public override string ToString()
        {
            string message = "Координаты начала отрезка: " + _x
                + ", координаты конца отрезка: " + _y;
            return message;
        }
    }
}