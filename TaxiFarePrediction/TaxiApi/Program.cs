using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;

using TaxiApi;
using TaxiApi.Dtos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<TaxiPredictService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/predict", async (
            [FromServices] TaxiPredictService taxiPredictService
            ) =>
{
    var taxiTrip = new TaxiTrip()
    {
        VendorId = "VTS",
        RateCode = "1",
        PassengerCount = 1,
        TripTime = 1140,
        TripDistance = 3.75f,
        PaymentType = "CRD",
        FareAmount = 0 // To predict. Actual/Observed = 15.5
    };

    var resultprediction = await taxiPredictService.PredictAsync(taxiTrip);

    return new
    {
        fareAmount = resultprediction.FareAmount
    };
});

app.UseHttpsRedirection();

app.Run();