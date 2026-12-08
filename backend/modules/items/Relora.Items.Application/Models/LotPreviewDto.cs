using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Relora.Items.Domain.Enums;
using Relora.Shared.Domain.Enums;

namespace Relora.Items.Application.Models;

public class LotPreviewDto
{
    public Guid Id { get; set; }

    public string Title { get; set; }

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
    public string DepartmentName { get; set; } = default!;
    public Guid PrimaryColorId { get; set; }
    public int? ProductionYear { get; set; }
    public bool IsVintage { get; set; }
    public bool HasMeasurements { get; set; }

    public LotStatus Status { get; set; }
    public string StatusName { get; set; }
    public decimal ShippingPrice { get; set; }
    public string ShippingCurrency { get; set; }
    public string ShippingOriginCountry { get; set; }
    public string ShipsToCountries { get; set; }
    public int ShippingHandlingDays { get; set; }
    public List<LotMediaDto> Media { get; set; } = new();
}
