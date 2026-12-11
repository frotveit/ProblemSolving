using AdventOfCode.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shouldly;

namespace AdventOfCode.Aoc2026.Test;

[TestClass]
public class Aoc2026Day2Test
{
    // "roygbv roygbv";

    [TestMethod]
    public void FinnMaxAntallSteg_SkalKalkulere()
    {
        var day2 = new Aoc2026Day2();

        day2.FinnMaxAntallSteg("rybryb").ShouldBe(32);
        day2.FinnMaxAntallSteg("vrvbvg").ShouldBe(33);
        day2.FinnMaxAntallSteg("groovyyoyo").ShouldBe(55);
        day2.FinnMaxAntallSteg("roygbvroygbvroygbv").ShouldBe(103);

        string[] filedata = FileUtil.Get2026File("Day2.txt");
        var program = filedata[0];

        day2.FinnMaxAntallSteg(program).ShouldBe(6433);
    }

    [TestMethod]
    public void LengstUnna_SkalReturnereRiktig()
    {
        var day2 = new Aoc2026Day2();
        day2.LengstUnna('r').ShouldBe("oygbv");
        day2.LengstUnna('g').ShouldBe("bvroy");
        day2.LengstUnna('v').ShouldBe("roygb");
    }

    [TestMethod]
    public void FinnAnntallSteg_SkalKalkulereEttProgram()
    {
        var day2 = new Aoc2026Day2();

        day2.FinnAntallSteg("obbvb").ShouldBe(16);

        day2.FinnAntallSteg("roygbv").ShouldBe(11);
        day2.FinnAntallSteg("vbgyor").ShouldBe(30);
        day2.FinnAntallSteg("vvvvvv").ShouldBe(35);

        string[] filedata = FileUtil.Get2026File("Day2.txt");
        var program = filedata[0];

        day2.FinnAntallSteg(program).ShouldBe(3930);
    }

    [TestMethod]
    public void FinnAntallSteg_SkalKalkulereEttSteg()
    {
        var day2 = new Aoc2026Day2();

        day2.FinnAntallSteg('r', 'o').ShouldBe(1); 
        day2.FinnAntallSteg('r', 'v').ShouldBe(5); 
        day2.FinnAntallSteg('r', 'r').ShouldBe(6); 
        day2.FinnAntallSteg('v', 'r').ShouldBe(1);
        day2.FinnAntallSteg('v', 'v').ShouldBe(6);
    }
}