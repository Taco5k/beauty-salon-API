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

public class ReservationResponse<T>
{
    public T Data { get; set; }
    public string Msg { get; set; }
    public int StatusCode { get; set; }
    
    public decimal TotalPrice { get; set; }
   

    public ReservationResponse(T data, string msg, int statusCode, decimal? totalPrice)
    {
        Data = data;
        Msg = msg;
        StatusCode = statusCode;
        TotalPrice = totalPrice ?? 0;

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
public class CartItemResponse<T>
{
    public T Data { get; set; }
    public string Msg { get; set; }
    public int StatusCode { get; set; }
    
    public int TotalQuantity { get; set; }
    public decimal TotalFinalPrice { get; set; }
    public decimal TotalOriginalPrice { get; set; }
    

    public CartItemResponse(T data, string msg, int statusCode, int totalQuantity, decimal totalFinalPrice, decimal totalOriginalPrice)
    {
        Data = data;
        Msg = msg;
        StatusCode = statusCode;
        TotalQuantity = totalQuantity;
        TotalFinalPrice = totalFinalPrice;
        TotalOriginalPrice = totalOriginalPrice;
        
    }
}