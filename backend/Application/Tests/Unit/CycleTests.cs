using static Infrastructure.Services.DiscoveryService;
public class CycleTests
{
    [Fact]
    public void FindCycles_RotatedPath_UsesOneKey()
    {
        List<Edge> edges = [new("a","b",3,"X"), new("b","c",1,"Y"), new("c","a",2,"Z"), new("c","a",2,"Z")];
        Assert.Equal("1-2-3", Assert.Single(FindCycles(edges, "a")).Key);
        Assert.Equal("1-2-3", Assert.Single(FindCycles(edges, "b")).Key);
    }

    [Fact]
    public void FindCycles_FiveReaders_Excluded() =>
        Assert.Empty(FindCycles([new("a","b",1,"A"),new("b","c",2,"B"),new("c","d",3,"C"),new("d","e",4,"D"),new("e","a",5,"E")], "a"));
}
