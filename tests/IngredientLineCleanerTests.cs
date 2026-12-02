using ListManager.Services;
using Xunit;

namespace ListManager.Tests;

public class IngredientLineCleanerTests
{
    [Theory]
    [InlineData("▢ 2 cups flour", "2 cups flour")]
    [InlineData("☐ 1 egg", "1 egg")]
    [InlineData("☑ 1 egg", "1 egg")]
    [InlineData("✓ 1 egg", "1 egg")]
    [InlineData("✔️ 1 egg", "1 egg")]
    [InlineData("✅ 1 egg", "1 egg")]
    [InlineData("🔲 1 egg", "1 egg")]
    [InlineData("• 1 tsp salt", "1 tsp salt")]
    [InlineData("· 1 tsp salt", "1 tsp salt")]
    [InlineData("◦ 1 tsp salt", "1 tsp salt")]
    [InlineData("▪ 1 tsp salt", "1 tsp salt")]
    [InlineData("■ 1 tsp salt", "1 tsp salt")]
    [InlineData("● 1 tsp salt", "1 tsp salt")]
    [InlineData("► 1 tsp salt", "1 tsp salt")]
    [InlineData("➤ 1 tsp salt", "1 tsp salt")]
    [InlineData("★ 1 tsp salt", "1 tsp salt")]
    [InlineData("- 1 tsp salt", "1 tsp salt")]
    [InlineData("– 1 tsp salt", "1 tsp salt")]
    [InlineData("— 1 tsp salt", "1 tsp salt")]
    [InlineData("* 1 tsp salt", "1 tsp salt")]
    [InlineData("> 1 tsp salt", "1 tsp salt")]
    [InlineData("[ ] 1 tsp salt", "1 tsp salt")]
    [InlineData("[x] 1 tsp salt", "1 tsp salt")]
    [InlineData("- [ ] 1 tsp salt", "1 tsp salt")]
    [InlineData("• ▢ 1 tsp salt", "1 tsp salt")]
    [InlineData("( ) 1 tsp salt", "1 tsp salt")]
    public void Clean_StripsLeadingListMarkers(string input, string expected) =>
        Assert.Equal(expected, IngredientLineCleaner.Clean(input));

    [Fact]
    public void Clean_RemovesInvisibleCharactersAndNormalizesSpaces() =>
        Assert.Equal("2 cups flour", IngredientLineCleaner.Clean("﻿​2 cups\t\tflour ‍"));

    [Theory]
    [InlineData("½ cup sugar")]
    [InlineData("1.5 cups milk")]
    [InlineData("~2 cups broth")]
    [InlineData("(optional) 1 tsp chili flakes")]
    [InlineData("[optional] 1 tsp chili flakes")]
    [InlineData("\"Everything\" bagel seasoning")]
    [InlineData("#10 can tomatoes")]
    [InlineData("Salt & pepper - to taste")]
    [InlineData("1 cup water (110°F)")]
    public void Clean_KeepsIngredientText(string input) =>
        Assert.Equal(input, IngredientLineCleaner.Clean(input));

    [Theory]
    [InlineData("")]
    [InlineData("▢")]
    [InlineData(" • ")]
    [InlineData("[ ]")]
    public void Clean_ReturnsEmptyForMarkerOnlyLines(string input) =>
        Assert.Equal(string.Empty, IngredientLineCleaner.Clean(input));
}
