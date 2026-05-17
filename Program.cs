using System;



float[] randNumbers = new float[100];

for (int i = 0; i < randNumbers.Length; i++)
{
    // The stateful Next() method is not thread-safe, but the static Next() method is thread-safe and can be used concurrently across multiple threads.
    randNumbers[i] = Random.Shared.Next(100, 10000) / 100.0f;
}
Console.WriteLine($"Original Array: {string.Join(", ", randNumbers)}");
Console.WriteLine();

// Instance method to sort the array
float[] randNumbers2 = new float[100];
Paksrt(100);

Console.WriteLine($"Sorted Array: {string.Join(", ", randNumbers2)}");


float Paksrt(int places)
{
    randNumbers2 = (float[])randNumbers.Clone();
    for (int i = 0; i < places; i++)
    {
        for (int j = 0; j < randNumbers2.Length - 1; j++)
        {
            if (randNumbers2[j] > randNumbers2[j + 1])
            {
                // Swap
                float temp = randNumbers2[j];
                randNumbers2[j] = randNumbers2[j + 1];
                randNumbers2[j + 1] = temp;
            }
        }
    }
    return 0;
}