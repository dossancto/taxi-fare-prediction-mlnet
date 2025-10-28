using Microsoft.ML.Data;

namespace TaxiApi.Dtos;

public class TaxiTripFarePrediction
{
    [ColumnName("Score")]
    public float FareAmount;
}