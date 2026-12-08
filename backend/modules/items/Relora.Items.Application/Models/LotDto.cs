using Relora.Items.Domain.Enums;
using Relora.Shared.Domain.Enums;

using static Relora.Items.Domain.Lot;

namespace Relora.Items.Application.Models;

public sealed class LotDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }

    public decimal Price { get; set; }
    public string Currency { get; set; }

    public LotCategory Category { get; set; }
    public string CategoryName { get; set; }
    public LotGender Gender { get; set; }
    public string GenderName { get; set; }
    public LotSize Size { get; set; }
    public string SizeName { get; set; }
    public string Brand { get; set; }
    public LotCondition Condition { get; set; }
    public string ConditionName { get; set; }
    public string? Color { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? RootCategoryId { get; set; }
    public string? CategorySlug { get; set; }
    public string? CategoryNameKey { get; set; }
    public string? RootCategorySlug { get; set; }
    public string? RootCategoryNameKey { get; set; }
    public LotDepartment Department { get; set; }
    public string DepartmentName { get; set; }
    public Guid PrimaryColorId { get; set; }
    public LotColorDto? PrimaryColor { get; set; }
    public IReadOnlyList<LotColorDto> SecondaryColors { get; set; } = [];
    public string? ModelName { get; set; }
    public int? AcquisitionYear { get; set; }
    public int? ProductionYear { get; set; }
    public bool IsVintage { get; set; }
    public string? VintageNotes { get; set; }
    public IReadOnlyList<LotMaterialDto> Materials { get; set; } = [];
    public IReadOnlyList<LotMeasurementDto> Measurements { get; set; } = [];

    public LotStatus Status { get; set; }
    public string StatusName { get; set; }

    public string Country { get; set; }
    public string City { get; set; }

    public string Age { get; set; }
    public string Style { get; set; }
    public decimal ShippingPrice { get; set; }
    public string ShippingCurrency { get; set; }
    public string ShippingOriginCountry { get; set; }
    public string ShipsToCountries { get; set; }
    public int ShippingHandlingDays { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<LotMediaDto> Media { get; set; } = new();

    public LotSellerDto Seller { get; set; }
}
