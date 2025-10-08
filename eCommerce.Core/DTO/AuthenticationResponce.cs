namespace eCommerce.Core.DTO;

public record AuthenticationResponce(
    Guid UserId,
    string? Email,
    string? PersonName,
    string? Gender,
    string? Token,
    bool Success
    )
{
    public AuthenticationResponce() : this(default, default, default, default, default, default)
    {

    }
}

