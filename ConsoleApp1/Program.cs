// See https://aka.ms/new-console-template for more information

int myvar = 4;
string str2 = "asfjdgaf";
char ch = '5';
float fl = (float)2.5;
double dbl = 2.5;
bool b = false;
if (myvar >= 5 || myvar < 0 && myvar == 4 && str2.Length == 5)
{
    Console.WriteLine("Hello, World1!");
}
else
{
    Console.WriteLine("Hello, World2!");
}

if (myvar >= 5)
{
    Console.WriteLine("Hello, World1!");
}
else if(myvar > 5)
{
    Console.WriteLine("Hello, World2!");
}
else
{
    Console.WriteLine("Hello, World3!");
}

if (b)
{
    Console.WriteLine(b);
}
else
{
    Console.WriteLine(b);
}

if (dbl == 2.5)
{
    Console.WriteLine(dbl);
}

if (ch == 53)
{
    Console.WriteLine(ch);
}

string input = Console.ReadLine();
switch (input)
{
    case "1":
        Console.WriteLine(12);
        break;
    case "2":
        Console.WriteLine(22);
        break;
    case "3":
        Console.WriteLine(23);
        break;
    default:
        Console.WriteLine(24);
        break;
}

