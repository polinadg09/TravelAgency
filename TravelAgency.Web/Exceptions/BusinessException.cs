namespace TravelAgency.Web.Exceptions;

/// <summary>Ошибка бизнес-логики: менеджер бросает её, если что-то не прошло проверку.</summary>
public class BusinessException : Exception
{
    public int StatusCode { get; }

    public BusinessException(string message, int statusCode = StatusCodes.Status400BadRequest) : base(message)
    {
        StatusCode = statusCode;
    }
}
