using Microsoft.ML.Data;

namespace TaxiApi.Dtos;

public class TaxiTrip
{
    [LoadColumn(0)]
    public string VendorId { get; set; } = string.Empty;

    [LoadColumn(1)]
    public string RateCode { get; set; } = string.Empty;

    [LoadColumn(2)]
    public float PassengerCount;

    [LoadColumn(3)]
    public float TripTime;

    [LoadColumn(4)]
    public float TripDistance;

    [LoadColumn(5)]
    public string PaymentType { get; set; } = string.Empty;

    [LoadColumn(6)]
    public float FareAmount;

}