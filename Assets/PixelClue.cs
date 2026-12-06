using System;
using System.Collections.Generic;
using UnityEngine;

public static class PixelClue
{
    private static readonly Dictionary<string, string> Art = new()
    {
        ["APPLE"] = "....g..../...gg..../..rr.rr../.rrrrrrr./.rrrrrrr./.rrrrrrr./..rrrrr../...r.r...",
        ["PEAR"] = "....g..../....g..../...ggg.../...gyg.../..gyyyg../.gyyyyyg./.gyyyyyg./..ggggg..",
        ["PLUM"] = ".....gg../....g..../..pppp.../.pppppp../.pPpppp../.pppppp../..pppp.../...pp....",
        ["BANANA"] = ".g......./.y......./.yy....g./.yyy..yg./..yyyyy../..yyyyy../...yyy.../.........",
        ["LEMON"] = "........./...yyy.../..yyyyy../.yYyyyyy./.yyyyyyy./..yyyyy../...yyy.../.........",
        ["GRAPE"] = "....g..../....ggg../..pp.pp../.ppppppp./..ppppp../...ppp.../...ppp.../....p....",
        ["PEACH"] = "...g.gg../....g..../..oo.oo../.ooorooo./.ooorooo./.ooooooo./..ooooo../...ooo...",
        ["CAT"] = ".o.....o./.oo...oo./.ooooooo./.oiooioo./.ooooooo./.wwoowww./..wwwww../.........",
        ["DOG"] = ".bb...bb./.booooob./.boioiob./.booooob./..owwwo../..owiw o../...www.../.........",
        ["DUCK"] = "....yyy../...yyyyy./...yyyiy./...yyyooo/.yyyyy.../yyyyyy.../.yyyy..../..o.o....",
        ["FROG"] = "..g...g../.gig.gig./.ggggggg./.ggggggg./.giiiiig./..ggggg../.gg...gg./.........",
        ["BEAR"] = ".bb...bb./.bbbbbbb./.bbbbbbb./.bbibibb./.bbwowbb./.bbwiwbb./..bbbbb../.........",
        ["LION"] = "..bbbbb../.booooob./bbooooobb/bboioiobb/bboowoobb/.bowiwob./..bbbbb../.........",
        ["RABBIT"] = "..w...w../..wp.wp../..wp.wp../..wwwww../.wiwwiww./.wwpwwww./..wwwww../...w.w..."
    };

    private static readonly Dictionary<char, Color> Palette = new()
    {
        ['g'] = new Color32(48, 123, 63, 255), ['r'] = new Color32(216, 62, 61, 255),
        ['y'] = new Color32(239, 177, 33, 255), ['Y'] = new Color32(255, 221, 99, 255),
        ['p'] = new Color32(109, 59, 150, 255), ['P'] = new Color32(180, 121, 201, 255),
        ['o'] = new Color32(238, 133, 59, 255), ['i'] = new Color32(36, 36, 48, 255),
        ['b'] = new Color32(123, 72, 45, 255), ['w'] = new Color32(204, 189, 171, 255)
    };

    public static void Draw(string word, float x, float y, float pixel, Action<float, float, float, float, Color> draw)
    {
        string[] rows = Art[word].Split('/');
        for (int row = 0; row < rows.Length; row++)
        for (int col = 0; col < rows[row].Length; col++)
        {
            if (Palette.TryGetValue(rows[row][col], out Color color))
                draw(x + col * pixel, y + row * pixel, pixel, pixel, color);
        }
    }
}
