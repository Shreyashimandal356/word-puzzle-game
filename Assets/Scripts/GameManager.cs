using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;

public class GameManager : MonoBehaviour
{
    private Text _title;
    private Text _currentWord;
    private Text _scoreText;
    private Text _message;
    private GridLayoutGroup _grid;
    private Button _submitBtn, _clearBtn, _shuffleBtn;

    private readonly BoardManager _board = new();
    private readonly WordValidator _validator = new();
    private readonly HashSet<string> _found = new();
    private readonly List<char> _current = new();
    private int _score = 0;
    private Random _rng;
    private int _seed;

    void Start()
    {
        Application.targetFrameRate = 60;
        _seed = DailyChallenge.TodaySeedUtc();
        _rng = new Random(_seed);
        _validator.Load();
        BuildUI();
        RebuildBoard();
        UpdateScore(0);
    }

    void BuildUI()
    {
        var canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        var root = new GameObject("Root", typeof(RectTransform));
        root.transform.SetParent(canvas.transform, false);
        var rtr = root.GetComponent<RectTransform>();
        rtr.anchorMin = Vector2.zero; rtr.anchorMax = Vector2.one; rtr.offsetMin = Vector2.zero; rtr.offsetMax = Vector2.zero;

        _title = CreateText(root.transform, $"Word Puzzle — Daily {DateTime.UtcNow:yyyy-MM-dd}", 48, TextAnchor.MiddleCenter);
        var tRt = _title.GetComponent<RectTransform>();
        tRt.anchorMin = new Vector2(0, 0.9f); tRt.anchorMax = new Vector2(1, 1);

        _currentWord = CreateText(root.transform, "", 40, TextAnchor.MiddleCenter);
        var cRt = _currentWord.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.1f, 0.8f); cRt.anchorMax = new Vector2(0.9f, 0.88f);

        _scoreText = CreateText(root.transform, "Score: 0", 36, TextAnchor.MiddleCenter);
        var sRt = _scoreText.GetComponent<RectTransform>();
        sRt.anchorMin = new Vector2(0.1f, 0.74f); sRt.anchorMax = new Vector2(0.9f, 0.82f);

        _message = CreateText(root.transform, "", 28, TextAnchor.MiddleCenter, new Color(0.1f,0.5f,0.1f));
        var mRt = _message.GetComponent<RectTransform>();
        mRt.anchorMin = new Vector2(0.1f, 0.7f); mRt.anchorMax = new Vector2(0.9f, 0.74f);

        var gridGO = new GameObject("Grid", typeof(RectTransform), typeof(GridLayoutGroup));
        gridGO.transform.SetParent(root.transform, false);
        _grid = gridGO.GetComponent<GridLayoutGroup>();
        _grid.cellSize = new Vector2(180, 180);
        _grid.spacing = new Vector2(10,10);
        _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _grid.constraintCount = _board.Cols;
        var gRt = _grid.GetComponent<RectTransform>();
        gRt.anchorMin = new Vector2(0.05f, 0.24f); gRt.anchorMax = new Vector2(0.95f, 0.68f);

        _submitBtn = CreateButton(root.transform, "Submit", new Vector2(0.2f, 0.16f), new Vector2(0.8f, 0.22f), OnSubmit);
        _clearBtn  = CreateButton(root.transform, "Clear",  new Vector2(0.05f, 0.08f), new Vector2(0.45f, 0.14f), OnClear);
        _shuffleBtn= CreateButton(root.transform, "Shuffle",new Vector2(0.55f, 0.08f), new Vector2(0.95f, 0.14f), OnShuffle);
    }

    void RebuildBoard()
    {
        _board.Build(_grid, _rng, OnLetterTap);
        _current.Clear();
        _found.Clear();
        _currentWord.text = "";
        _message.text = "";
    }

    void OnLetterTap(char ch)
    {
        _current.Add(ch);
        _currentWord.text = string.Join("", _current);
    }

    void OnShuffle()
    {
        _board.Shuffle(_rng, _grid);
        _message.text = "Shuffled!";
    }

    void OnClear()
    {
        _current.Clear();
        _currentWord.text = "";
        _message.text = "";
    }

    void OnSubmit()
    {
        var word = string.Join("", _current).ToUpperInvariant();
        if (word.Length < 3) { Flash("Too short (min 3).", false); return; }
        if (_found.Contains(word)) { Flash("Already found!", false); return; }

        if (_validator.IsValid(word))
        {
            _found.Add(word);
            int points = ScoreFor(word);
            UpdateScore(points);
            Flash($"+{points}  ({word})", true);
        }
        else
        {
            Flash("Not in dictionary.", false);
        }
        _current.Clear();
        _currentWord.text = "";
    }

    int ScoreFor(string word) => word.Length switch
    {
        <=3 => 100,
        4 => 300,
        5 => 500,
        6 => 800,
        _ => 1200
    };

    void UpdateScore(int delta)
    {
        _score += delta;
        _scoreText.text = $"Score: {_score}";
        int seed = DailyChallenge.TodaySeedUtc();
        string key = $"daily_high_{seed}";
        PlayerPrefs.SetInt(key, Math.Max(PlayerPrefs.GetInt(key, 0), _score));
    }

    void Flash(string msg, bool good)
    {
        _message.color = good ? new Color(0.1f,0.5f,0.1f) : new Color(0.6f,0.1f,0.1f);
        _message.text = msg;
    }

    Text CreateText(Transform parent, string text, int size, TextAnchor align, Color? color = null)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<Text>();
        t.text = text;
        t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.fontSize = size;
        t.alignment = align;
        t.color = color ?? Color.black;
        var rt = t.GetComponent<RectTransform>();
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        return t;
    }

    Button CreateButton(Transform parent, string label, Vector2 anchorMin, Vector2 anchorMax, Action onClick)
    {
        var go = new GameObject(label, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.color = new Color32(30,144,255,255);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

        var tg = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer));
        tg.transform.SetParent(go.transform, false);
        var t = tg.AddComponent<Text>();
        t.text = label;
        t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.resizeTextMaxSize = 40;
        var trt = t.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;

        var btn = go.GetComponent<Button>();
        btn.onClick.AddListener(()=>onClick());
        var colors = btn.colors;
        colors.highlightedColor = new Color32(65,165,255,255);
        colors.pressedColor = new Color32(15,120,220,255);
        btn.colors = colors;
        return btn;
    }
}
