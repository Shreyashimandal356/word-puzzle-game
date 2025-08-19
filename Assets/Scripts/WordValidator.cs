using System.Collections.Generic;
using UnityEngine;

public class WordValidator
{
    private readonly HashSet<string> _dict = new();

    public void Load()
    {
        var asset = Resources.Load<TextAsset>("words");
        string text = asset ? asset.text : "CAT\nDOG\nTREE\nREAD\nWRITE\nCODE\nUNITY\nGAME\nWORD\nPUZZLE\nMOBILE\nDAILY\n";
        foreach (var line in text.Split('\n'))
        {
            var w = line.Trim().ToUpperInvariant();
            if (w.Length >= 3) _dict.Add(w);
        }
    }

    public bool IsValid(string word) => _dict.Contains(word.ToUpperInvariant());
}
