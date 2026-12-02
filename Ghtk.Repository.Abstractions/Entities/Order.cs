namespace Ghtk.Repository.Abstractions.Entities;

public class Order
{
    public string Id { get; set; } = string.Empty;

    public string PartnerId { get; set; } = string.Empty;

    public string PickName { get; set; } = string.Empty;

    public string PickAddress { get; set; } = string.Empty;

    public string PickProvince { get; set; } = string.Empty;

    public string PickDistrict { get; set; } = string.Empty;

    public string PickWard { get; set; } = string.Empty;

    public string PickTel { get; set; } = string.Empty;

    public string Tel { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string Province { get; set; } = string.Empty;

    public string District { get; set; } = string.Empty;

    public string Ward { get; set; } = string.Empty;

    public string Hamlet { get; set; } = string.Empty;

    public int IsFreeship { get; set; }

    public DateTimeOffset PickDate { get; set; }

    public long PickMoney { get; set; }

    public string Note { get; set; } = string.Empty;

    public long Value { get; set; }

    public string Transport { get; set; } = string.Empty;

    public string PickOption { get; set; } = string.Empty;

    public string TrackingId { get; set; } = string.Empty;

    public int Status { get; set; }

    public List<Product> Products { get; set; } = [];
}
