using System;
using System.Linq;

namespace ClassLibrary1
{
    public class Matrix
    {
        private int[,] _data;

      
        public Matrix(int[,] source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            Height = source.GetLength(0);
            Width = source.GetLength(1);

            if (Height == 0 || Width == 0)
                throw new ArgumentException("Matrix dimensions must be positive.", nameof(source));

            _data = new int[Height, Width];
            for (int i = 0; i < Height; i++)
                for (int j = 0; j < Width; j++)
                    _data[i, j] = source[i, j];
        }

        
        public Matrix(int n, int m)
        {
            if (n <= 0)
                throw new ArgumentOutOfRangeException(nameof(n), "Number of rows must be positive.");
            if (m <= 0)
                throw new ArgumentOutOfRangeException(nameof(m), "Number of columns must be positive.");

            Height = n;
            Width = m;
            _data = new int[n, m];
        }

        
        public Matrix()
        {
            Height = 1;
            Width = 1;
            _data = new int[1, 1];
        }

       
        public int Length => Height * Width;

        public int Height { get; private set; }

        public int Width { get; private set; }

        public int Min
        {
            get
            {
                if (Length == 0) throw new InvalidOperationException("Matrix is empty.");
                int min = _data[0, 0];
                for (int i = 0; i < Height; i++)
                    for (int j = 0; j < Width; j++)
                        if (_data[i, j] < min) min = _data[i, j];
                return min;
            }
        }

        public int Max
        {
            get
            {
                if (Length == 0) throw new InvalidOperationException("Matrix is empty.");
                int max = _data[0, 0];
                for (int i = 0; i < Height; i++)
                    for (int j = 0; j < Width; j++)
                        if (_data[i, j] > max) max = _data[i, j];
                return max;
            }
        }

        public int Sum
        {
            get
            {
                int sum = 0;
                for (int i = 0; i < Height; i++)
                    for (int j = 0; j < Width; j++)
                        sum += _data[i, j];
                return sum;
            }
        }

        public double Aver => Length == 0 ? 0 : (double)Sum / Length;

        
        public int Get(int i, int j)
        {
            if (i < 0 || i >= Height)
                throw new IndexOutOfRangeException($"Row index {i} is out of range [0, {Height - 1}].");
            if (j < 0 || j >= Width)
                throw new IndexOutOfRangeException($"Column index {j} is out of range [0, {Width - 1}].");
            return _data[i, j];
        }

        public void Set(int i, int j, int value)
        {
            if (i < 0 || i >= Height)
                throw new IndexOutOfRangeException($"Row index {i} is out of range [0, {Height - 1}].");
            if (j < 0 || j >= Width)
                throw new IndexOutOfRangeException($"Column index {j} is out of range [0, {Width - 1}].");
            _data[i, j] = value;
        }

        public int[] RowSums()
        {
            var sums = new int[Height];
            for (int i = 0; i < Height; i++)
            {
                int sum = 0;
                for (int j = 0; j < Width; j++)
                    sum += _data[i, j];
                sums[i] = sum;
            }
            return sums;
        }

        public int[] ColumnSums()
        {
            var sums = new int[Width];
            for (int j = 0; j < Width; j++)
            {
                int sum = 0;
                for (int i = 0; i < Height; i++)
                    sum += _data[i, j];
                sums[j] = sum;
            }
            return sums;
        }

 
        public static Matrix operator +(Matrix a, Matrix b)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            if (b == null) throw new ArgumentNullException(nameof(b));

            if (a.Height != b.Height || a.Width != b.Width)
                throw new ArgumentException("Matrices must have the same dimensions for addition.");

            var result = new Matrix(a.Height, a.Width);
            for (int i = 0; i < a.Height; i++)
                for (int j = 0; j < a.Width; j++)
                    result._data[i, j] = a._data[i, j] + b._data[i, j];

            return result;
        }

        public static Matrix operator -(Matrix a, Matrix b)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            if (b == null) throw new ArgumentNullException(nameof(b));

            if (a.Height != b.Height || a.Width != b.Width)
                throw new ArgumentException("Matrices must have the same dimensions for subtraction.");

            var result = new Matrix(a.Height, a.Width);
            for (int i = 0; i < a.Height; i++)
                for (int j = 0; j < a.Width; j++)
                    result._data[i, j] = a._data[i, j] - b._data[i, j];

            return result;
        }

        public override string ToString()
        {
            if (Height == 0 || Width == 0) return "[empty]";

            var rows = new string[Height];
            for (int i = 0; i < Height; i++)
            {
                var rowValues = new int[Width];
                for (int j = 0; j < Width; j++)
                    rowValues[j] = _data[i, j];
                rows[i] = "[" + string.Join(", ", rowValues) + "]";
            }
            return "[" + string.Join(",\n ", rows) + "]";
        }
    }
}