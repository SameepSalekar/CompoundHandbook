/*
ExternalFailureKind defines the categories of failures that may occur when
Compound Handbook communicates with an external service.

The Infrastructure layer may depend on external systems for operations such as
retrieving experimental chemical properties, recognizing chemical structures from 
images, or communicating with chemical toolkits and provider APIs.

Communication with an external system can fail for several different reasons.
It is useful to distinguish those reasons because the application may
eventually respond differently depending on the type of failure.

ExternalFailure kinds purpose is going to be to provide a common vocabulary 
for these situations.

This will prevent the Infrastructure layer from representing failures only with
arbitrary strings. Instead the code can work with a known and restricted set of 
failure categories
*/

/*
ExternalFailureKind is implemented as a C# enum.
An enum is appropriate when a value must belong to a small, predefined set of
named possibilities.
*/

namespace CompoundHandbook.Infrastructure.Resilience
{
    // ExternalFailureKind identifies the category of a failure encountered while communicating with an external service.
    public enum ExternalFailureKind 
    {
        // Timeout indicates that the external service did not complete the requested operation within the allowed amount of time.
        Timeout,

        // Unavailable indicates that the external service could not currently be reached or was otherwise unavailable to perform the operation.
        Unavailable,

        // RateLimited indicates that the external service restricted the request because its request-rate limit had been reached or exceeded.
        RateLimited,

        // InvalidResponse indicates that a response was received from the external service, but the response could not be treated as valid by Compound Handbook.
        InvalidResponse,

        // AuthenticationFailure indicates that the external service rejected the request because the required authentication or authorization was not accepted.
        AuthenticationFailure

    }
}