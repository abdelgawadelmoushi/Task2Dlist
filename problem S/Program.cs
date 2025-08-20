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


List<int> Sum = new List<int> { 2,  3,4,5,6,7, 8,9,10 };

for (int i = 0; i < Sum.Count; i++)
{
    if(Sum[i]%2 == 0)
    {
        Console.Write($"{Sum[i]} ");
    }
}


#endregion