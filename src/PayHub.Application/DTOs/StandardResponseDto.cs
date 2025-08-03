using System;
using System.Collections.Generic;

namespace PayHub.Application.DTOs;

public class StandardResponseDto<T>
{
    public string TransactionId { get; set; } = Guid.NewGuid().ToString();
    public bool Status { get; set; }
    public object? Data { get; set; }
    public string? Message { get; set; }

    public static StandardResponseDto<T> Success(T data)
    {
        return new StandardResponseDto<T>
        {
            Status = true,
            Data = data
        };
    }

    public static StandardResponseDto<T> Success(IEnumerable<T> items, PaginationDto? pagination = null)
    {
        return new StandardResponseDto<T>
        {
            Status = true,
            Data = new StandardDataDto<T> 
            { 
                Items = items,
                Pagination = pagination
            }
        };
    }

    public static StandardResponseDto<T> Error(string message)
    {
        return new StandardResponseDto<T>
        {
            Status = false,
            Message = message
        };
    }
}

public class StandardDataDto<T>
{
    public object Items { get; set; } = new object();
    public PaginationDto? Pagination { get; set; }
}

public class PaginationDto
{
    public int Total { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }

    public PaginationDto(int total, int currentPage, int pageSize)
    {
        Total = total;
        CurrentPage = currentPage;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling((double)total / pageSize);
    }
}