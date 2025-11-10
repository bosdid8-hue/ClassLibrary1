using ClassLibrary1;

var m1 = new Matrix(new int[,] { { 1, 2 }, { 3, 4 } });
var m2 = new Matrix(2, 2);
m2.Set(0, 0, 5);
m2.Set(0, 1, 6);
m2.Set(1, 0, 7);
m2.Set(1, 1, 8);

var sum = m1 + m2;
Console.WriteLine(sum);


Console.WriteLine($"Sum: {m1.Sum}, Avg: {m1.Aver:F2}");