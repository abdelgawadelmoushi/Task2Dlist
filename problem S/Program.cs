#region Capital

//string sentence = "Amr and Mamdouh";
//int sum = 0;
//int SumS = 0;
//for (int i = 0; i < sentence.Length; i++)
//{
//    if (Char.IsUpper(sentence[i]))
//    {
//        sum += 1;        
//    }

//}
//for (int j = 0;j < sentence.Length; j++)
//{
//    if(Char.IsLower(sentence[j]))
//    {
//        SumS += 1;
//    }
//}

//Console.WriteLine($"number of capital = {sum} & Number Of Lower = {SumS} ");
#endregion
#region  Sum Of List


//List <int> Sum =new List<int> { 2,4,8};
//int num = 0;

//for (int i = 0; i < Sum.Count; i++)
//{
//    num += Sum[i];
//}
//Console.WriteLine(num);

#endregion

#region Even Of List


//List<int> Sum = new List<int> { 2,  3,4,5,6,7, 8,9,10 };

//for (int i = 0; i < Sum.Count; i++)
//{
//    if(Sum[i]%2 == 0)
//    {
//        Console.Write($"{Sum[i]} ");
//    }
//}


#endregion

#region swapping

List<int> test = [1, 2, 3, 4];

static (int, int) Swapping(int X, int Y)
{
    int Temp = X;
    X = Y;
    Y = Temp;
    return (X, Y);
}





int found = 0;

int index1 = -1;
int index2 = -1;

int i = 0;
Console.Write("[ ");
for (int j = 0; j < test.Count; j++)
{
    Console.Write($"{test[j]} ");
}
Console.Write("]");

Console.WriteLine("Please enter Value 1");
int value1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Please enter Value 2");
int value2 = Convert.ToInt32(Console.ReadLine());

while (true)

{

    if (test[i] == value1)
    {
        found += 1;
        index1 = i;
    }
    else if (test[i] == value2)
    {
        found += 1;
        index2 = i;
    }
    if (found == 2)
    {

        (test[index1], test[index2]) = Swapping(test[index1], test[index2]);
        break;
    }

    if (i == test.Count - 1)
    {
        Console.WriteLine("invalid data");

        break;
    }

    i++;
}
Console.Write("[ ");
for (int j = 0; j < test.Count; j++)
{
    Console.Write($"{test[j]} ");
}
Console.Write("]");


#endregion