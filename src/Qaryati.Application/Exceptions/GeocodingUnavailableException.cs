namespace Qaryati.Application.Exceptions;

public sealed class GeocodingUnavailableException : Exception
{
    public GeocodingUnavailableException()
        : base("The geographic information provider is temporarily unavailable.")
    {
    }
}
