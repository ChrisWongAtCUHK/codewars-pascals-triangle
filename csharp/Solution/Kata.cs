using System;
using System.Collections.Generic;
using System.Linq;

public static class Kata
{
  public static List<int> PascalsTriangle(int n)
  {
    List<int> firstLevel = [1];
    List<int> secondLevel = [1, 1];
    List<List<int>> lsOfLs = [];
    List<int> result = [];

    if (n == 1)
    {
      return firstLevel;
    }

    if (n == 2)
    {
      return firstLevel.Concat(secondLevel).ToList();
    }

    lsOfLs.Add(firstLevel);
    lsOfLs.Add(secondLevel);

    for (int i = 2; i < n; i++)
    {
      List<int> ls = [];
      for (int j = 0; j < i + 1; j++)
      {
        if (j == 0 || j == i)
        {
          ls.Add(1);
        }
        else
        {
          List<int> tempLs = lsOfLs.Last();
          ls.Add(tempLs[j - 1] + tempLs[j]);
        }
      }
      lsOfLs.Add(ls);
    }

    foreach (var ls in lsOfLs)
    {
      foreach (var x in ls)
      {
        result.Add(x);
      }
    }

    return result;
  }
}
