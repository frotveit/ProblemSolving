namespace AdventOfCode.Aoc2026;

public class Aoc2026Day2
{
    public const string Pattern = "roygbv";

    public int FinnMaxAntallSteg(string program)
    {
        var koder = FinnKoderIProgram(program);
        var rekkefolge = FinnRekkefolge(koder);

        var optimaltProgram = "";
        foreach (var r in rekkefolge)
        {
            optimaltProgram += new string(r, program.Count(c => c == r));
        }
        return FinnAntallSteg(optimaltProgram);
    }

    public string FinnRekkefolge(string koder)
    {
        var rekkefolge = "";
        if (koder.Contains("r"))
        {
            rekkefolge += "r";
            koder = koder.Replace("r", "");
        }

        var neste = 'r';
        while (koder.Length > 0)
        {
            neste = LengstUnna(neste, koder);
            rekkefolge += neste;
            koder = koder.Replace(neste.ToString(), "");
        }

        return rekkefolge;
    }

    public char LengstUnna(char value, string tilgjengelige)
    {
        var lengstUnna = LengstUnna(value);
        foreach (var k in lengstUnna.Reverse())
        {
            if (tilgjengelige.Contains(k))
            {
                return k;
            }
        }
        throw new ArgumentException("Ingen tilgjengelige verdier funnet");
    }

    public string LengstUnna(char value)
    {
        var split = Pattern.Split(value);
        return split[1] + split[0];
    }

    public string FinnKoderIProgram(string program)
    {
        var koder = "";
        foreach (var kode in Pattern)
        {
            if (program.Contains(kode))
            {
                koder += kode;
            }
        }
        return koder;
    }

    public int FinnAntallSteg(string program)
    {
        if (program.Length == 0)
        {
            return 0;
        }

        // Starter alltid på 'r'
        int antallSteg = FinnAntallSteg('r', program[0]);
        for (int i = 0; i < program.Length - 1; i++)
        {
            var fra = program[i];
            var til = program[i + 1];

            antallSteg += FinnAntallSteg(fra, til);
        }
        return antallSteg;
    }

    public int FinnAntallSteg(char fra, char til)
    {
        Valider(fra, til);
        var soekepattern = (Pattern + Pattern).ToCharArray().ToList();
        var start = soekepattern.IndexOf(fra);
        var slutt = soekepattern.IndexOf(til, start + 1);
        return slutt - start;
    }

    private static void Valider(char fra, char til)
    {
        var legalValues = Pattern;
        if (!legalValues.Contains(fra) || !legalValues.Contains(til))
        {
            throw new ArgumentException("Ugyldig input");
        }
    }
}