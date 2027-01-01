int value = 0;

var lambda = (int a, int b, int c, int d, int e, int f, int g, int h, int i,
    int j, int k, int l, int m, int n, int o, int p, int q) =>
{
    value = 1;
};

lambda(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
Console.WriteLine(value);
