using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shouldly;
using AdventOfCode.Helpers;

namespace AdventOfCode.Aoc2026.Test;

[TestClass]
public class Aoc2026Day1Test
{
	[TestMethod]
    public void Day1_MockDataTest()
    {
        var data = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 1, 2, 3, 4, 5 };
        var day1 = new Aoc2026Day1();
        var result = day1.Process(data);
        result.ShouldBe(6);
    }

    [TestMethod]
	public void Day1_OppgaveDataTest()
	{
        string[] filedata = FileUtil.Get2026File("Day1Liten.txt");
        var data = filedata.Select(int.Parse).ToList();
		var day1 = new Aoc2026Day1();
		var result = day1.Process(data);
        result.ShouldBe(186276);

        var result2 = day1.Process(data, false);
        result2.ShouldBe(193050);
    }

	[TestMethod]
	public void Day1_Test()
    {
        string[] filedata = FileUtil.Get2026File("Day1.txt");

		var data = filedata.Select(int.Parse).ToList();
        var day1 = new Aoc2026Day1();
        var result = day1.Process(data);
        result.ShouldBe(122120325);

        var result2 = day1.Process(data, false);
        result2.ShouldBe(134809948);
    }
}
