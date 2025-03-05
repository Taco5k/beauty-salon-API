using Microsoft.AspNetCore.Mvc;

namespace Stage.Core.Helpers;

public class Response<T>
{
    public T Data { get; set; }
    public string Msg { get; set; }
    public int StatusCode { get; set; }

    public Response(T data, string msg, int statusCode)
    {
        Data = data;
        Msg = msg;
        StatusCode = statusCode;
    }
}

public class CartsRespone<T>
{
    public T Data { get; set; }
    public string Msg { get; set; }
    public int StatusCode { get; set; }
    public decimal? TotalPrice { get; set; }
    public decimal? TotalPaid { get; set; }
    public decimal? TotalRemaining { get; set; }

    public CartsRespone(T data, string msg, int statusCode, decimal? totalPrice, decimal? totalPaid, decimal? totalRemaining)
    {
        Data = data;
        Msg = msg;
        StatusCode = statusCode;
        TotalPrice = totalPrice;
        TotalPaid = totalPaid;
        TotalRemaining = totalRemaining;
    }
    
}