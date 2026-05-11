using System;
  
class Program
{
    static void Main()
    {
      int [] scores = { 45, 70, 12, 99, 34 };
      int max = scores[0];

      for (int i= 0; i < scores.Length; i++)
        {
             if(scores[i] > max)
            {
                max =scores[i];
            }
        }
           
        Console.WriteLine("le score maximal est:" + max);
    }
}

