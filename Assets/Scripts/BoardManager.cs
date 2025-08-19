using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;

public class BoardManager
{
    public int Rows { get; private set; } = 5;
    public int Cols { get; private set; } = 5;
    public char[,] Grid { get; private set; }
    private readonly List<Button> _buttons = new();

    private readonly Dictionary<char, float> _freq = new()
    {
        ['E']=12.70f, ['T']=9.06f, ['A']=8.17f, ['O']=7.51f, ['I']=6.97f, ['N']=6.75f,
        ['S']=6.33f, ['H']=6.09f, ['R']=5.99f, ['D']=4.25f, ['L']=4.03f, ['C']=2.78f,
        ['U']=2.76f, ['M']=2.41f, ['W']=2.36f, ['F']=2.23f, ['G']=2.02f, ['Y']=1.97f,
        ['P']=1.93f, ['B']=1.49f, ['V']=0.98f, ['K']=0.77f, ['J']=0.15f, ['X']=0.15f,
        ['Q']=0.10f, ['Z']=0.07f
    };

    private char SampleLetter(Random rng)
    {
        float total = 0;
        foreach (var v in _freq.Values) total += v;
        float r = (float)(rng.NextDouble() * total);
        foreach (var kv in _freq)
        {
            r -= kv.Value;
            if (r <= 0) return kv.Key;
        }
        return 'E';
    }

    public void Build(GridLayoutGroup grid, Random rng, Action<char> onClick)
    {
        foreach (Transform t in grid.transform) GameObject.Destroy(t.gameObject);
        _buttons.Clear();
        Grid = new char[Rows, Cols];

        for (int r = 0; r < Rows; r++)
        for (int c = 0; c < Cols; c++)
        {
            var ch = SampleLetter(rng);
            Grid[r, c] = ch;

            var btnGO = new GameObject($"Cell_{r}_{c}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnGO.transform.SetParent(grid.transform, false);
            var img = btnGO.GetComponent<Image>();
            img.color = new Color32(240, 240, 240, 255);
            var btn = btnGO.GetComponent<Button>();
            _buttons.Add(btn);

            var tGO = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer));
            tGO.transform.SetParent(btnGO.transform, false);
            var txt = tGO.AddComponent<Text>();
            txt.text = ch.ToString();
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.black;
            txt.resizeTextForBestFit = true;
            txt.resizeTextMinSize = 10;
            txt.resizeTextMaxSize = 60;
            var rt = txt.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

            btn.onClick.AddListener(() => onClick(ch));
        }
    }

    public void Shuffle(Random rng, GridLayoutGroup grid)
    {
        var letters = new List<char>();
        for (int r=0;r<Rows;r++)
            for (int c=0;c<Cols;c++)
                letters.Add(Grid[r,c]);

        for (int i = letters.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (letters[i], letters[j]) = (letters[j], letters[i]);
        }

        int k = 0;
        for (int r=0;r<Rows;r++)
            for (int c=0;c<Cols;c++)
                Grid[r,c] = letters[k++];

        int bi = 0;
        foreach (Transform t in grid.transform)
        {
            var txt = t.GetComponentInChildren<Text>();
            txt.text = letters[bi++].ToString();
        }
    }
}
