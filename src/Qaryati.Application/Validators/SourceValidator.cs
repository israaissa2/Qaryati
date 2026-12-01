using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;

namespace Qaryati.Application.Validators;

public static class SourceValidator
{
    public static CreateSourceRequest Validate(
        CreateSourceRequest request)
    {
        var title = ServiceRules.Required(
            request.Title, "Title", 300);

        var publisher = ServiceRules.Optional(
            request.Publisher, "Publisher", 200);

        var url = ServiceRules.Optional(
            request.Url, "URL", 2048);

        var reference = ServiceRules.Optional(
            request.ReferenceDetails, "Reference details", 4000);

        if (url is not null)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp &&
                 uri.Scheme != Uri.UriSchemeHttps) ||
                string.IsNullOrWhiteSpace(uri.Host))
            {
                throw new AppException(
                    ErrorType.Validation,
                    "Source URL must be a valid HTTP or HTTPS address.");
            }
        }

        return new CreateSourceRequest(
            title,
            publisher,
            url,
            reference,
            request.PublishedDate);
    }
}
