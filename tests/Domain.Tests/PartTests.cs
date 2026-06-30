using Parts.Domain;
using Xunit;

namespace Domain.Tests;

/// <summary>
/// Testira invarijante Part entiteta direktno, bez repozitorijuma ili Application sloja
/// (cisto testiranje Domain sloja).
/// </summary>
public class PartTests
{
    [Fact]
    public void Constructor_CreatesPart_WithValidData()
    {
        var part = new Part("FLT-001", "Hidraulicni filter", "Toyota", "Toyota 8FBE", "kom", 5);

        Assert.Equal("FLT-001", part.Code);
        Assert.Equal("Hidraulicni filter", part.Name);
        Assert.Equal(5, part.MinimumStockLevel);
    }

    [Fact]
    public void Constructor_Throws_WhenCodeIsEmpty()
    {
        Assert.Throws<ArgumentException>(() => new Part("", "Naziv", "Proizvodjac", "Model", "kom", 5));
    }

    [Fact]
    public void Constructor_Throws_WhenMinimumStockLevelIsNegative()
    {
        Assert.Throws<ArgumentException>(() => new Part("FLT-002", "Naziv", "Proizvodjac", "Model", "kom", -1));
    }

    [Fact]
    public void UpdateDetails_ChangesName_WhenValid()
    {
        var part = new Part("FLT-003", "Stari naziv", "Proizvodjac", "Model", "kom", 5);

        part.UpdateDetails("Novi naziv", "Proizvodjac", "Model", 10);

        Assert.Equal("Novi naziv", part.Name);
        Assert.Equal(10, part.MinimumStockLevel);
    }

    [Fact]
    public void Constructor_DefaultsUnit_WhenUnitIsEmpty()
    {
        var part = new Part("FLT-004", "Naziv", "Proizvodjac", "Model", "", 5);

        Assert.Equal("kom", part.Unit);
    }
}
