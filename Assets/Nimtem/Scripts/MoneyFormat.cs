using System;
using UnityEngine.InputSystem.Utilities;

public static class MoneyFormat
{
    public struct Format
    {
        public string Socr;
        public double FullNum;
        public Format(string sc, int ze)
        {
            Socr = sc;
            FullNum = Math.Pow(10, ze);
        }
    }
    private static ReadOnlyArray<Format> allFormats = new Format[]
    {
        new Format("No", 30),
        new Format("Oc", 27),
        new Format("Sp", 24),
        new Format("Sx", 21),
        new Format("Qi", 18),
        new Format("Qa", 15),
        new Format("T", 12),
        new Format("B", 9),
        new Format("M", 6),
        new Format("K", 3),
    };
    public static string GetFormat(double what)
    {
        foreach(Format form in allFormats)
        {
            if (what >= form.FullNum) return $"${what/form.FullNum:0.##}{form.Socr}";
        }
        return $"${what:F2}";
    }
}