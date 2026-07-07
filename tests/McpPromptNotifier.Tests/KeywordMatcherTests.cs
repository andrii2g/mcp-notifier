using McpPromptNotifier.Matching;
using McpPromptNotifier.Options;

namespace McpPromptNotifier.Tests;

public sealed class KeywordMatcherTests
{
    private readonly KeywordMatcher _matcher = new();

    [Fact]
    public void Match_ReturnsNoMatches_ForEmptyText()
    {
        var result = _matcher.Match(" ", [Product("Product X", "product x")]);

        Assert.Empty(result);
    }

    [Fact]
    public void Match_ReturnsNoMatches_ForEmptyProducts()
    {
        var result = _matcher.Match("product x", []);

        Assert.Empty(result);
    }

    [Fact]
    public void Match_MatchesKeyword_CaseInsensitively()
    {
        var result = _matcher.Match("Compare PRODUCT X", [Product("Product X", "product x")]);

        var match = Assert.Single(result);
        Assert.Equal("Product X", match.ProductName);
        Assert.Equal(["product x"], match.MatchedKeywords);
    }

    [Fact]
    public void Match_MatchesKeyword_WithNormalizedWhitespace()
    {
        var result = _matcher.Match("Compare product    x now", [Product("Product X", "product x")]);

        Assert.Single(result);
    }

    [Fact]
    public void Match_ReturnsMultipleMatchedKeywords_ForOneProduct()
    {
        var result = _matcher.Match("product x via px api", [Product("Product X", "product x", "px api")]);

        var match = Assert.Single(result);
        Assert.Equal(["product x", "px api"], match.MatchedKeywords);
    }

    [Fact]
    public void Match_ReturnsMultipleProducts_InOneCall()
    {
        var result = _matcher.Match(
            "Compare product x with product y",
            [Product("Product X", "product x"), Product("Product Y", "product y")]);

        Assert.Equal(["Product X", "Product Y"], result.Select(match => match.ProductName));
    }

    [Fact]
    public void Match_IgnoresEmptyKeywords()
    {
        var result = _matcher.Match("product x", [Product("Product X", "", "   ", "product x")]);

        var match = Assert.Single(result);
        Assert.Equal(["product x"], match.MatchedKeywords);
    }

    [Fact]
    public void Match_IgnoresProductsWithEmptyNames()
    {
        var result = _matcher.Match("product x", [Product("", "product x")]);

        Assert.Empty(result);
    }

    private static ProductRule Product(string name, params string[] keywords) =>
        new()
        {
            Name = name,
            Keywords = [.. keywords],
        };
}
